using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackInstanceApi;

/// <summary>
/// The inputs of the ListStackInstances operation.
/// </summary>
public sealed record ListStackInstancesRequest
{
    public required ActionListStackInstancesRequest Body { get; init; }
}
