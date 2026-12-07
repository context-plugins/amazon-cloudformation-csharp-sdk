using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListStackInstanceResourceDrifts operation.
/// </summary>
public sealed record ListStackInstanceResourceDriftsRequest
{
    public required ActionListStackInstanceResourceDriftsRequest Body { get; init; }
}
