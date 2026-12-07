using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the validation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValidationStatus>))]
public sealed class ValidationStatus : OpenStringEnum<ValidationStatus>
{
    private ValidationStatus(string value) : base(value)
    {
    }

    public static readonly ValidationStatus Failed = new("FAILED");

    public static readonly ValidationStatus Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onFailed, Func<TResult> onSkipped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onSkipped, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
