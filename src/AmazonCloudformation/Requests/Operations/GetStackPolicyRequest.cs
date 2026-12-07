using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the GetStackPolicy operation.
/// </summary>
public sealed record GetStackPolicyRequest
{
    public required ActionGetStackPolicyRequest Body { get; init; }
}
