using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DescribeStackRefactorOutput
{
    /// <summary>
    /// A description to help you identify the refactor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID associated with the stack refactor created from the CreateStackRefactor action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackRefactorId")]
    public string? StackRefactorId { get; init; }

    /// <summary>
    /// The unique ID for each stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackIds")]
    public IReadOnlyList<string>? StackIds { get; init; }

    /// <summary>
    /// The stack refactor execution operation status that's provided after calling the ExecuteStackRefactor action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionStatus")]
    public ExecutionStatusAwsCloudFormationStackRefactorApi? ExecutionStatus { get; init; }

    /// <summary>
    /// A detailed explanation for the stack refactor ExecutionStatus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionStatusReason")]
    public string? ExecutionStatusReason { get; init; }

    /// <summary>
    /// The stack refactor operation status that's provided after calling the CreateStackRefactor action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsCloudFormationStackRefactorApi? Status { get; init; }

    /// <summary>
    /// A detailed explanation for the stack refactor operation Status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeStackRefactorOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && StackRefactorId.ValueEquals(other.StackRefactorId)
            && StackIds.ValueEquals(other.StackIds)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && ExecutionStatusReason.ValueEquals(other.ExecutionStatusReason)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(StackRefactorId);
        hash.AddValue(StackIds);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(ExecutionStatusReason);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
