using AmazonAthena.Core;
using AmazonAthena.Core.Authentication;
using AmazonAthena.Core.Authentication.ApiKey;

namespace AmazonAthena;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonAthenaClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_ATHENA_SIGV4"));
    }
}
