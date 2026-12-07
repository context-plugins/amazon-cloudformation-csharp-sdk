using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the RegisterPublisher operation.
/// </summary>
public sealed record RegisterPublisherRequest
{
    public required ActionRegisterPublisherRequest Body { get; init; }
}
