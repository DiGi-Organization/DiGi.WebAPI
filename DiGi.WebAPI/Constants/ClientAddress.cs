namespace DiGi.WebAPI.Constants
{
    /// <summary>
    /// The request header and the environment variables of the rule that decides which address a request is counted
    /// against (<see cref="Query.ClientAddress"/>), for every limit that is per address.
    /// </summary>
    public static class ClientAddress
    {
        /// <summary>
        /// The request header in which a trusted relay names the browser it signed in for. A header of our own,
        /// because Cloudflare refuses a request that already carries <c>CF-Connecting-IP</c> (403, error 1000) and
        /// sets that header itself to the relay's address (DiGi-Organization/DiGi.User.WebAPI.UI#18).
        /// </summary>
        public const string HeaderName = "X-DiGi-Client-IP";

        /// <summary>
        /// The environment variable naming the peers whose <c>CF-Connecting-IP</c> header is accepted - a comma
        /// separated list of addresses, as they appear in <c>Connection.RemoteIpAddress</c>. Unset or empty means
        /// trust nobody, which is the default: the header of any other request is ignored and its own address is
        /// counted. It is an environment variable rather than a committed file because it holds real addresses of
        /// the deployment (DiGi-Organization/DiGi.User.WebAPI#6).
        /// </summary>
        public const string TrustedProxiesEnvironmentVariable = "DIGI_TRUSTED_PROXIES";

        /// <summary>
        /// The environment variable naming the web servers whose relay passes the browser's address on in
        /// <see cref="HeaderName"/> - a comma separated list of addresses, as the service resolves them after
        /// <see cref="TrustedProxiesEnvironmentVariable"/>: through Cloudflare, the public address the web
        /// server's requests leave from. Unset or empty means trust nobody, which is the default. An address that is
        /// also in <see cref="TrustedProxiesEnvironmentVariable"/> is never taken as a relay, so this needs the
        /// proxy set: without it every public request resolves to the reverse proxy and no relay can be told apart
        /// (DiGi-Organization/DiGi.User.WebAPI.UI#18).
        /// </summary>
        public const string TrustedRelaysEnvironmentVariable = "DIGI_TRUSTED_RELAYS";
    }
}
