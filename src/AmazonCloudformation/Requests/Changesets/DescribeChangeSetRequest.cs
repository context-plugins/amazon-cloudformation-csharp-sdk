using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Changesets;

/// <summary>
/// The inputs of the DescribeChangeSet operation.
/// </summary>
public sealed record DescribeChangeSetRequest
{
    public required ActionDescribeChangeSetRequest Body { get; init; }
}
