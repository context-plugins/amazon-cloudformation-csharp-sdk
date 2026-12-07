using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record GetHookResultOutput
{
    /// <summary>
    /// The unique identifier of the Hook result.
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
    /// The original public type name of the Hook when an alias is used. For example, if you activate AWS::Hooks::GuardHook with alias MyCompany::Custom::GuardHook, then TypeName will be MyCompany::Custom::GuardHook and OriginalTypeName will be AWS::Hooks::GuardHook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalTypeName")]
    public string? OriginalTypeName { get; init; }

    /// <summary>
    /// The version identifier of the Hook that was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeVersionId")]
    public string? TypeVersionId { get; init; }

    /// <summary>
    /// The version identifier of the Hook configuration data that was used during invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeConfigurationVersionId")]
    public string? TypeConfigurationVersionId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Hook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeArn")]
    public string? TypeArn { get; init; }

    /// <summary>
    /// The status of the Hook invocation. The following statuses are possible: HOOK_IN_PROGRESS: The Hook is currently running. HOOK_COMPLETE_SUCCEEDED: The Hook completed successfully. HOOK_COMPLETE_FAILED: The Hook completed but failed validation. HOOK_FAILED: The Hook encountered an error during execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusHookinprogress? Status { get; init; }

    /// <summary>
    /// A message that provides additional details about the Hook invocation status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookStatusReason")]
    public string? HookStatusReason { get; init; }

    /// <summary>
    /// The timestamp when the Hook was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvokedAt")]
    public DateTimeOffset? InvokedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Target")]
    public HookTarget? Target { get; init; }

    /// <summary>
    /// A list of objects with additional information and guidance that can help you resolve a failed Hook invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Annotations")]
    public IReadOnlyList<Annotation>? Annotations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetHookResultOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HookResultId.ValueEquals(other.HookResultId)
            && InvocationPoint.ValueEquals(other.InvocationPoint)
            && FailureMode.ValueEquals(other.FailureMode)
            && TypeName.ValueEquals(other.TypeName)
            && OriginalTypeName.ValueEquals(other.OriginalTypeName)
            && TypeVersionId.ValueEquals(other.TypeVersionId)
            && TypeConfigurationVersionId.ValueEquals(other.TypeConfigurationVersionId)
            && TypeArn.ValueEquals(other.TypeArn)
            && Status.ValueEquals(other.Status)
            && HookStatusReason.ValueEquals(other.HookStatusReason)
            && InvokedAt.ValueEquals(other.InvokedAt)
            && Target.ValueEquals(other.Target)
            && Annotations.ValueEquals(other.Annotations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HookResultId);
        hash.AddValue(InvocationPoint);
        hash.AddValue(FailureMode);
        hash.AddValue(TypeName);
        hash.AddValue(OriginalTypeName);
        hash.AddValue(TypeVersionId);
        hash.AddValue(TypeConfigurationVersionId);
        hash.AddValue(TypeArn);
        hash.AddValue(Status);
        hash.AddValue(HookStatusReason);
        hash.AddValue(InvokedAt);
        hash.AddValue(Target);
        hash.AddValue(Annotations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
