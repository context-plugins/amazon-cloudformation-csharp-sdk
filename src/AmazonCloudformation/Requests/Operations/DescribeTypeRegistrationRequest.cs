using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTypeRegistration operation.
/// </summary>
public sealed record DescribeTypeRegistrationRequest
{
    public required ActionDescribeTypeRegistrationRequest Body { get; init; }
}
