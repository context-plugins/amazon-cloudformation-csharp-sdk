using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record TemplateProgress
{
    /// <summary>
    /// The number of resources that succeeded the template generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesSucceeded")]
    public int? ResourcesSucceeded { get; init; }

    /// <summary>
    /// The number of resources that failed the template generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesFailed")]
    public int? ResourcesFailed { get; init; }

    /// <summary>
    /// The number of resources that are in-process for the template generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesProcessing")]
    public int? ResourcesProcessing { get; init; }

    /// <summary>
    /// The number of resources that are still pending the template generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesPending")]
    public int? ResourcesPending { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
