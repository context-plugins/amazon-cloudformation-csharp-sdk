using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Changesets;

/// <summary>
/// The inputs of the DeleteChangeSet operation.
/// </summary>
public sealed record DeleteChangeSetRequest
{
    public required ActionDeleteChangeSetRequest Body { get; init; }
}
