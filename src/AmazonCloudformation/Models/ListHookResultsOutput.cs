using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ListHookResultsOutput
{
    /// <summary>
    /// The target type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetType")]
    public TargetTypeListHookResultsOutput? TargetType { get; init; }

    /// <summary>
    /// The unique identifier of the Hook invocation target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetId")]
    public string? TargetId { get; init; }

    /// <summary>
    /// A list of HookResultSummary structures that provides the status and Hook status reason for each Hook invocation for the specified target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookResults")]
    public IReadOnlyList<HookResultSummary>? HookResults { get; init; }

    /// <summary>
    /// Pagination token, null or empty if no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListHookResultsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetType.ValueEquals(other.TargetType)
            && TargetId.ValueEquals(other.TargetId)
            && HookResults.ValueEquals(other.HookResults)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetType);
        hash.AddValue(TargetId);
        hash.AddValue(HookResults);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
