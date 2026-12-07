using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DeactivateOrganizationsAccess operation.
/// </summary>
public sealed record DeactivateOrganizationsAccessRequest
{
    public required ActionDeactivateOrganizationsAccessRequest Body { get; init; }
}
