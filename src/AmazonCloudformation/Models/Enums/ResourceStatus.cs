using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the processing of a resource in a generated template. InProgress The resource processing is still in progress. Complete The resource processing is complete. Pending The resource processing is pending. Failed The resource processing has failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceStatus>))]
public sealed class ResourceStatus : OpenStringEnum<ResourceStatus>
{
    private ResourceStatus(string value) : base(value)
    {
    }

    public static readonly ResourceStatus Pending = new("PENDING");

    public static readonly ResourceStatus InProgress = new("IN_PROGRESS");

    public static readonly ResourceStatus Failed = new("FAILED");

    public static readonly ResourceStatus Complete = new("COMPLETE");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onFailed,
        Action onComplete,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
