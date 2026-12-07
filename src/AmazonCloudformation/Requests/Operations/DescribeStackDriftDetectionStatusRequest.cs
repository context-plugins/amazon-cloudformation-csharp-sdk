using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeStackDriftDetectionStatus operation.
/// </summary>
public sealed record DescribeStackDriftDetectionStatusRequest
{
    public required ActionDescribeStackDriftDetectionStatusRequest Body { get; init; }
}
