using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the ActivateOrganizationsAccess operation.
/// </summary>
public sealed record ActivateOrganizationsAccessRequest
{
    public required ActionActivateOrganizationsAccessRequest Body { get; init; }
}
