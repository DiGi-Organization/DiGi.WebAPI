using DiGi.WebAPI.Classes;
using System;
using System.Collections.Generic;
using System.Net;

namespace DiGi.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the deployment's trusted proxies and relays from
        /// <see cref="Constants.ClientAddress.TrustedProxiesEnvironmentVariable"/> and
        /// <see cref="Constants.ClientAddress.TrustedRelaysEnvironmentVariable"/> and creates the options the
        /// address rule (<see cref="Query.ClientAddress"/>) counts requests against. Each variable is a comma
        /// separated list of addresses; entries are trimmed and one that names no address is dropped, so a stray
        /// space or a typo neither opens nor closes a trust.
        /// </summary>
        /// <returns>A <see cref="ClientAddressOptions"/>; never null. With a variable unset, empty or naming no usable address its list is null, which trusts nobody - the default.</returns>
        public static ClientAddressOptions ClientAddressOptions()
        {
            // The usable entries of one variable. A single-use helper as a local function.
            static List<string>? Addresses(string? value)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return null;
                }

                List<string> addresses = [];
                foreach (string? address in value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (IPAddress.TryParse(address, out IPAddress? parsed))
                    {
                        addresses.Add(address);
                    }
                }

                return addresses.Count == 0 ? null : addresses;
            }

            return new()
            {
                TrustedProxies = Addresses(Environment.GetEnvironmentVariable(Constants.ClientAddress.TrustedProxiesEnvironmentVariable)),
                TrustedRelays = Addresses(Environment.GetEnvironmentVariable(Constants.ClientAddress.TrustedRelaysEnvironmentVariable)),
            };
        }
    }
}
