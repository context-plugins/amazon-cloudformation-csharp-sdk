using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.ResourceScan;

/// <summary>
/// The inputs of the DescribeResourceScan operation.
/// </summary>
public sealed record DescribeResourceScanRequest
{
    public required ActionDescribeResourceScanRequest Body { get; init; }
}
