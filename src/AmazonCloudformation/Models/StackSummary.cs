using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackSummary
{
    /// <summary>
    /// Unique stack identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackId")]
    public string? StackId { get; init; }

    /// <summary>
    /// The name associated with the stack.
    /// </summary>
    [JsonPropertyName("StackName")]
    public required string StackName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The template description of the template used to create the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateDescription")]
    public string? TemplateDescription { get; init; }

    /// <summary>
    /// The time the stack was created.
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The time the stack was last updated. This field will only be returned if the stack has been updated at least once.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTime")]
    public DateTimeOffset? LastUpdatedTime { get; init; }

    /// <summary>
    /// The time the stack was deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionTime")]
    public DateTimeOffset? DeletionTime { get; init; }

    /// <summary>
    /// The current status of the stack.
    /// </summary>
    [JsonPropertyName("StackStatus")]
    public required StackStatusStackSummary StackStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Success/Failure message associated with the stack status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackStatusReason")]
    public string? StackStatusReason { get; init; }

    /// <summary>
    /// For nested stacks, the stack ID of the direct parent of this stack. For the first level of nested stacks, the root stack is also the parent stack. For more information, see Nested stacks in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentId")]
    public string? ParentId { get; init; }

    /// <summary>
    /// For nested stacks, the stack ID of the top-level stack to which the nested stack ultimately belongs. For more information, see Nested stacks in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootId")]
    public string? RootId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriftInformation")]
    public StackDriftInformationSummary? DriftInformation { get; init; }

    /// <summary>
    /// Information about the most recent operations performed on this stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastOperations")]
    public IReadOnlyList<OperationEntry>? LastOperations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StackId.ValueEquals(other.StackId)
            && StackName.ValueEquals(other.StackName)
            && TemplateDescription.ValueEquals(other.TemplateDescription)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && DeletionTime.ValueEquals(other.DeletionTime)
            && StackStatus.ValueEquals(other.StackStatus)
            && StackStatusReason.ValueEquals(other.StackStatusReason)
            && ParentId.ValueEquals(other.ParentId)
            && RootId.ValueEquals(other.RootId)
            && DriftInformation.ValueEquals(other.DriftInformation)
            && LastOperations.ValueEquals(other.LastOperations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StackId);
        hash.AddValue(StackName);
        hash.AddValue(TemplateDescription);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(DeletionTime);
        hash.AddValue(StackStatus);
        hash.AddValue(StackStatusReason);
        hash.AddValue(ParentId);
        hash.AddValue(RootId);
        hash.AddValue(DriftInformation);
        hash.AddValue(LastOperations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
