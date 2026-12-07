using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackRefactor;

/// <summary>
/// The inputs of the CreateStackRefactor operation.
/// </summary>
public sealed record CreateStackRefactorRequest
{
    public required ActionCreateStackRefactorRequest Body { get; init; }
}
