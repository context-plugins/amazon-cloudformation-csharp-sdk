using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ListTypeRegistrations operation.
/// </summary>
public sealed record ListTypeRegistrationsRequest
{
    public required ActionListTypeRegistrationsRequest Body { get; init; }
}
