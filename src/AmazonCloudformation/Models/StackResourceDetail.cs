using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackResourceDetail
{
    /// <summary>
    /// The name associated with the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackName")]
    public string? StackName { get; init; }

    /// <summary>
    /// Unique identifier of the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackId")]
    public string? StackId { get; init; }

    /// <summary>
    /// The logical name of the resource specified in the template.
    /// </summary>
    [JsonPropertyName("LogicalResourceId")]
    public required string LogicalResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name or unique identifier that corresponds to a physical instance ID of a resource supported by CloudFormation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhysicalResourceId")]
    public string? PhysicalResourceId { get; init; }

    /// <summary>
    /// Type of resource. For more information, see Amazon Web Services resource and property types reference in the CloudFormation User Guide.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time the status was updated.
    /// </summary>
    [JsonPropertyName("LastUpdatedTimestamp")]
    public required DateTimeOffset LastUpdatedTimestamp { get; init; }

    /// <summary>
    /// Current status of the resource.
    /// </summary>
    [JsonPropertyName("ResourceStatus")]
    public required ResourceStatusAwsCloudFormationOperationsApi ResourceStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Success/failure message associated with the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceStatusReason")]
    public string? ResourceStatusReason { get; init; }

    /// <summary>
    /// User defined description associated with the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The content of the Metadata attribute declared for the resource. For more information, see Metadata attribute in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata")]
    public string? Metadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriftInformation")]
    public StackResourceDriftInformation? DriftInformation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModuleInfo")]
    public ModuleInfo? ModuleInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
