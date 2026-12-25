using System;

namespace DiGi.WebAPI.Classes
{
    /// <summary>
    /// Who a personal access token belongs to and what it is: the answer of <see cref="Interfaces.IAccessTokenValidator.IdentityAsync"/>. It never holds the secret or its hash.
    /// </summary>
    public sealed class AccessTokenIdentity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessTokenIdentity"/> class.
        /// </summary>
        /// <param name="email">The email of the token's owner.</param>
        /// <param name="id">The identifier of the token.</param>
        /// <param name="name">The name its owner gave the token.</param>
        /// <param name="scope">The scope the token was issued for.</param>
        public AccessTokenIdentity(string email, Guid id, string? name, string scope)
        {
            Email = email;
            Id = id;
            Name = name;
            Scope = scope;
        }

        /// <summary>
        /// Gets the email of the token's owner.
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Gets the identifier of the token.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets the name its owner gave the token.
        /// </summary>
        public string? Name { get; }

        /// <summary>
        /// Gets the scope the token was issued for, one of <see cref="Constants.AccessTokenScope"/>.
        /// </summary>
        public string Scope { get; }
    }
}
