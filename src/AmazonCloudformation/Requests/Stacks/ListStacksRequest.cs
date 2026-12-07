using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Stacks;

/// <summary>
/// The inputs of the ListStacks operation.
/// </summary>
public sealed record ListStacksRequest
{
    public required ActionListStacksRequest Body { get; init; }
}
