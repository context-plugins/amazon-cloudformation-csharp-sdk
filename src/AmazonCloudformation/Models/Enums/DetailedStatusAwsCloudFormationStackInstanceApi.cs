using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// CANCELLED: The operation in the specified account and Region has been canceled. This is either because a user has stopped the StackSet operation, or because the failure tolerance of the StackSet operation has been exceeded. FAILED: The operation in the specified account and Region failed. If the StackSet operation fails in enough accounts within a Region, the failure tolerance for the StackSet operation as a whole might be exceeded. FAILED_IMPORT: The import of the stack instance in the specified account and Region failed and left the stack in an unstable state. Once the issues causing the fai
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailedStatusAwsCloudFormationStackInstanceApi>))]
public sealed class DetailedStatusAwsCloudFormationStackInstanceApi : OpenStringEnum<DetailedStatusAwsCloudFormationStackInstanceApi>
{
    private DetailedStatusAwsCloudFormationStackInstanceApi(string value) : base(value)
    {
    }

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi Pending = new("PENDING");

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi Running = new("RUNNING");

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi Succeeded = new("SUCCEEDED");

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi Failed = new("FAILED");

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi Cancelled = new("CANCELLED");

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi Inoperable = new("INOPERABLE");

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi SkippedSuspendedAccount = new(
        "SKIPPED_SUSPENDED_ACCOUNT");

    public static readonly DetailedStatusAwsCloudFormationStackInstanceApi FailedImport = new("FAILED_IMPORT");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onInoperable,
        Func<TResult> onSkippedSuspendedAccount,
        Func<TResult> onFailedImport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Inoperable => onInoperable(),
            _ when this == SkippedSuspendedAccount => onSkippedSuspendedAccount(),
            _ when this == FailedImport => onFailedImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action onCancelled,
        Action onInoperable,
        Action onSkippedSuspendedAccount,
        Action onFailedImport,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == Inoperable) onInoperable();
        else if (this == SkippedSuspendedAccount) onSkippedSuspendedAccount();
        else if (this == FailedImport) onFailedImport();
        else otherwise(Value);
    }
}
