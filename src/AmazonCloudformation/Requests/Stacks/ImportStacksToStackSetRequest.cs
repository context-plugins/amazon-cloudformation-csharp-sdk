using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Stacks;

/// <summary>
/// The inputs of the ImportStacksToStackSet operation.
/// </summary>
public sealed record ImportStacksToStackSetRequest
{
    public required ActionImportStacksToStackSetRequest Body { get; init; }
}
