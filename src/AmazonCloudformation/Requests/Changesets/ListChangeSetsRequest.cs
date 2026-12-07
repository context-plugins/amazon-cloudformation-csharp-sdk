using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Changesets;

/// <summary>
/// The inputs of the ListChangeSets operation.
/// </summary>
public sealed record ListChangeSetsRequest
{
    public required ActionListChangeSetsRequest Body { get; init; }
}
