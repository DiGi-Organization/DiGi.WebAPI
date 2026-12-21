using System;
using System.Security.Claims;

namespace DiGi.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether the user of a session signed in with their password within the last minutes. A refreshed session keeps its first time, so it does not become fresh again.
        /// <para>Denies by default: a token without a sign-in time, or with one in the future, is not fresh.</para>
        /// <para>Moved here from <c>DiGi.User.WebAPI</c> so the extensions of the user web API can be used without referencing it (DiGi-Organization/DiGi.Node#6).</para>
        /// </summary>
        /// <param name="claimsPrincipal">The identity the authentication middleware read from the token.</param>
        /// <param name="minutes">How many minutes a sign-in counts as fresh.</param>
        /// <param name="dateTimeOffset">The present time; null reads the clock.</param>
        /// <returns>True when the sign-in is recent enough.</returns>
        public static bool IsSessionFresh(this ClaimsPrincipal? claimsPrincipal, int minutes = Constants.Session.FreshMinutes, DateTimeOffset? dateTimeOffset = null)
        {
            if (claimsPrincipal.AuthenticatedAt() is not DateTimeOffset authenticatedAt)
            {
                return false;
            }

            TimeSpan timeSpan = (dateTimeOffset ?? DateTimeOffset.UtcNow) - authenticatedAt;
            return timeSpan >= TimeSpan.Zero && timeSpan <= TimeSpan.FromMinutes(minutes);
        }
    }
}
