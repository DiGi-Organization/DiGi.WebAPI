using System;
using System.Globalization;
using System.Security.Claims;

namespace DiGi.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The JWT registered claim <c>iat</c>, the time a token was issued. Neither token handler renames it, so it has the one name.
        /// </summary>
        private const string IssuedAtClaimName = "iat";

        /// <summary>
        /// Reads when the token of a session was issued, from the <c>iat</c> claim of the validated token. A refreshed session gets a new time here, unlike <see cref="AuthenticatedAt"/>.
        /// </summary>
        /// <param name="claimsPrincipal">The identity the authentication middleware read from the token.</param>
        /// <returns>The time, or null when the token does not carry a readable one.</returns>
        public static DateTimeOffset? IssuedAt(this ClaimsPrincipal? claimsPrincipal)
        {
            string? value = claimsPrincipal?.FindFirst(IssuedAtClaimName)?.Value;
            if (!long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out long seconds) || seconds > DateTimeOffset.MaxValue.ToUnixTimeSeconds())
            {
                return null;
            }

            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
    }
}
