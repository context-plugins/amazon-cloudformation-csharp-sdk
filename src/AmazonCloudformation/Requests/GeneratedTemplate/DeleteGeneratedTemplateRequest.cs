using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.GeneratedTemplate;

/// <summary>
/// The inputs of the DeleteGeneratedTemplate operation.
/// </summary>
public sealed record DeleteGeneratedTemplateRequest
{
    public required ActionDeleteGeneratedTemplateRequest Body { get; init; }
}
