using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the StackSet drift detection operation. COMPLETED: The drift detection operation completed without failing on any stack instances. FAILED: The drift detection operation exceeded the specified failure tolerance. PARTIAL_SUCCESS: The drift detection operation completed without exceeding the failure tolerance for the operation. IN_PROGRESS: The drift detection operation is currently being performed. STOPPED: The user has canceled the drift detection operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DriftDetectionStatus>))]
public sealed class DriftDetectionStatus : OpenStringEnum<DriftDetectionStatus>
{
    private DriftDetectionStatus(string value) : base(value)
    {
    }

    public static readonly DriftDetectionStatus Completed = new("COMPLETED");

    public static readonly DriftDetectionStatus Failed = new("FAILED");

    public static readonly DriftDetectionStatus PartialSuccess = new("PARTIAL_SUCCESS");

    public static readonly DriftDetectionStatus InProgress = new("IN_PROGRESS");

    public static readonly DriftDetectionStatus Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onPartialSuccess,
        Func<TResult> onInProgress,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == PartialSuccess => onPartialSuccess(),
            _ when this == InProgress => onInProgress(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted,
        Action onFailed,
        Action onPartialSuccess,
        Action onInProgress,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == PartialSuccess) onPartialSuccess();
        else if (this == InProgress) onInProgress();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
