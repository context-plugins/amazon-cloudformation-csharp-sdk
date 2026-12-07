using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Templates;

/// <summary>
/// The inputs of the GetTemplateSummary2 operation.
/// </summary>
public sealed record GetTemplateSummary2Request
{
    public required ActionGetTemplateSummaryRequest Body { get; init; }
}
