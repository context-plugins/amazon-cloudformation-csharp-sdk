using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record DescribeStackSetOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackSet")]
    public StackSet? StackSet { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
