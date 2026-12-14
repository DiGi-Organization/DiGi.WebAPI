namespace DiGi.WebAPI.Constants
{
    /// <summary>
    /// The scopes a personal access token can be issued for (<see cref="Interfaces.IAccessTokenValidator"/>). A route that accepts personal access tokens names exactly one of them; a token issued for any other scope is refused there.
    /// <para>The values are stored with every token, so a scope is only ever added, never renamed.</para>
    /// </summary>
    public static class AccessTokenScope
    {
        /// <summary>
        /// Read access to the full-interpretation test areas and their label export (<c>gis/ortoarea/areas</c>, <c>gis/ortoarea/labelsexport</c>).
        /// </summary>
        public const string OrtoAreaRead = "gis.ortoarea.read";
    }
}
