using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Changesets;

/// <summary>
/// The inputs of the CreateChangeSet operation.
/// </summary>
public sealed record CreateChangeSetRequest
{
    public required ActionCreateChangeSetRequest Body { get; init; }
}
