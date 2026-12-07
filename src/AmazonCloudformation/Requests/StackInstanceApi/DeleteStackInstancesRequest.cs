using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackInstanceApi;

/// <summary>
/// The inputs of the DeleteStackInstances operation.
/// </summary>
public sealed record DeleteStackInstancesRequest
{
    public required ActionDeleteStackInstancesRequest Body { get; init; }
}
