using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.TypeApi;

/// <summary>
/// The inputs of the RegisterType operation.
/// </summary>
public sealed record RegisterTypeRequest
{
    public required ActionRegisterTypeRequest Body { get; init; }
}
