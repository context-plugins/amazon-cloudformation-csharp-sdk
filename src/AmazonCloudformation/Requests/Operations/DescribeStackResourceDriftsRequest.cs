using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeStackResourceDrifts operation.
/// </summary>
public sealed record DescribeStackResourceDriftsRequest
{
    public required ActionDescribeStackResourceDriftsRequest Body { get; init; }
}
