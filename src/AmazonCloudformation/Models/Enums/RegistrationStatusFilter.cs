using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The current status of the extension registration request. The default is IN_PROGRESS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegistrationStatusFilter>))]
public sealed class RegistrationStatusFilter : OpenStringEnum<RegistrationStatusFilter>
{
    private RegistrationStatusFilter(string value) : base(value)
    {
    }

    public static readonly RegistrationStatusFilter Complete = new("COMPLETE");

    public static readonly RegistrationStatusFilter InProgress = new("IN_PROGRESS");

    public static readonly RegistrationStatusFilter Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onComplete,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Complete => onComplete(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onComplete, Action onInProgress, Action onFailed, Action<string> otherwise)
    {
        if (this == Complete) onComplete();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
