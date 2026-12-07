using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListResourceScanRelatedResources operation.
/// </summary>
public sealed record ListResourceScanRelatedResourcesRequest
{
    public required ActionListResourceScanRelatedResourcesRequest Body { get; init; }
}
