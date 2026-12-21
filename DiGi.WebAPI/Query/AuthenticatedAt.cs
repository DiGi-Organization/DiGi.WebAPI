using System;
using System.Globalization;
using System.Security.Claims;

namespace DiGi.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The JWT registered claim <c>auth_time</c>, the time of the last sign-in with a password. Named here in words because <c>DiGi.WebAPI</c> takes no dependency on the identity packages.
        /// </summary>
        private const string AuthTimeClaimName = "auth_time";

        /// <summary>
        /// Reads when the user of a session last signed in with their password, from the <c>auth_time</c> claim of the validated token.
        /// <para>Moved here from <c>DiGi.User.WebAPI</c> so the extensions of the user web API can be used without referencing it (DiGi-Organization/DiGi.Node#6).</para>
        /// </summary>
        /// <param name="claimsPrincipal">The identity the authentication middleware read from the token.</param>
        /// <returns>The time, or null when the token does not carry a readable one.</returns>
        public static DateTimeOffset? AuthenticatedAt(this ClaimsPrincipal? claimsPrincipal)
        {
            // The middleware renames the claim when it maps inbound claims, so both names are read.
            string? value = claimsPrincipal?.FindFirst(AuthTimeClaimName)?.Value ?? claimsPrincipal?.FindFirst(ClaimTypes.AuthenticationInstant)?.Value;
            if (!long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out long seconds) || seconds > DateTimeOffset.MaxValue.ToUnixTimeSeconds())
            {
                return null;
            }

            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
    }
}
