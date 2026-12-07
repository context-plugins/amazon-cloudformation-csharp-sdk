using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetOperationApi;

/// <summary>
/// The inputs of the ListStackSetOperations operation.
/// </summary>
public sealed record ListStackSetOperationsRequest
{
    public required ActionListStackSetOperationsRequest Body { get; init; }
}
