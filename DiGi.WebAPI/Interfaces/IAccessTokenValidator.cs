using DiGi.WebAPI.Classes;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.WebAPI.Interfaces
{
    /// <summary>
    /// Resolves a personal access token - the long-lived, revocable, scope-limited credential of a user - to the email of its owner, or to the owner together with the token itself.
    /// <para>The user extension registers the implementation; an extension that accepts personal access tokens on a route takes it as an optional constructor argument, so a host without the user extension simply accepts none (deny by default). A personal access token is opaque, not a JWT: the session pipeline (<c>[Authorize]</c>) never accepts one, so a token can only reach the routes that ask for it here, for the scope they name.</para>
    /// </summary>
    public interface IAccessTokenValidator
    {
        /// <summary>
        /// Resolves the personal access token in an <c>Authorization: Bearer</c> header to the email of its owner, for one scope.
        /// </summary>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <param name="scope">The scope the calling route requires; a token issued for another scope is refused.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The owner's email, or null when the header holds no personal access token, or the token is unknown, expired, revoked or issued for another scope.</returns>
        Task<string?> EmailAsync(string? authorizationHeader, string scope, CancellationToken cancellationToken = default);

        /// <summary>
        /// Resolves the personal access token in an <c>Authorization: Bearer</c> header to its owner and to the token itself, for a route that takes more than one scope or that has to know which token called.
        /// </summary>
        /// <param name="authorizationHeader">The value of the request's <c>Authorization</c> header, or null.</param>
        /// <param name="scopes">The scopes the calling route accepts; a token issued for none of them is refused.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The identity, or null when the header holds no personal access token, or the token is unknown, expired, revoked or issued for none of the accepted scopes.</returns>
        Task<AccessTokenIdentity?> IdentityAsync(string? authorizationHeader, IReadOnlyCollection<string> scopes, CancellationToken cancellationToken = default);
    }
}
