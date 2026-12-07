using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record LiveResourceDrift
{
    /// <summary>
    /// The configuration value from the previous CloudFormation deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousValue")]
    public string? PreviousValue { get; init; }

    /// <summary>
    /// The current live configuration value of the resource property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualValue")]
    public string? ActualValue { get; init; }

    /// <summary>
    /// The timestamp when drift was detected for this resource property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriftDetectionTimestamp")]
    public DateTimeOffset? DriftDetectionTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
