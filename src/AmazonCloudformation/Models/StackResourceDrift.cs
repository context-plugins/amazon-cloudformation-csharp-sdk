using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackResourceDrift
{
    /// <summary>
    /// The ID of the stack.
    /// </summary>
    [JsonPropertyName("StackId")]
    public required string StackId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Context information that enables CloudFormation to uniquely identify a resource. CloudFormation uses context key-value pairs in cases where a resource's logical and physical IDs aren't enough to uniquely identify that resource. Each context key-value pair specifies a unique resource that contains the targeted resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhysicalResourceIdContext")]
    public IReadOnlyList<PhysicalResourceIdContextKeyValuePair>? PhysicalResourceIdContext { get; init; }

    /// <summary>
    /// The type of the resource.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A JSON structure that contains the expected property values of the stack resource, as defined in the stack template and any values specified as template parameters. For resources whose StackResourceDriftStatus is DELETED, this structure will not be present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedProperties")]
    public string? ExpectedProperties { get; init; }

    /// <summary>
    /// A JSON structure that contains the actual property values of the stack resource. For resources whose StackResourceDriftStatus is DELETED, this structure will not be present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualProperties")]
    public string? ActualProperties { get; init; }

    /// <summary>
    /// A collection of the resource properties whose actual values differ from their expected values. These will be present only for resources whose StackResourceDriftStatus is MODIFIED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropertyDifferences")]
    public IReadOnlyList<PropertyDifference>? PropertyDifferences { get; init; }

    /// <summary>
    /// Status of the resource's actual configuration compared to its expected configuration. DELETED: The resource differs from its expected template configuration because the resource has been deleted. MODIFIED: One or more resource properties differ from their expected values (as defined in the stack template and any values specified as template parameters). IN_SYNC: The resource's actual configuration matches its expected template configuration. NOT_CHECKED: CloudFormation does not currently return this value. UNKNOWN: CloudFormation could not run drift detection for the resource. See the DriftSta
    /// </summary>
    [JsonPropertyName("StackResourceDriftStatus")]
    public required StackResourceDriftStatus StackResourceDriftStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time at which CloudFormation performed drift detection on the stack resource.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModuleInfo")]
    public ModuleInfo? ModuleInfo { get; init; }

    /// <summary>
    /// The reason for the drift status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriftStatusReason")]
    public string? DriftStatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackResourceDrift? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StackId.ValueEquals(other.StackId)
            && LogicalResourceId.ValueEquals(other.LogicalResourceId)
            && PhysicalResourceId.ValueEquals(other.PhysicalResourceId)
            && PhysicalResourceIdContext.ValueEquals(other.PhysicalResourceIdContext)
            && ResourceType.ValueEquals(other.ResourceType)
            && ExpectedProperties.ValueEquals(other.ExpectedProperties)
            && ActualProperties.ValueEquals(other.ActualProperties)
            && PropertyDifferences.ValueEquals(other.PropertyDifferences)
            && StackResourceDriftStatus.ValueEquals(other.StackResourceDriftStatus)
            && Timestamp.ValueEquals(other.Timestamp)
            && ModuleInfo.ValueEquals(other.ModuleInfo)
            && DriftStatusReason.ValueEquals(other.DriftStatusReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StackId);
        hash.AddValue(LogicalResourceId);
        hash.AddValue(PhysicalResourceId);
        hash.AddValue(PhysicalResourceIdContext);
        hash.AddValue(ResourceType);
        hash.AddValue(ExpectedProperties);
        hash.AddValue(ActualProperties);
        hash.AddValue(PropertyDifferences);
        hash.AddValue(StackResourceDriftStatus);
        hash.AddValue(Timestamp);
        hash.AddValue(ModuleInfo);
        hash.AddValue(DriftStatusReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
