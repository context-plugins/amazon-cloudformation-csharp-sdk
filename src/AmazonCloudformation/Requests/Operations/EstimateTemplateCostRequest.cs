using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the EstimateTemplateCost operation.
/// </summary>
public sealed record EstimateTemplateCostRequest
{
    public required ActionEstimateTemplateCostRequest Body { get; init; }
}
