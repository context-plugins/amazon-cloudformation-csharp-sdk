using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DetectStackSetDrift operation.
/// </summary>
public sealed record DetectStackSetDriftRequest
{
    public required ActionDetectStackSetDriftRequest Body { get; init; }
}
