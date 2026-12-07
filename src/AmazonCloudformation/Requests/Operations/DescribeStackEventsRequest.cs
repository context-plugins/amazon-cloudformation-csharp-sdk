using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeStackEvents operation.
/// </summary>
public sealed record DescribeStackEventsRequest
{
    public required ActionDescribeStackEventsRequest Body { get; init; }
}
