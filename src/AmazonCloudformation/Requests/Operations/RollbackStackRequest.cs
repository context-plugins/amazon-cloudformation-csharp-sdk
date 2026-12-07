using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the RollbackStack operation.
/// </summary>
public sealed record RollbackStackRequest
{
    public required ActionRollbackStackRequest Body { get; init; }
}
