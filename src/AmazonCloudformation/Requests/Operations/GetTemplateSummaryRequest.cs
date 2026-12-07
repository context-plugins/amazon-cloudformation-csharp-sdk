using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the GetTemplateSummary operation.
/// </summary>
public sealed record GetTemplateSummaryRequest
{
    public required ActionGetTemplateSummaryRequest Body { get; init; }
}
