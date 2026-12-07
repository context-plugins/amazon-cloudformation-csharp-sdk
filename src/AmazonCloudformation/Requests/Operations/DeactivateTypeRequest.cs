using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DeactivateType operation.
/// </summary>
public sealed record DeactivateTypeRequest
{
    public required ActionDeactivateTypeRequest Body { get; init; }
}
