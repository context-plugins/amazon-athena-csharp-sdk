using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record CreatePresignedNotebookUrlResponse
{
    /// <summary>
    /// The URL of the notebook. The URL includes the authentication token and notebook file name and points directly to the opened notebook.
    /// </summary>
    [JsonPropertyName("NotebookUrl")]
    public required string NotebookUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authentication token for the notebook.
    /// </summary>
    [JsonPropertyName("AuthToken")]
    public required string AuthToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The UTC epoch time when the authentication token expires.
    /// </summary>
    [JsonPropertyName("AuthTokenExpirationTime")]
    public required int AuthTokenExpirationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
