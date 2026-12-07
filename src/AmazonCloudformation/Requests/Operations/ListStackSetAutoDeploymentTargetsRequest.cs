using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListStackSetAutoDeploymentTargets operation.
/// </summary>
public sealed record ListStackSetAutoDeploymentTargetsRequest
{
    public required ActionListStackSetAutoDeploymentTargetsRequest Body { get; init; }
}
