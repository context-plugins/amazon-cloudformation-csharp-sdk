using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DetectStackResourceDrift operation.
/// </summary>
public sealed record DetectStackResourceDriftRequest
{
    public required ActionDetectStackResourceDriftRequest Body { get; init; }
}
