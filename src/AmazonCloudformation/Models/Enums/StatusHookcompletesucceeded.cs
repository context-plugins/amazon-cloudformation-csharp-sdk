using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Filters results by the status of Hook invocations. Can only be used in combination with TypeArn. Valid values are: HOOK_IN_PROGRESS: The Hook is currently running. HOOK_COMPLETE_SUCCEEDED: The Hook completed successfully. HOOK_COMPLETE_FAILED: The Hook completed but failed validation. HOOK_FAILED: The Hook encountered an error during execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusHookcompletesucceeded>))]
public sealed class StatusHookcompletesucceeded : OpenStringEnum<StatusHookcompletesucceeded>
{
    private StatusHookcompletesucceeded(string value) : base(value)
    {
    }

    public static readonly StatusHookcompletesucceeded HookInProgress = new("HOOK_IN_PROGRESS");

    public static readonly StatusHookcompletesucceeded HookCompleteSucceeded = new("HOOK_COMPLETE_SUCCEEDED");

    public static readonly StatusHookcompletesucceeded HookCompleteFailed = new("HOOK_COMPLETE_FAILED");

    public static readonly StatusHookcompletesucceeded HookFailed = new("HOOK_FAILED");

    public TResult Match<TResult>(Func<TResult> onHookInProgress,
        Func<TResult> onHookCompleteSucceeded,
        Func<TResult> onHookCompleteFailed,
        Func<TResult> onHookFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HookInProgress => onHookInProgress(),
            _ when this == HookCompleteSucceeded => onHookCompleteSucceeded(),
            _ when this == HookCompleteFailed => onHookCompleteFailed(),
            _ when this == HookFailed => onHookFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onHookInProgress,
        Action onHookCompleteSucceeded,
        Action onHookCompleteFailed,
        Action onHookFailed,
        Action<string> otherwise)
    {
        if (this == HookInProgress) onHookInProgress();
        else if (this == HookCompleteSucceeded) onHookCompleteSucceeded();
        else if (this == HookCompleteFailed) onHookCompleteFailed();
        else if (this == HookFailed) onHookFailed();
        else otherwise(Value);
    }
}
