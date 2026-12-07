using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Stacks;

/// <summary>
/// The inputs of the DeleteStack operation.
/// </summary>
public sealed record DeleteStackRequest
{
    public required ActionDeleteStackRequest Body { get; init; }
}
