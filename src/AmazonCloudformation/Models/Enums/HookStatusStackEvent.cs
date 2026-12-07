using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Provides the status of the change set Hook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HookStatusStackEvent>))]
public sealed class HookStatusStackEvent : OpenStringEnum<HookStatusStackEvent>
{
    private HookStatusStackEvent(string value) : base(value)
    {
    }

    public static readonly HookStatusStackEvent HookInProgress = new("HOOK_IN_PROGRESS");

    public static readonly HookStatusStackEvent HookCompleteSucceeded = new("HOOK_COMPLETE_SUCCEEDED");

    public static readonly HookStatusStackEvent HookCompleteFailed = new("HOOK_COMPLETE_FAILED");

    public static readonly HookStatusStackEvent HookFailed = new("HOOK_FAILED");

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
