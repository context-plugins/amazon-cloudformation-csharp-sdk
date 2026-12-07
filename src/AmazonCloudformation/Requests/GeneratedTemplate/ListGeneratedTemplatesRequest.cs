using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.GeneratedTemplate;

/// <summary>
/// The inputs of the ListGeneratedTemplates operation.
/// </summary>
public sealed record ListGeneratedTemplatesRequest
{
    public required ActionListGeneratedTemplatesRequest Body { get; init; }
}
