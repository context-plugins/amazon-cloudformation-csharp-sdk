using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.TypeApi;

/// <summary>
/// The inputs of the TestType operation.
/// </summary>
public sealed record TestTypeRequest
{
    public required ActionTestTypeRequest Body { get; init; }
}
