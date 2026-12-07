using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ContinueUpdateRollback operation.
/// </summary>
public sealed record ContinueUpdateRollbackRequest
{
    public required ActionContinueUpdateRollbackRequest Body { get; init; }
}
