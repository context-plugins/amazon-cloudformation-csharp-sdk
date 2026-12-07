using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackModel
{
    /// <summary>
    /// Unique identifier of the stack.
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
    /// The unique ID of the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeSetId")]
    public string? ChangeSetId { get; init; }

    /// <summary>
    /// A user-defined description associated with the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of Parameter structures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<Parameter>? Parameters { get; init; }

    /// <summary>
    /// The time at which the stack was created.
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The time the stack was deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionTime")]
    public DateTimeOffset? DeletionTime { get; init; }

    /// <summary>
    /// The time the stack was last updated. This field will only be returned if the stack has been updated at least once.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTime")]
    public DateTimeOffset? LastUpdatedTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackConfiguration")]
    public RollbackConfiguration? RollbackConfiguration { get; init; }

    /// <summary>
    /// Current status of the stack.
    /// </summary>
    [JsonPropertyName("StackStatus")]
    public required StackStatus StackStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Success/failure message associated with the stack status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackStatusReason")]
    public string? StackStatusReason { get; init; }

    /// <summary>
    /// Boolean to enable or disable rollback on stack creation failures: true: disable rollback. false: enable rollback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableRollback")]
    public bool? DisableRollback { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentConfig")]
    public DeploymentConfig? DeploymentConfig { get; init; }

    /// <summary>
    /// Amazon SNS topic Amazon Resource Names (ARNs) to which stack related events are published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationARNs")]
    public IReadOnlyList<string>? NotificationArNs { get; init; }

    /// <summary>
    /// The amount of time within which stack creation should complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeoutInMinutes")]
    public int? TimeoutInMinutes { get; init; }

    /// <summary>
    /// The capabilities allowed in the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capabilities")]
    public IReadOnlyList<Capability>? Capabilities { get; init; }

    /// <summary>
    /// A list of output structures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outputs")]
    public IReadOnlyList<Output>? Outputs { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role that's associated with the stack. During a stack operation, CloudFormation uses this role's credentials to make calls on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleARN")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// A list of Tags that specify information about the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Whether termination protection is enabled for the stack. For nested stacks, termination protection is set on the root stack and can't be changed directly on the nested stack. For more information, see Protect a CloudFormation stack from being deleted in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableTerminationProtection")]
    public bool? EnableTerminationProtection { get; init; }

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
    public StackDriftInformation? DriftInformation { get; init; }

    /// <summary>
    /// When set to true, newly created resources are deleted when the operation rolls back. This includes newly created resources marked with a deletion policy of Retain. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetainExceptOnCreate")]
    public bool? RetainExceptOnCreate { get; init; }

    /// <summary>
    /// Specifies the deletion mode for the stack. Possible values are: STANDARD - Use the standard behavior. Specifying this value is the same as not specifying this parameter. FORCE_DELETE_STACK - Delete the stack if it's stuck in a DELETE_FAILED state due to resource deletion failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionMode")]
    public DeletionMode? DeletionMode { get; init; }

    /// <summary>
    /// The detailed status of the resource or stack. If CONFIGURATION_COMPLETE is present, the resource or resource configuration phase has completed and the stabilization of the resources is in progress. The StackSets CONFIGURATION_COMPLETE when all of the resources in the stack have reached that event. For more information, see Understand CloudFormation stack creation events in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetailedStatus")]
    public DetailedStatusAwsCloudFormationStacksApi? DetailedStatus { get; init; }

    /// <summary>
    /// Information about the most recent operations performed on this stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastOperations")]
    public IReadOnlyList<OperationEntry>? LastOperations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StackId.ValueEquals(other.StackId)
            && StackName.ValueEquals(other.StackName)
            && ChangeSetId.ValueEquals(other.ChangeSetId)
            && Description.ValueEquals(other.Description)
            && Parameters.ValueEquals(other.Parameters)
            && CreationTime.ValueEquals(other.CreationTime)
            && DeletionTime.ValueEquals(other.DeletionTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && RollbackConfiguration.ValueEquals(other.RollbackConfiguration)
            && StackStatus.ValueEquals(other.StackStatus)
            && StackStatusReason.ValueEquals(other.StackStatusReason)
            && DisableRollback.ValueEquals(other.DisableRollback)
            && DeploymentConfig.ValueEquals(other.DeploymentConfig)
            && NotificationArNs.ValueEquals(other.NotificationArNs)
            && TimeoutInMinutes.ValueEquals(other.TimeoutInMinutes)
            && Capabilities.ValueEquals(other.Capabilities)
            && Outputs.ValueEquals(other.Outputs)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && EnableTerminationProtection.ValueEquals(other.EnableTerminationProtection)
            && ParentId.ValueEquals(other.ParentId)
            && RootId.ValueEquals(other.RootId)
            && DriftInformation.ValueEquals(other.DriftInformation)
            && RetainExceptOnCreate.ValueEquals(other.RetainExceptOnCreate)
            && DeletionMode.ValueEquals(other.DeletionMode)
            && DetailedStatus.ValueEquals(other.DetailedStatus)
            && LastOperations.ValueEquals(other.LastOperations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StackId);
        hash.AddValue(StackName);
        hash.AddValue(ChangeSetId);
        hash.AddValue(Description);
        hash.AddValue(Parameters);
        hash.AddValue(CreationTime);
        hash.AddValue(DeletionTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(RollbackConfiguration);
        hash.AddValue(StackStatus);
        hash.AddValue(StackStatusReason);
        hash.AddValue(DisableRollback);
        hash.AddValue(DeploymentConfig);
        hash.AddValue(NotificationArNs);
        hash.AddValue(TimeoutInMinutes);
        hash.AddValue(Capabilities);
        hash.AddValue(Outputs);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(EnableTerminationProtection);
        hash.AddValue(ParentId);
        hash.AddValue(RootId);
        hash.AddValue(DriftInformation);
        hash.AddValue(RetainExceptOnCreate);
        hash.AddValue(DeletionMode);
        hash.AddValue(DetailedStatus);
        hash.AddValue(LastOperations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
