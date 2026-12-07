using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Changesets;

/// <summary>
/// The inputs of the ExecuteChangeSet operation.
/// </summary>
public sealed record ExecuteChangeSetRequest
{
    public required ActionExecuteChangeSetRequest Body { get; init; }
}
