using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetSessionEndpointResponse
{
    /// <summary>
    /// The endpoint for connecting to the session.
    /// </summary>
    [JsonPropertyName("EndpointUrl")]
    public required string EndpointUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Authentication token for the connection
    /// </summary>
    [JsonPropertyName("AuthToken")]
    public required string AuthToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Expiration time of the auth token.
    /// </summary>
    [JsonPropertyName("AuthTokenExpirationTime")]
    public required DateTimeOffset AuthTokenExpirationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
