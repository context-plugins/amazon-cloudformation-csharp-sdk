using System.Net.Http;

namespace AmazonCloudformation.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
