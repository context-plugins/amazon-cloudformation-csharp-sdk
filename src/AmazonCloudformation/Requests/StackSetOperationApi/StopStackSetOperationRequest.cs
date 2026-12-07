using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetOperationApi;

/// <summary>
/// The inputs of the StopStackSetOperation operation.
/// </summary>
public sealed record StopStackSetOperationRequest
{
    public required ActionStopStackSetOperationRequest Body { get; init; }
}
