using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackRefactorSummary
{
    /// <summary>
    /// The ID associated with the stack refactor created from the CreateStackRefactor action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackRefactorId")]
    public string? StackRefactorId { get; init; }

    /// <summary>
    /// A description to help you identify the refactor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The operation status that's provided after calling the ExecuteStackRefactor action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionStatus")]
    public ExecutionStatusStackRefactorSummary? ExecutionStatus { get; init; }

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
    /// A detailed explanation for the stack refactor Status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
