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

        /// <summary>
        /// Read access to the caller's machines, their specification, fit, jobs and events, without events of severity <c>Security</c>; artifacts, map values, changed-result overviews and every change of a setup stay session only.
        /// <para>The phase 1 read routes of the node protocol: <c>node/user/nodes</c>, <c>node/user/nodes/{id}/fit</c>, <c>node/user/packages</c>, <c>node/user/packages/{id}/fit</c>, <c>node/user/jobs</c>, <c>node/user/jobs/{id}</c>, <c>node/user/events</c> (DiGi.Node documentation 04 §6.1, D115).</para>
        /// </summary>
        public const string NodeRead = "node.read";
    }
}
