using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListExports operation.
/// </summary>
public sealed record ListExportsRequest
{
    public required ActionListExportsRequest Body { get; init; }
}
