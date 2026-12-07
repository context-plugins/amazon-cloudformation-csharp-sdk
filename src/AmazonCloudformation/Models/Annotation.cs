using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record Annotation
{
    /// <summary>
    /// An identifier for the evaluation logic that was used when invoking the Hook. For Control Tower, this is the control ID. For Guard, this is the rule ID. For Lambda and custom Hooks, this is a user-defined identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnnotationName")]
    public string? AnnotationName { get; init; }

    /// <summary>
    /// The status of the Hook invocation from the downstream service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAnnotation? Status { get; init; }

    /// <summary>
    /// The explanation for the specific status assigned to this Hook invocation. For example, "Bucket does not block public access".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// Suggests what to change if your Hook returns a FAILED status. For example, "Block public access to the bucket".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemediationMessage")]
    public string? RemediationMessage { get; init; }

    /// <summary>
    /// A URL that you can access for additional remediation guidance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemediationLink")]
    public string? RemediationLink { get; init; }

    /// <summary>
    /// The relative risk associated with any violations of this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeverityLevel")]
    public SeverityLevel? SeverityLevel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
