using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the GetHookResult operation.
/// </summary>
public sealed record GetHookResultRequest
{
    public required ActionGetHookResultRequest Body { get; init; }
}
