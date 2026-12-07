using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The current status of the operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationStatus>))]
public sealed class OperationStatus : OpenStringEnum<OperationStatus>
{
    private OperationStatus(string value) : base(value)
    {
    }

    public static readonly OperationStatus InProgress = new("IN_PROGRESS");

    public static readonly OperationStatus Succeeded = new("SUCCEEDED");

    public static readonly OperationStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
