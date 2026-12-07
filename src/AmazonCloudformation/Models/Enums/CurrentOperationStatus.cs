using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Reserved for use by the CloudFormation CLI.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentOperationStatus>))]
public sealed class CurrentOperationStatus : OpenStringEnum<CurrentOperationStatus>
{
    private CurrentOperationStatus(string value) : base(value)
    {
    }

    public static readonly CurrentOperationStatus Pending = new("PENDING");

    public static readonly CurrentOperationStatus InProgress = new("IN_PROGRESS");

    public static readonly CurrentOperationStatus Success = new("SUCCESS");

    public static readonly CurrentOperationStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onSuccess,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
