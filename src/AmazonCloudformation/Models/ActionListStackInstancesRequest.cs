using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ActionListStackInstancesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ListStackInstances";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or unique ID of the StackSet that you want to list stack instances for.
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
    /// The filter to apply to stack instances
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<StackInstanceFilter>? Filters { get; init; }

    /// <summary>
    /// The name of the Amazon Web Services account that you want to list stack instances for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackInstanceAccount")]
    public string? StackInstanceAccount { get; init; }

    /// <summary>
    /// The name of the Region where you want to list stack instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackInstanceRegion")]
    public string? StackInstanceRegion { get; init; }

    /// <summary>
    /// [Service-managed permissions] Specifies whether you are acting as an account administrator in the organization's management account or as a delegated administrator in a member account. By default, SELF is specified. Use SELF for StackSets with self-managed permissions. If you are signed in to the management account, specify SELF. If you are signed in to a delegated administrator account, specify DELEGATED_ADMIN. Your Amazon Web Services account must be registered as a delegated administrator in the management account. For more information, see Register a delegated administrator in the CloudFor
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CallAs")]
    public CallAsVariantLzhhnh? CallAs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionListStackInstancesRequest? other)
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
            && Filters.ValueEquals(other.Filters)
            && StackInstanceAccount.ValueEquals(other.StackInstanceAccount)
            && StackInstanceRegion.ValueEquals(other.StackInstanceRegion)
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
        hash.AddValue(Filters);
        hash.AddValue(StackInstanceAccount);
        hash.AddValue(StackInstanceRegion);
        hash.AddValue(CallAs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
