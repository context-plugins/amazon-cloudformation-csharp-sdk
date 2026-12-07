using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the CancelUpdateStack operation.
/// </summary>
public sealed record CancelUpdateStackRequest
{
    public required ActionCancelUpdateStackRequest Body { get; init; }
}
