using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Stacks;

/// <summary>
/// The inputs of the CreateStack operation.
/// </summary>
public sealed record CreateStackRequest
{
    public required ActionCreateStackRequest Body { get; init; }
}
