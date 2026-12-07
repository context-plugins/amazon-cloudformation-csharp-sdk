using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListResourceScanResources operation.
/// </summary>
public sealed record ListResourceScanResourcesRequest
{
    public required ActionListResourceScanResourcesRequest Body { get; init; }
}
