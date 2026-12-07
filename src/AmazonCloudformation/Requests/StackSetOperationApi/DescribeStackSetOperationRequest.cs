using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetOperationApi;

/// <summary>
/// The inputs of the DescribeStackSetOperation operation.
/// </summary>
public sealed record DescribeStackSetOperationRequest
{
    public required ActionDescribeStackSetOperationRequest Body { get; init; }
}
