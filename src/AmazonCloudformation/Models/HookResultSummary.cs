using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record HookResultSummary
{
    /// <summary>
    /// The unique identifier for this Hook invocation result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookResultId")]
    public string? HookResultId { get; init; }

    /// <summary>
    /// The specific point in the provisioning process where the Hook is invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvocationPoint")]
    public InvocationPoint? InvocationPoint { get; init; }

    /// <summary>
    /// The failure mode of the invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureMode")]
    public FailureModeVariantWqtarb? FailureMode { get; init; }

    /// <summary>
    /// The name of the Hook that was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeName")]
    public string? TypeName { get; init; }

    /// <summary>
    /// The version of the Hook that was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeVersionId")]
    public string? TypeVersionId { get; init; }

    /// <summary>
    /// The version of the Hook configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeConfigurationVersionId")]
    public string? TypeConfigurationVersionId { get; init; }

    /// <summary>
    /// The status of the Hook invocation. The following statuses are possible: HOOK_IN_PROGRESS: The Hook is currently running. HOOK_COMPLETE_SUCCEEDED: The Hook completed successfully. HOOK_COMPLETE_FAILED: The Hook completed but failed validation. HOOK_FAILED: The Hook encountered an error during execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusHookinprogress? Status { get; init; }

    /// <summary>
    /// A description of the Hook results status. For example, if the Hook result is in a failed state, this may contain additional information for the failed state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookStatusReason")]
    public string? HookStatusReason { get; init; }

    /// <summary>
    /// The timestamp when the Hook was invoked. Only shown in responses when the request does not specify TargetType and TargetId filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvokedAt")]
    public DateTimeOffset? InvokedAt { get; init; }

    /// <summary>
    /// The target type that the Hook was invoked against.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetType")]
    public TargetTypeHookResultSummary? TargetType { get; init; }

    /// <summary>
    /// The unique identifier of the Hook invocation target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetId")]
    public string? TargetId { get; init; }

    /// <summary>
    /// The ARN of the Hook that was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeArn")]
    public string? TypeArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the target stack or request token of the Cloud Control API operation. Only shown in responses when the request does not specify TargetType and TargetId filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookExecutionTarget")]
    public string? HookExecutionTarget { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
