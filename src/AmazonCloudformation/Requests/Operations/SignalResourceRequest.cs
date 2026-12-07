using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the SignalResource operation.
/// </summary>
public sealed record SignalResourceRequest
{
    public required ActionSignalResourceRequest Body { get; init; }
}
