using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.GeneratedTemplate;

/// <summary>
/// The inputs of the CreateGeneratedTemplate operation.
/// </summary>
public sealed record CreateGeneratedTemplateRequest
{
    public required ActionCreateGeneratedTemplateRequest Body { get; init; }
}
