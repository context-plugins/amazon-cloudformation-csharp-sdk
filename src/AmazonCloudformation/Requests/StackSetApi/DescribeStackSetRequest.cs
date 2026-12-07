using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetApi;

/// <summary>
/// The inputs of the DescribeStackSet operation.
/// </summary>
public sealed record DescribeStackSetRequest
{
    public required ActionDescribeStackSetRequest Body { get; init; }
}
