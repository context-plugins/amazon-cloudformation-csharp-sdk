using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetApi;

/// <summary>
/// The inputs of the CreateStackSet operation.
/// </summary>
public sealed record CreateStackSetRequest
{
    public required ActionCreateStackSetRequest Body { get; init; }
}
