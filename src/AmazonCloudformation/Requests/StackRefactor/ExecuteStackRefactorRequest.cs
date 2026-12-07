using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackRefactor;

/// <summary>
/// The inputs of the ExecuteStackRefactor operation.
/// </summary>
public sealed record ExecuteStackRefactorRequest
{
    public required ActionExecuteStackRefactorRequest Body { get; init; }
}
