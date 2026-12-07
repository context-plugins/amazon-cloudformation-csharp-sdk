using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the stack drift detection operation. DETECTION_COMPLETE: The stack drift detection operation has successfully completed for all resources in the stack that support drift detection. (Resources that don't currently support stack detection remain unchecked.) If you specified logical resource IDs for CloudFormation to use as a filter for the stack drift detection operation, only the resources with those logical IDs are checked for drift. DETECTION_FAILED: The stack drift detection operation has failed for at least one resource in the stack. Results will be available for resources on
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetectionStatus>))]
public sealed class DetectionStatus : OpenStringEnum<DetectionStatus>
{
    private DetectionStatus(string value) : base(value)
    {
    }

    public static readonly DetectionStatus DetectionInProgress = new("DETECTION_IN_PROGRESS");

    public static readonly DetectionStatus DetectionFailed = new("DETECTION_FAILED");

    public static readonly DetectionStatus DetectionComplete = new("DETECTION_COMPLETE");

    public TResult Match<TResult>(Func<TResult> onDetectionInProgress,
        Func<TResult> onDetectionFailed,
        Func<TResult> onDetectionComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DetectionInProgress => onDetectionInProgress(),
            _ when this == DetectionFailed => onDetectionFailed(),
            _ when this == DetectionComplete => onDetectionComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onDetectionInProgress,
        Action onDetectionFailed,
        Action onDetectionComplete,
        Action<string> otherwise)
    {
        if (this == DetectionInProgress) onDetectionInProgress();
        else if (this == DetectionFailed) onDetectionFailed();
        else if (this == DetectionComplete) onDetectionComplete();
        else otherwise(Value);
    }
}
