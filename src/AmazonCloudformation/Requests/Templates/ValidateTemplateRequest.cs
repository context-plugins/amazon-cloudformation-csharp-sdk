using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Templates;

/// <summary>
/// The inputs of the ValidateTemplate operation.
/// </summary>
public sealed record ValidateTemplateRequest
{
    public required ActionValidateTemplateRequest Body { get; init; }
}
