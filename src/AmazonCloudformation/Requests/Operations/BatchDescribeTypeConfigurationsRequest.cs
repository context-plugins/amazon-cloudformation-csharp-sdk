using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the BatchDescribeTypeConfigurations operation.
/// </summary>
public sealed record BatchDescribeTypeConfigurationsRequest
{
    public required ActionBatchDescribeTypeConfigurationsRequest Body { get; init; }
}
