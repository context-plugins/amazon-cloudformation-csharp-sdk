using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Templates;

/// <summary>
/// The inputs of the GetTemplate operation.
/// </summary>
public sealed record GetTemplateRequest
{
    public required ActionGetTemplateRequest Body { get; init; }
}
