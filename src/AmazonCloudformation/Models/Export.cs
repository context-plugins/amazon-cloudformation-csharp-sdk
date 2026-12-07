using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record Export
{
    /// <summary>
    /// The stack that contains the exported output name and value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportingStackId")]
    public string? ExportingStackId { get; init; }

    /// <summary>
    /// The name of exported output value. Use this name and the Fn::ImportValue function to import the associated value into other stacks. The name is defined in the Export field in the associated stack's Outputs section.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The value of the exported output, such as a resource physical ID. This value is defined in the Export field in the associated stack's Outputs section.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public string? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
