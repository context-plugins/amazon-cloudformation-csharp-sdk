using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListHookResults operation.
/// </summary>
public sealed record ListHookResultsRequest
{
    public required ActionListHookResultsRequest Body { get; init; }
}
