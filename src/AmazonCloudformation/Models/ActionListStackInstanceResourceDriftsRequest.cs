using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ActionListStackInstanceResourceDriftsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ListStackInstanceResourceDrifts";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or unique ID of the StackSet that you want to list drifted resources for.
    /// </summary>
    [JsonPropertyName("StackSetName")]
    public required string StackSetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token for the next set of items to return. (You received this token from a previous call.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to be returned with a single call. If the number of available results exceeds this maximum, the response includes a NextToken value that you can assign to the NextToken request parameter to get the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The resource drift status of the stack instance. DELETED: The resource differs from its expected template configuration in that the resource has been deleted. MODIFIED: One or more resource properties differ from their expected template values. IN_SYNC: The resource's actual configuration matches its expected template configuration. NOT_CHECKED: CloudFormation doesn't currently return this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackInstanceResourceDriftStatuses")]
    public IReadOnlyList<StackInstanceResourceDriftStatus>? StackInstanceResourceDriftStatuses { get; init; }

    /// <summary>
    /// The name of the Amazon Web Services account that you want to list resource drifts for.
    /// </summary>
    [JsonPropertyName("StackInstanceAccount")]
    public required string StackInstanceAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Region where you want to list resource drifts.
    /// </summary>
    [JsonPropertyName("StackInstanceRegion")]
    public required string StackInstanceRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of the drift operation.
    /// </summary>
    [JsonPropertyName("OperationId")]
    public required string OperationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// [Service-managed permissions] Specifies whether you are acting as an account administrator in the organization's management account or as a delegated administrator in a member account. By default, SELF is specified. Use SELF for StackSets with self-managed permissions. If you are signed in to the management account, specify SELF. If you are signed in to a delegated administrator account, specify DELEGATED_ADMIN. Your Amazon Web Services account must be registered as a delegated administrator in the management account. For more information, see Register a delegated administrator in the CloudFor
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CallAs")]
    public CallAsVariantLzhhnh? CallAs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionListStackInstanceResourceDriftsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && StackSetName.ValueEquals(other.StackSetName)
            && NextToken.ValueEquals(other.NextToken)
            && MaxResults.ValueEquals(other.MaxResults)
            && StackInstanceResourceDriftStatuses.ValueEquals(other.StackInstanceResourceDriftStatuses)
            && StackInstanceAccount.ValueEquals(other.StackInstanceAccount)
            && StackInstanceRegion.ValueEquals(other.StackInstanceRegion)
            && OperationId.ValueEquals(other.OperationId)
            && CallAs.ValueEquals(other.CallAs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(StackSetName);
        hash.AddValue(NextToken);
        hash.AddValue(MaxResults);
        hash.AddValue(StackInstanceResourceDriftStatuses);
        hash.AddValue(StackInstanceAccount);
        hash.AddValue(StackInstanceRegion);
        hash.AddValue(OperationId);
        hash.AddValue(CallAs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
