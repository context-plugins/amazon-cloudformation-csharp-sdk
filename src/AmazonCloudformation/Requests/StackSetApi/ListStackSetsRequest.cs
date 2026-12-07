using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetApi;

/// <summary>
/// The inputs of the ListStackSets operation.
/// </summary>
public sealed record ListStackSetsRequest
{
    public required ActionListStackSetsRequest Body { get; init; }
}
