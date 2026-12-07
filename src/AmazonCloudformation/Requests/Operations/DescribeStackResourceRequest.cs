using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeStackResource operation.
/// </summary>
public sealed record DescribeStackResourceRequest
{
    public required ActionDescribeStackResourceRequest Body { get; init; }
}
