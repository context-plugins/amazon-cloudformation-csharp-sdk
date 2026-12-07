using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The failure mode of the invocation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureModeVariantWqtarb>))]
public sealed class FailureModeVariantWqtarb : OpenStringEnum<FailureModeVariantWqtarb>
{
    private FailureModeVariantWqtarb(string value) : base(value)
    {
    }

    public static readonly FailureModeVariantWqtarb Fail = new("FAIL");

    public static readonly FailureModeVariantWqtarb Warn = new("WARN");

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
