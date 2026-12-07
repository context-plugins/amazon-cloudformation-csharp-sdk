using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ResourceDriftIgnoredAttribute
{
    /// <summary>
    /// Path of the resource attribute for which drift was ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// Reason why drift was ignored for the attribute, can have 3 possible values: WRITE_ONLY_PROPERTY – Property is not included in read response for the resource’s live state. MANAGED_BY_AWS – Property is managed by an Amazon Web Services service and is expected to be dynamically modified. SENSITIVE_PROPERTY – Property has a sensitive value, such as an Amazon Web Services Secrets Manager value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Reason")]
    public Reason? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
