using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackInstanceApi;

/// <summary>
/// The inputs of the DescribeStackInstance operation.
/// </summary>
public sealed record DescribeStackInstanceRequest
{
    public required ActionDescribeStackInstanceRequest Body { get; init; }
}
