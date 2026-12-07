using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListStackRefactorActions operation.
/// </summary>
public sealed record ListStackRefactorActionsRequest
{
    public required ActionListStackRefactorActionsRequest Body { get; init; }
}
