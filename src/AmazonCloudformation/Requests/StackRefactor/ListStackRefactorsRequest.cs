using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackRefactor;

/// <summary>
/// The inputs of the ListStackRefactors operation.
/// </summary>
public sealed record ListStackRefactorsRequest
{
    public required ActionListStackRefactorsRequest Body { get; init; }
}
