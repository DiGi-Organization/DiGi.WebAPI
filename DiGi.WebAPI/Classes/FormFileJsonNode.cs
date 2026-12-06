using System.Text.Json.Nodes;

namespace DiGi.WebAPI.Classes
{
    /// <summary>
    /// The outcome of reading one uploaded file as JSON: the file name, the parsed node, or the reason it could not be parsed.
    /// <para>Produced by <see cref="Create.FormFileJsonNodesAsync(System.Collections.Generic.IEnumerable{Microsoft.AspNetCore.Http.IFormFile}?, System.Threading.CancellationToken)"/>, one entry per uploaded file, so a host can report every file that failed and still use the others.</para>
    /// </summary>
    public class FormFileJsonNode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormFileJsonNode"/> class.
        /// </summary>
        /// <param name="fileName">The name of the uploaded file as sent by the client.</param>
        /// <param name="jsonNode">The parsed JSON content, or null when the file could not be parsed or holds the JSON literal null.</param>
        /// <param name="error">The reason the file could not be parsed, or null when it was parsed.</param>
        public FormFileJsonNode(string? fileName, JsonNode? jsonNode, string? error)
        {
            FileName = fileName;
            JsonNode = jsonNode;
            Error = error;
        }

        /// <summary>
        /// Gets the reason the file could not be parsed, or null when it was parsed.
        /// </summary>
        public string? Error { get; }

        /// <summary>
        /// Gets the name of the uploaded file as sent by the client.
        /// </summary>
        public string? FileName { get; }

        /// <summary>
        /// Gets the parsed JSON content, or null when the file could not be parsed or holds the JSON literal null.
        /// </summary>
        public JsonNode? JsonNode { get; }
    }
}
