using DiGi.WebAPI.Enums;
using DiGi.WebAPI.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.WebAPI.Classes
{
    /// <summary>
    /// Tells whether a session of an account has been ended: whether its token is older than the moment the sessions of the account became valid (<c>users.sessions_valid_from</c>), which a password change moves (DiGi-Organization/DiGi.WebAPI#7).
    /// <para>The value is read through <see cref="ISessionsValidFromProvider"/> and remembered for at most <see cref="Constants.Session.ValidFromMemorySeconds"/> seconds, per account, so a change made directly in the database is seen by a running host within that time. The memory is only a copy of the database, so a restart forgets nothing. The store writes nothing and does not end personal access tokens.</para>
    /// <para>A host registers it once, as a singleton, beside its provider, the same way as <see cref="TokenRevocationStore"/>.</para>
    /// </summary>
    public sealed class SessionValidityStore
    {
        /// <summary>
        /// The number of remembered accounts that, once exceeded, triggers a sweep of the entries too old to be used.
        /// </summary>
        public const int SweepThreshold = 1024;

        /// <summary>
        /// Stores what is remembered of each account, keyed by e-mail exactly as the database matches it. An entry that is not known only marks that the account was forgotten, so that a read started before cannot bring the old value back.
        /// </summary>
        private readonly ConcurrentDictionary<string, (DateTimeOffset? ValidFrom, long Timestamp, long Sequence, bool IsKnown)> entries = new(StringComparer.Ordinal);

        private readonly ISessionsValidFromProvider? sessionsValidFromProvider;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Orders reads and forgets: the clock cannot, because two of them can fall on the same tick.
        /// </summary>
        private long sequence;

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionValidityStore"/> class.
        /// </summary>
        /// <param name="sessionsValidFromProvider">The source of the value; null judges no session, so every check denies.</param>
        /// <param name="timeProvider">The clock the age of a remembered value is measured against; null uses <see cref="TimeProvider.System"/>.</param>
        public SessionValidityStore(ISessionsValidFromProvider? sessionsValidFromProvider, TimeProvider? timeProvider = null)
        {
            this.sessionsValidFromProvider = sessionsValidFromProvider;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Gets the number of accounts currently stored, including entries too old to be used and not yet swept.
        /// </summary>
        public int Count
        {
            get
            {
                return entries.Count;
            }
        }

        /// <summary>
        /// Checks a session of an account against the moment its sessions became valid.
        /// <para>Both times are compared in whole seconds, as a token carries them, and a token of exactly that second is accepted - so the token issued right after a password change is not refused by the change.</para>
        /// <para>A failed read answers <see cref="SessionValidity.Unavailable"/>, is not remembered and is not replaced by an older value. Only <see cref="SessionValidity.Valid"/> may be let through.</para>
        /// </summary>
        /// <param name="email">The e-mail of the account the token carries.</param>
        /// <param name="dateTimeOffset">The time the token counts from, such as <see cref="Query.IssuedAt(System.Security.Claims.ClaimsPrincipal?)"/>.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The finding; <see cref="SessionValidity.Undefined"/> when there is no provider, no e-mail or no time.</returns>
        public async Task<SessionValidity> SessionValidityAsync(string? email, DateTimeOffset? dateTimeOffset, CancellationToken cancellationToken = default)
        {
            if (sessionsValidFromProvider is null || string.IsNullOrWhiteSpace(email) || dateTimeOffset is not DateTimeOffset dateTimeOffset_Token)
            {
                return SessionValidity.Undefined;
            }

            SessionValidity Compare(DateTimeOffset? validFrom)
            {
                if (validFrom is DateTimeOffset dateTimeOffset_ValidFrom && dateTimeOffset_Token.ToUnixTimeSeconds() < dateTimeOffset_ValidFrom.ToUnixTimeSeconds())
                {
                    return SessionValidity.Ended;
                }

                return SessionValidity.Valid;
            }

            if (entries.TryGetValue(email, out (DateTimeOffset? ValidFrom, long Timestamp, long Sequence, bool IsKnown) entry) && entry.IsKnown && IsRecent(entry.Timestamp))
            {
                return Compare(entry.ValidFrom);
            }

            // Both are taken before the read: the age of a value counts from when it was asked for, and a forget that
            // happens while the read is running has the higher number, so the read cannot overwrite it.
            long sequence_Read = Interlocked.Increment(ref sequence);
            long timestamp = timeProvider.GetTimestamp();

            DateTimeOffset? validFrom_Read;
            try
            {
                validFrom_Read = await sessionsValidFromProvider.SessionsValidFromAsync(email, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: reading when the sessions of an account became valid failed", nameof(SessionValidityStore));
                return SessionValidity.Unavailable;
            }

            (DateTimeOffset? ValidFrom, long Timestamp, long Sequence, bool IsKnown) entry_Read = (validFrom_Read, timestamp, sequence_Read, true);
            entries.AddOrUpdate(email, entry_Read, (_, entry_Existing) => entry_Existing.Sequence > sequence_Read ? entry_Existing : entry_Read);

            if (Count > SweepThreshold)
            {
                Sweep();
            }

            return Compare(validFrom_Read);
        }

        /// <summary>
        /// Drops what is remembered of an account, so that the next check reads the value again.
        /// <para>The host that changes a password calls it right after the change. Without it the sessions the change ended would pass for up to <see cref="Constants.Session.ValidFromMemorySeconds"/> seconds more, because the request that made the change has just had the old value remembered.</para>
        /// </summary>
        /// <param name="email">The e-mail of the account; a null or whitespace one is ignored.</param>
        public void Forget(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return;
            }

            entries[email] = (null, timeProvider.GetTimestamp(), Interlocked.Increment(ref sequence), false);

            if (Count > SweepThreshold)
            {
                Sweep();
            }
        }

        private bool IsRecent(long timestamp)
        {
            return timeProvider.GetElapsedTime(timestamp) <= TimeSpan.FromSeconds(Constants.Session.ValidFromMemorySeconds);
        }

        /// <summary>
        /// Removes every entry too old to be used, bounding the memory of the store by the accounts seen within that time.
        /// </summary>
        private void Sweep()
        {
            foreach (KeyValuePair<string, (DateTimeOffset? ValidFrom, long Timestamp, long Sequence, bool IsKnown)> keyValuePair in entries)
            {
                if (!IsRecent(keyValuePair.Value.Timestamp))
                {
                    // Only the entry that was looked at: one written meanwhile stays.
                    entries.TryRemove(keyValuePair);
                }
            }
        }
    }
}
