using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Stacks;

/// <summary>
/// The inputs of the UpdateStack operation.
/// </summary>
public sealed record UpdateStackRequest
{
    public required ActionUpdateStackRequest Body { get; init; }
}
