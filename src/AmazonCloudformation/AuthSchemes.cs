using AmazonCloudformation.Core;
using AmazonCloudformation.Core.Authentication;
using AmazonCloudformation.Core.Authentication.ApiKey;

namespace AmazonCloudformation;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloudformationClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUDFORMATION_SIGV4"));
    }
}
