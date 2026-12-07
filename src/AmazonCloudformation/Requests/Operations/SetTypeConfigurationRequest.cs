using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the SetTypeConfiguration operation.
/// </summary>
public sealed record SetTypeConfigurationRequest
{
    public required ActionSetTypeConfigurationRequest Body { get; init; }
}
