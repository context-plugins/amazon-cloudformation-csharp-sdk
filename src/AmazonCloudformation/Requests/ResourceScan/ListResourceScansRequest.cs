using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.ResourceScan;

/// <summary>
/// The inputs of the ListResourceScans operation.
/// </summary>
public sealed record ListResourceScansRequest
{
    public required ActionListResourceScansRequest Body { get; init; }
}
