using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackInstanceApi;

/// <summary>
/// The inputs of the CreateStackInstances operation.
/// </summary>
public sealed record CreateStackInstancesRequest
{
    public required ActionCreateStackInstancesRequest Body { get; init; }
}
