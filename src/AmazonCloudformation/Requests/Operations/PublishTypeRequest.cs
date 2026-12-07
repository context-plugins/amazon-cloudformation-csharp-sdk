using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the PublishType operation.
/// </summary>
public sealed record PublishTypeRequest
{
    public required ActionPublishTypeRequest Body { get; init; }
}
