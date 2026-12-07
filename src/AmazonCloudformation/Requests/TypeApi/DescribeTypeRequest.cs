using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.TypeApi;

/// <summary>
/// The inputs of the DescribeType operation.
/// </summary>
public sealed record DescribeTypeRequest
{
    public required ActionDescribeTypeRequest Body { get; init; }
}
