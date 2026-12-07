using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the UpdateTerminationProtection operation.
/// </summary>
public sealed record UpdateTerminationProtectionRequest
{
    public required ActionUpdateTerminationProtectionRequest Body { get; init; }
}
