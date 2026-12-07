using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribePublisher operation.
/// </summary>
public sealed record DescribePublisherRequest
{
    public required ActionDescribePublisherRequest Body { get; init; }
}
