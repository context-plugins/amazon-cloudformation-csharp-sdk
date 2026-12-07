using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the SetTypeDefaultVersion operation.
/// </summary>
public sealed record SetTypeDefaultVersionRequest
{
    public required ActionSetTypeDefaultVersionRequest Body { get; init; }
}
