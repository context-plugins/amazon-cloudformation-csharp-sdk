using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListImports operation.
/// </summary>
public sealed record ListImportsRequest
{
    public required ActionListImportsRequest Body { get; init; }
}
