using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the Hook invocation from the downstream service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAnnotation>))]
public sealed class StatusAnnotation : OpenStringEnum<StatusAnnotation>
{
    private StatusAnnotation(string value) : base(value)
    {
    }

    public static readonly StatusAnnotation Passed = new("PASSED");

    public static readonly StatusAnnotation Failed = new("FAILED");

    public static readonly StatusAnnotation Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed, Action onFailed, Action onSkipped, Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
