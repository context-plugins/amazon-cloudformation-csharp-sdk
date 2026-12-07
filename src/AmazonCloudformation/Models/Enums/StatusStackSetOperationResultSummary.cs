using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The result status of the StackSet operation for the given account in the given Region. CANCELLED: The operation in the specified account and Region has been canceled. This is either because a user has stopped the StackSet operation, or because the failure tolerance of the StackSet operation has been exceeded. FAILED: The operation in the specified account and Region failed. If the StackSet operation fails in enough accounts within a Region, the failure tolerance for the StackSet operation as a whole might be exceeded. RUNNING: The operation in the specified account and Region is currently in p
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStackSetOperationResultSummary>))]
public sealed class StatusStackSetOperationResultSummary : OpenStringEnum<StatusStackSetOperationResultSummary>
{
    private StatusStackSetOperationResultSummary(string value) : base(value)
    {
    }

    public static readonly StatusStackSetOperationResultSummary Pending = new("PENDING");

    public static readonly StatusStackSetOperationResultSummary Running = new("RUNNING");

    public static readonly StatusStackSetOperationResultSummary Succeeded = new("SUCCEEDED");

    public static readonly StatusStackSetOperationResultSummary Failed = new("FAILED");

    public static readonly StatusStackSetOperationResultSummary Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
