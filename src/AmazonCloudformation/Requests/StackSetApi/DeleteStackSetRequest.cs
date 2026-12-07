using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackSetApi;

/// <summary>
/// The inputs of the DeleteStackSet operation.
/// </summary>
public sealed record DeleteStackSetRequest
{
    public required ActionDeleteStackSetRequest Body { get; init; }
}
