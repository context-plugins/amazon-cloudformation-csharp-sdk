using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.ResourceScan;

/// <summary>
/// The inputs of the StartResourceScan operation.
/// </summary>
public sealed record StartResourceScanRequest
{
    public required ActionStartResourceScanRequest Body { get; init; }
}
