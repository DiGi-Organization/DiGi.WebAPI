using DiGi.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads every uploaded file as JSON, one <see cref="FormFileJsonNode"/> per file, in the order given.
        /// <para>A file that is not valid JSON does not stop the others: its entry carries <see cref="FormFileJsonNode.Error"/> = "&lt;file name&gt;: not valid JSON (line n, position m)", with the line and the byte position in that line counted from 1. A file that cannot be read at all carries "&lt;file name&gt;: could not be read". Null entries of <paramref name="formFiles"/> are skipped.</para>
        /// </summary>
        /// <param name="formFiles">The uploaded files.</param>
        /// <param name="cancellationToken">A token to cancel the operation; a requested cancellation is rethrown.</param>
        /// <returns>One entry per non-null file, or null when <paramref name="formFiles"/> is null.</returns>
        public static async Task<List<FormFileJsonNode>?> FormFileJsonNodesAsync(this IEnumerable<IFormFile>? formFiles, CancellationToken cancellationToken = default)
        {
            if (formFiles is null)
            {
                return null;
            }

            List<FormFileJsonNode> formFileJsonNodes = [];
            foreach (IFormFile? formFile in formFiles)
            {
                if (formFile is null)
                {
                    continue;
                }

                cancellationToken.ThrowIfCancellationRequested();

                string? fileName = formFile.FileName;

                try
                {
                    using Stream stream = formFile.OpenReadStream();

                    JsonNode? jsonNode = await JsonNode.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);

                    formFileJsonNodes.Add(new FormFileJsonNode(fileName, jsonNode, null));
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (JsonException jsonException)
                {
                    long line = (jsonException.LineNumber ?? 0) + 1;
                    long position = (jsonException.BytePositionInLine ?? 0) + 1;

                    string error = string.Format(CultureInfo.InvariantCulture, "{0}: not valid JSON (line {1}, position {2})", fileName, line, position);

                    formFileJsonNodes.Add(new FormFileJsonNode(fileName, null, error));
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: the uploaded file {FileName} could not be read", nameof(FormFileJsonNodesAsync), fileName ?? string.Empty);

                    string error = string.Format(CultureInfo.InvariantCulture, "{0}: could not be read", fileName);

                    formFileJsonNodes.Add(new FormFileJsonNode(fileName, null, error));
                }
            }

            return formFileJsonNodes;
        }
    }
}
