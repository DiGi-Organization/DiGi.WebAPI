using DiGi.Core.Classes;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.WebAPI.Classes
{
    /// <summary>
    /// The two address sets of the rule that decides which address a request is counted against
    /// (<see cref="Query.ClientAddress"/>): the peers whose <c>CF-Connecting-IP</c> header is accepted and the
    /// relays whose <see cref="Constants.ClientAddress.HeaderName"/> is accepted. They are settings of the
    /// deployment, read from the environment by <see cref="Create.ClientAddressOptions"/>.
    /// <para>Null or empty trusts nobody, which is the default: with nothing configured no header is ever read and
    /// every request is counted against the address it arrives from.</para>
    /// </summary>
    public class ClientAddressOptions : SerializableOptions
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClientAddressOptions"/> class. Nobody is trusted: both lists are null.
        /// </summary>
        public ClientAddressOptions()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientAddressOptions"/> class by copying from another instance.
        /// </summary>
        /// <param name="clientAddressOptions">The <see cref="ClientAddressOptions"/> to copy from.</param>
        public ClientAddressOptions(ClientAddressOptions? clientAddressOptions)
            : base(clientAddressOptions)
        {
            if (clientAddressOptions is not null)
            {
                TrustedProxies = clientAddressOptions.TrustedProxies == null ? null : [.. clientAddressOptions.TrustedProxies];
                TrustedRelays = clientAddressOptions.TrustedRelays == null ? null : [.. clientAddressOptions.TrustedRelays];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientAddressOptions"/> class from a JSON object.
        /// </summary>
        /// <param name="jsonObject">The JSON object to deserialize from.</param>
        public ClientAddressOptions(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets or sets the peer addresses whose <c>CF-Connecting-IP</c> header is accepted - the reverse proxy in
        /// front of the service, as its address appears in <c>Connection.RemoteIpAddress</c>. Null or empty trusts
        /// nobody, which is the default; an entry that names no address is ignored.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(TrustedProxies))]
        public List<string>? TrustedProxies { get; set; } = null;

        /// <summary>
        /// Gets or sets the addresses, as the first step of <see cref="Query.ClientAddress"/> resolves them, whose
        /// <see cref="Constants.ClientAddress.HeaderName"/> is accepted - the web servers whose relay passes the
        /// browser's address on. Null or empty trusts nobody, which is the default; an entry that names no address
        /// is ignored. An address that is also a trusted proxy is never taken as a relay.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(TrustedRelays))]
        public List<string>? TrustedRelays { get; set; } = null;
    }
}
