using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackInstance
{
    /// <summary>
    /// The name or unique ID of the StackSet that the stack instance is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackSetId")]
    public string? StackSetId { get; init; }

    /// <summary>
    /// The name of the Amazon Web Services Region that the stack instance is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Region")]
    public string? Region { get; init; }

    /// <summary>
    /// [Self-managed permissions] The name of the Amazon Web Services account that the stack instance is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Account")]
    public string? Account { get; init; }

    /// <summary>
    /// The ID of the stack instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackId")]
    public string? StackId { get; init; }

    /// <summary>
    /// A list of parameters from the StackSet template whose values have been overridden in this stack instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterOverrides")]
    public IReadOnlyList<Parameter>? ParameterOverrides { get; init; }

    /// <summary>
    /// The status of the stack instance, in terms of its synchronization with its associated stack set. INOPERABLE: A DeleteStackInstances operation has failed and left the stack in an unstable state. Stacks in this state are excluded from further UpdateStackSet operations. You might need to perform a DeleteStackInstances operation, with RetainStacks set to true, to delete the stack instance, and then delete the stack manually. INOPERABLE can be returned here when the cause is a failed import. If it's due to a failed import, the operation can be retried once the failures are fixed. To see if this is
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsCloudFormationStackInstanceApi? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackInstanceStatus")]
    public StackInstanceComprehensiveStatus? StackInstanceStatus { get; init; }

    /// <summary>
    /// The explanation for the specific status code that's assigned to this stack instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// [Service-managed permissions] The organization root ID or organizational unit (OU) IDs that you specified for DeploymentTargets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitId")]
    public string? OrganizationalUnitId { get; init; }

    /// <summary>
    /// Status of the stack instance's actual configuration compared to the expected template and parameter configuration of the StackSet it belongs to. DRIFTED: The stack differs from the expected template and parameter configuration of the StackSet it belongs to. A stack instance is considered to have drifted if one or more of the resources in the associated stack have drifted. NOT_CHECKED: CloudFormation hasn't checked if the stack instance differs from its expected StackSet configuration. IN_SYNC: The stack instance's actual configuration matches its expected StackSset configuration. UNKNOWN: This
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DriftStatus")]
    public DriftStatus? DriftStatus { get; init; }

    /// <summary>
    /// Most recent time when CloudFormation performed a drift detection operation on the stack instance. This value will be NULL for any stack instance that drift detection hasn't yet been performed on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastDriftCheckTimestamp")]
    public DateTimeOffset? LastDriftCheckTimestamp { get; init; }

    /// <summary>
    /// The last unique ID of a StackSet operation performed on a stack instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastOperationId")]
    public string? LastOperationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StackSetId.ValueEquals(other.StackSetId)
            && Region.ValueEquals(other.Region)
            && Account.ValueEquals(other.Account)
            && StackId.ValueEquals(other.StackId)
            && ParameterOverrides.ValueEquals(other.ParameterOverrides)
            && Status.ValueEquals(other.Status)
            && StackInstanceStatus.ValueEquals(other.StackInstanceStatus)
            && StatusReason.ValueEquals(other.StatusReason)
            && OrganizationalUnitId.ValueEquals(other.OrganizationalUnitId)
            && DriftStatus.ValueEquals(other.DriftStatus)
            && LastDriftCheckTimestamp.ValueEquals(other.LastDriftCheckTimestamp)
            && LastOperationId.ValueEquals(other.LastOperationId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StackSetId);
        hash.AddValue(Region);
        hash.AddValue(Account);
        hash.AddValue(StackId);
        hash.AddValue(ParameterOverrides);
        hash.AddValue(Status);
        hash.AddValue(StackInstanceStatus);
        hash.AddValue(StatusReason);
        hash.AddValue(OrganizationalUnitId);
        hash.AddValue(DriftStatus);
        hash.AddValue(LastDriftCheckTimestamp);
        hash.AddValue(LastOperationId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
