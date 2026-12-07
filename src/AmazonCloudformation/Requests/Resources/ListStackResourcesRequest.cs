using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Resources;

/// <summary>
/// The inputs of the ListStackResources operation.
/// </summary>
public sealed record ListStackResourcesRequest
{
    public required ActionListStackResourcesRequest Body { get; init; }
}
