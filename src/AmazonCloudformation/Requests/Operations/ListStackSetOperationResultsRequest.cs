using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListStackSetOperationResults operation.
/// </summary>
public sealed record ListStackSetOperationResultsRequest
{
    public required ActionListStackSetOperationResultsRequest Body { get; init; }
}
