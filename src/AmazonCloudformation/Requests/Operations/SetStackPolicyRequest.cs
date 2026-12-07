using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the SetStackPolicy operation.
/// </summary>
public sealed record SetStackPolicyRequest
{
    public required ActionSetStackPolicyRequest Body { get; init; }
}
