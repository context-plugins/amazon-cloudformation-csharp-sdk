using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListTypeVersions operation.
/// </summary>
public sealed record ListTypeVersionsRequest
{
    public required ActionListTypeVersionsRequest Body { get; init; }
}
