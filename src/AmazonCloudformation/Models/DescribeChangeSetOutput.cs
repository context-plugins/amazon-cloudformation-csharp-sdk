using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DescribeChangeSetOutput
{
    /// <summary>
    /// The name of the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeSetName")]
    public string? ChangeSetName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeSetId")]
    public string? ChangeSetId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the stack that's associated with the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackId")]
    public string? StackId { get; init; }

    /// <summary>
    /// The name of the stack that's associated with the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackName")]
    public string? StackName { get; init; }

    /// <summary>
    /// Information about the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of Parameter structures that describes the input parameters and their values used to create the change set. For more information, see the Parameter data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<Parameter>? Parameters { get; init; }

    /// <summary>
    /// The start time when the change set was created, in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// If the change set execution status is AVAILABLE, you can execute the change set. If you can't execute the change set, the status indicates why. For example, a change set might be in an UNAVAILABLE state because CloudFormation is still creating it or in an OBSOLETE state because the stack was already updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionStatus")]
    public ExecutionStatus? ExecutionStatus { get; init; }

    /// <summary>
    /// The current status of the change set, such as CREATE_PENDING, CREATE_COMPLETE, or FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusDescribeChangeSetOutput? Status { get; init; }

    /// <summary>
    /// A description of the change set's status. For example, if your attempt to create a change set failed, CloudFormation shows the error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The drift status of the stack when the change set was created. Valid values: DRIFTED – The stack has drifted from its last deployment. IN_SYNC – The stack is in sync with its last deployment. NOT_CHECKED – CloudFormation doesn’t currently return this value. UNKNOWN – The drift status could not be determined. Only present for drift-aware change sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackDriftStatus")]
    public StackDriftStatus? StackDriftStatus { get; init; }

    /// <summary>
    /// The ARNs of the Amazon SNS topics that will be associated with the stack if you execute the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationARNs")]
    public IReadOnlyList<string>? NotificationArNs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackConfiguration")]
    public RollbackConfiguration? RollbackConfiguration { get; init; }

    /// <summary>
    /// If you execute the change set, the list of capabilities that were explicitly acknowledged when the change set was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capabilities")]
    public IReadOnlyList<Capability>? Capabilities { get; init; }

    /// <summary>
    /// If you execute the change set, the tags that will be associated with the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// A list of Change structures that describes the resources CloudFormation changes if you execute the change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Changes")]
    public IReadOnlyList<Change>? Changes { get; init; }

    /// <summary>
    /// If the output exceeds 1 MB, a string that identifies the next page of changes. If there is no additional page, this value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Verifies if IncludeNestedStacks is set to True.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeNestedStacks")]
    public bool? IncludeNestedStacks { get; init; }

    /// <summary>
    /// Specifies the change set ID of the parent change set in the current nested change set hierarchy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParentChangeSetId")]
    public string? ParentChangeSetId { get; init; }

    /// <summary>
    /// Specifies the change set ID of the root change set in the current nested change set hierarchy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootChangeSetId")]
    public string? RootChangeSetId { get; init; }

    /// <summary>
    /// Determines what action will be taken if stack creation fails. When this parameter is specified, the DisableRollback parameter to the ExecuteChangeSet API operation must not be specified. This must be one of these values: DELETE - Deletes the change set if the stack creation fails. This is only valid when the ChangeSetType parameter is set to CREATE. If the deletion of the stack fails, the status of the stack is DELETE_FAILED. DO_NOTHING - if the stack creation fails, do nothing. This is equivalent to specifying true for the DisableRollback parameter to the ExecuteChangeSet API operation. ROLLB
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnStackFailure")]
    public OnStackFailureDescribeChangeSetOutput? OnStackFailure { get; init; }

    /// <summary>
    /// Indicates if the change set imports resources that already exist. This parameter can only import resources that have custom names in templates. To import resources that do not accept custom names, such as EC2 instances, use the resource import feature instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportExistingResources")]
    public bool? ImportExistingResources { get; init; }

    /// <summary>
    /// The deployment mode specified when the change set was created. Valid value is REVERT_DRIFT. Only present for drift-aware change sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentMode")]
    public DeploymentModeDescribeChangeSetOutput? DeploymentMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentConfig")]
    public DeploymentConfig? DeploymentConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeChangeSetOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChangeSetName.ValueEquals(other.ChangeSetName)
            && ChangeSetId.ValueEquals(other.ChangeSetId)
            && StackId.ValueEquals(other.StackId)
            && StackName.ValueEquals(other.StackName)
            && Description.ValueEquals(other.Description)
            && Parameters.ValueEquals(other.Parameters)
            && CreationTime.ValueEquals(other.CreationTime)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && StackDriftStatus.ValueEquals(other.StackDriftStatus)
            && NotificationArNs.ValueEquals(other.NotificationArNs)
            && RollbackConfiguration.ValueEquals(other.RollbackConfiguration)
            && Capabilities.ValueEquals(other.Capabilities)
            && Tags.ValueEquals(other.Tags)
            && Changes.ValueEquals(other.Changes)
            && NextToken.ValueEquals(other.NextToken)
            && IncludeNestedStacks.ValueEquals(other.IncludeNestedStacks)
            && ParentChangeSetId.ValueEquals(other.ParentChangeSetId)
            && RootChangeSetId.ValueEquals(other.RootChangeSetId)
            && OnStackFailure.ValueEquals(other.OnStackFailure)
            && ImportExistingResources.ValueEquals(other.ImportExistingResources)
            && DeploymentMode.ValueEquals(other.DeploymentMode)
            && DeploymentConfig.ValueEquals(other.DeploymentConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChangeSetName);
        hash.AddValue(ChangeSetId);
        hash.AddValue(StackId);
        hash.AddValue(StackName);
        hash.AddValue(Description);
        hash.AddValue(Parameters);
        hash.AddValue(CreationTime);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(StackDriftStatus);
        hash.AddValue(NotificationArNs);
        hash.AddValue(RollbackConfiguration);
        hash.AddValue(Capabilities);
        hash.AddValue(Tags);
        hash.AddValue(Changes);
        hash.AddValue(NextToken);
        hash.AddValue(IncludeNestedStacks);
        hash.AddValue(ParentChangeSetId);
        hash.AddValue(RootChangeSetId);
        hash.AddValue(OnStackFailure);
        hash.AddValue(ImportExistingResources);
        hash.AddValue(DeploymentMode);
        hash.AddValue(DeploymentConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
