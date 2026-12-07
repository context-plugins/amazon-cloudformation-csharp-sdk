using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the resource scan. IN_PROGRESS The resource scan is still in progress. COMPLETE The resource scan is complete. EXPIRED The resource scan has expired. FAILED The resource scan has failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudFormationResourceScanApi>))]
public sealed class StatusAwsCloudFormationResourceScanApi : OpenStringEnum<StatusAwsCloudFormationResourceScanApi>
{
    private StatusAwsCloudFormationResourceScanApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudFormationResourceScanApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsCloudFormationResourceScanApi Failed = new("FAILED");

    public static readonly StatusAwsCloudFormationResourceScanApi Complete = new("COMPLETE");

    public static readonly StatusAwsCloudFormationResourceScanApi Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onComplete,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Complete => onComplete(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onFailed,
        Action onComplete,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Complete) onComplete();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
