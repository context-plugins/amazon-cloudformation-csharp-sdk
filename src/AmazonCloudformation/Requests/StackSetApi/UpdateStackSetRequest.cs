using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetApi;

/// <summary>
/// The inputs of the UpdateStackSet operation.
/// </summary>
public sealed record UpdateStackSetRequest
{
    public required ActionUpdateStackSetRequest Body { get; init; }
}
