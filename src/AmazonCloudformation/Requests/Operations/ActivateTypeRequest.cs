using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ActivateType operation.
/// </summary>
public sealed record ActivateTypeRequest
{
    public required ActionActivateTypeRequest Body { get; init; }
}
