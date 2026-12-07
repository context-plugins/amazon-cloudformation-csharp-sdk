using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ImportStacksToStackSetOutput
{
    /// <summary>
    /// The unique identifier for the StackSet operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationId")]
    public string? OperationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
