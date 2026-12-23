namespace DiGi.WebAPI.Constants
{
    /// <summary>
    /// Holds constants describing user sessions that every extension shares, such as how long a sign-in counts as fresh.
    /// </summary>
    public static class Session
    {
        /// <summary>
        /// How long after the password was entered a session counts as fresh, in minutes. Changes that could hand the account's data or money to somebody else need a fresh session (<see cref="Query.IsSessionFresh(System.Security.Claims.ClaimsPrincipal?, int, DateTimeOffset?)"/>). Moved here from <c>DiGi.User.WebAPI</c> so the extensions of the user web API can be used without referencing it (DiGi-Organization/DiGi.Node#6).
        /// </summary>
        public const int FreshMinutes = 60;

        /// <summary>
        /// For how long a running host remembers when the sessions of an account became valid, in seconds (<see cref="Classes.SessionValidityStore"/>). A change made directly in the database is therefore seen within this time (DiGi-Organization/DiGi.WebAPI#7).
        /// </summary>
        public const int ValidFromMemorySeconds = 60;
    }
}
