using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAccountLimits operation.
/// </summary>
public sealed record DescribeAccountLimitsRequest
{
    public required ActionDescribeAccountLimitsRequest Body { get; init; }
}
