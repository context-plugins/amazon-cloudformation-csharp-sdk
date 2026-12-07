using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.TypeApi;

/// <summary>
/// The inputs of the ListTypes operation.
/// </summary>
public sealed record ListTypesRequest
{
    public required ActionListTypesRequest Body { get; init; }
}
