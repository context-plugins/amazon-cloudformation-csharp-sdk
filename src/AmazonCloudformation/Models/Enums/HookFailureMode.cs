using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Specifies how Hook failures are handled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HookFailureMode>))]
public sealed class HookFailureMode : OpenStringEnum<HookFailureMode>
{
    private HookFailureMode(string value) : base(value)
    {
    }

    public static readonly HookFailureMode Fail = new("FAIL");

    public static readonly HookFailureMode Warn = new("WARN");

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
