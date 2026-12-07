using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Stacks;

/// <summary>
/// The inputs of the DescribeStacks operation.
/// </summary>
public sealed record DescribeStacksRequest
{
    public required ActionDescribeStacksRequest Body { get; init; }
}
