using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.WebAPI.Interfaces
{
    /// <summary>
    /// Reads from when the sessions of an account are valid (<c>users.sessions_valid_from</c>). It is the only way <see cref="Classes.SessionValidityStore"/> gets the value: this library does not read the user database (DiGi-Organization/DiGi.WebAPI#7).
    /// <para>A host that keeps the accounts implements it and registers it beside the store.</para>
    /// </summary>
    public interface ISessionsValidFromProvider
    {
        /// <summary>
        /// Reads from when the sessions of one account are valid.
        /// <para><b>Null means that no session is ended</b>: the account has no value, as one that never changed its password. An implementation that could not read the value - an unreachable database, or no connection data at all - has to <b>throw</b> instead, because a null would let every session of the account through.</para>
        /// </summary>
        /// <param name="email">The e-mail of the account.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The moment a session of the account must not be older than, or null when no moment ends them.</returns>
        Task<DateTimeOffset?> SessionsValidFromAsync(string email, CancellationToken cancellationToken = default);
    }
}
