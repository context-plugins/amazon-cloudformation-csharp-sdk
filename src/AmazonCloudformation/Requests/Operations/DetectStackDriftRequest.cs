using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DetectStackDrift operation.
/// </summary>
public sealed record DetectStackDriftRequest
{
    public required ActionDetectStackDriftRequest Body { get; init; }
}
