using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackInstanceApi;

/// <summary>
/// The inputs of the UpdateStackInstances operation.
/// </summary>
public sealed record UpdateStackInstancesRequest
{
    public required ActionUpdateStackInstancesRequest Body { get; init; }
}
