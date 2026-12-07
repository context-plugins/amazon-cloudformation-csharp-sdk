using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.TypeApi;

/// <summary>
/// The inputs of the DeregisterType operation.
/// </summary>
public sealed record DeregisterTypeRequest
{
    public required ActionDeregisterTypeRequest Body { get; init; }
}
