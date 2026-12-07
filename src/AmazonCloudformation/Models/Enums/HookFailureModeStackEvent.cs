using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Specify the Hook failure mode for non-compliant resources in the followings ways. FAIL Stops provisioning resources. WARN Allows provisioning to continue with a warning message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HookFailureModeStackEvent>))]
public sealed class HookFailureModeStackEvent : OpenStringEnum<HookFailureModeStackEvent>
{
    private HookFailureModeStackEvent(string value) : base(value)
    {
    }

    public static readonly HookFailureModeStackEvent Fail = new("FAIL");

    public static readonly HookFailureModeStackEvent Warn = new("WARN");

    public TResult Match<TResult>(Func<TResult> onFail, Func<TResult> onWarn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fail => onFail(),
            _ when this == Warn => onWarn(),
            _ => otherwise(Value)
        };

    public void Match(Action onFail, Action onWarn, Action<string> otherwise)
    {
        if (this == Fail) onFail();
        else if (this == Warn) onWarn();
        else otherwise(Value);
    }
}
