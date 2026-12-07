using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeOrganizationsAccess operation.
/// </summary>
public sealed record DescribeOrganizationsAccessRequest
{
    public required ActionDescribeOrganizationsAccessRequest Body { get; init; }
}
