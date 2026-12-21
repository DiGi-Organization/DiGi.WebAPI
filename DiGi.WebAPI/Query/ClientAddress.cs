using DiGi.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net;

namespace DiGi.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The address a request is counted against, for every limit that is per address (DiGi-Organization/DiGi.WebAPI#9).
        /// It is the rule moved out of <c>SignInAttemptLimiter</c> so that every extension shares one copy of a
        /// trust rule, in two steps, each trusting one header from one kind of peer only, so a caller cannot choose
        /// which counter it is counted against by sending a header: <c>CF-Connecting-IP</c> is read only when the
        /// request arrives from one of the peers named in
        /// <see cref="Constants.ClientAddress.TrustedProxiesEnvironmentVariable"/> - the reverse proxy in front of
        /// the service - and <see cref="Constants.ClientAddress.HeaderName"/> is read only when the address of that
        /// first step is one of <see cref="Constants.ClientAddress.TrustedRelaysEnvironmentVariable"/> - the web
        /// servers whose relay passes the browser's address on (DiGi-Organization/DiGi.User.WebAPI.UI#18). The relay
        /// cannot use <c>CF-Connecting-IP</c> for that: Cloudflare refuses a request that already carries it.
        /// <para>First the address the request arrives from, or the <c>CF-Connecting-IP</c> it carries when it
        /// arrives from a trusted proxy. Then, when that address is a trusted relay, the
        /// <see cref="Constants.ClientAddress.HeaderName"/> it carries - the browser the relay signed in for. A
        /// header from any other peer, or one that does not name an address, is ignored, and the request is counted
        /// against what the step before resolved. A trusted proxy is never taken as a relay: every public request
        /// arrives from it, so it would let any caller choose its counter. The IPv4-mapped IPv6 form of an address
        /// and its plain form are one key, so one host is counted against one counter.</para>
        /// <para>With nothing configured, which is the default, no header is ever read.</para>
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <param name="clientAddressOptions">The proxies and relays whose forwarded headers are accepted; null, or null or empty lists, trusts nobody.</param>
        /// <returns>The address to count against, or null when the request names none.</returns>
        public static string? ClientAddress(this HttpContext? httpContext, ClientAddressOptions? clientAddressOptions)
        {
            // The addresses of the options as keys; an entry that is not an address is skipped. A single-use
            // helper as a local function.
            static HashSet<string> Keys(IEnumerable<string>? addresses)
            {
                HashSet<string> keys = new(StringComparer.Ordinal);
                foreach (string? address in addresses ?? [])
                {
                    if (!string.IsNullOrWhiteSpace(address) && IPAddress.TryParse(address.Trim(), out IPAddress? parsed))
                    {
                        keys.Add(Key(parsed));
                    }
                }

                return keys;
            }

            // The address as a key: IPv4-mapped IPv6 (::ffff:127.0.0.1) and its plain form are one address, or
            // the same host could be counted against two different counters.
            static string Key(IPAddress? ipAddress)
            {
                if (ipAddress is null)
                {
                    return string.Empty;
                }

                IPAddress iPAddress_Temp = ipAddress.IsIPv4MappedToIPv6 ? ipAddress.MapToIPv4() : ipAddress;
                return iPAddress_Temp.ToString();
            }

            if (httpContext is null)
            {
                return null;
            }

            IPAddress? remoteIpAddress = httpContext.Connection.RemoteIpAddress;
            if (remoteIpAddress is null)
            {
                return null;
            }

            HashSet<string> keys_TrustedProxies = Keys(clientAddressOptions?.TrustedProxies);
            HashSet<string> keys_TrustedRelays = Keys(clientAddressOptions?.TrustedRelays);

            string address = Key(remoteIpAddress);

            string? forwarded = httpContext.Request.Headers["CF-Connecting-IP"];
            if (!string.IsNullOrWhiteSpace(forwarded) && keys_TrustedProxies.Contains(address) && IPAddress.TryParse(forwarded.Trim(), out IPAddress? parsed_Forwarded))
            {
                address = Key(parsed_Forwarded);
            }

            string? relayed = httpContext.Request.Headers[Constants.ClientAddress.HeaderName];
            if (!string.IsNullOrWhiteSpace(relayed) && keys_TrustedRelays.Contains(address) && !keys_TrustedProxies.Contains(address) && IPAddress.TryParse(relayed.Trim(), out IPAddress? parsed_Relayed))
            {
                address = Key(parsed_Relayed);
            }

            return address;
        }
    }
}
