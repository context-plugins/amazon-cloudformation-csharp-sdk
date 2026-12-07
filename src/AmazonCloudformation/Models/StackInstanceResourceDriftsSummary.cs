using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackInstanceResourceDriftsSummary
{
    /// <summary>
    /// The ID of the stack instance.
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
    /// Type of resource. For more information, see Amazon Web Services resource and property types reference in the CloudFormation User Guide.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of the actual configuration of the resource compared to its expected configuration. These will be present only for resources whose StackInstanceResourceDriftStatus is MODIFIED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PropertyDifferences")]
    public IReadOnlyList<PropertyDifference>? PropertyDifferences { get; init; }

    /// <summary>
    /// The drift status of the resource in a stack instance. DELETED: The resource differs from its expected template configuration in that the resource has been deleted. MODIFIED: One or more resource properties differ from their expected template values. IN_SYNC: The resource's actual configuration matches its expected template configuration. NOT_CHECKED: CloudFormation doesn't currently return this value.
    /// </summary>
    [JsonPropertyName("StackResourceDriftStatus")]
    public required StackResourceDriftStatusStackInstanceResourceDriftsSummary StackResourceDriftStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time at which the stack instance drift detection operation was initiated.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackInstanceResourceDriftsSummary? other)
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
            && PropertyDifferences.ValueEquals(other.PropertyDifferences)
            && StackResourceDriftStatus.ValueEquals(other.StackResourceDriftStatus)
            && Timestamp.ValueEquals(other.Timestamp)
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
        hash.AddValue(PropertyDifferences);
        hash.AddValue(StackResourceDriftStatus);
        hash.AddValue(Timestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
