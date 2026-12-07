using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.GeneratedTemplate;

/// <summary>
/// The inputs of the UpdateGeneratedTemplate operation.
/// </summary>
public sealed record UpdateGeneratedTemplateRequest
{
    public required ActionUpdateGeneratedTemplateRequest Body { get; init; }
}
