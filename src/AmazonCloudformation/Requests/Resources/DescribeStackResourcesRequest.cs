using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Resources;

/// <summary>
/// The inputs of the DescribeStackResources operation.
/// </summary>
public sealed record DescribeStackResourcesRequest
{
    public required ActionDescribeStackResourcesRequest Body { get; init; }
}
