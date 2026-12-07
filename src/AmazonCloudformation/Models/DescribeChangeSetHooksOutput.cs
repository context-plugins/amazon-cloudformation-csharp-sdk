using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DescribeChangeSetHooksOutput
{
    /// <summary>
    /// The change set identifier (stack ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeSetId")]
    public string? ChangeSetId { get; init; }

    /// <summary>
    /// The change set name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeSetName")]
    public string? ChangeSetName { get; init; }

    /// <summary>
    /// List of Hook objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hooks")]
    public IReadOnlyList<ChangeSetHook>? Hooks { get; init; }

    /// <summary>
    /// Provides the status of the change set Hook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusDescribeChangeSetHooksOutput? Status { get; init; }

    /// <summary>
    /// Pagination token, null or empty if no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The stack identifier (stack ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackId")]
    public string? StackId { get; init; }

    /// <summary>
    /// The stack name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackName")]
    public string? StackName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeChangeSetHooksOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ChangeSetId.ValueEquals(other.ChangeSetId)
            && ChangeSetName.ValueEquals(other.ChangeSetName)
            && Hooks.ValueEquals(other.Hooks)
            && Status.ValueEquals(other.Status)
            && NextToken.ValueEquals(other.NextToken)
            && StackId.ValueEquals(other.StackId)
            && StackName.ValueEquals(other.StackName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ChangeSetId);
        hash.AddValue(ChangeSetName);
        hash.AddValue(Hooks);
        hash.AddValue(Status);
        hash.AddValue(NextToken);
        hash.AddValue(StackId);
        hash.AddValue(StackName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
