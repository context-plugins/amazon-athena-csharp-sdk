using System.Net.Http;

namespace AmazonAthena.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
