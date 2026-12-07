using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The operation status that's provided after calling the ExecuteStackRefactor action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionStatusStackRefactorSummary>))]
public sealed class ExecutionStatusStackRefactorSummary : OpenStringEnum<ExecutionStatusStackRefactorSummary>
{
    private ExecutionStatusStackRefactorSummary(string value) : base(value)
    {
    }

    public static readonly ExecutionStatusStackRefactorSummary Unavailable = new("UNAVAILABLE");

    public static readonly ExecutionStatusStackRefactorSummary Available = new("AVAILABLE");

    public static readonly ExecutionStatusStackRefactorSummary Obsolete = new("OBSOLETE");

    public static readonly ExecutionStatusStackRefactorSummary ExecuteInProgress = new("EXECUTE_IN_PROGRESS");

    public static readonly ExecutionStatusStackRefactorSummary ExecuteComplete = new("EXECUTE_COMPLETE");

    public static readonly ExecutionStatusStackRefactorSummary ExecuteFailed = new("EXECUTE_FAILED");

    public static readonly ExecutionStatusStackRefactorSummary RollbackInProgress = new("ROLLBACK_IN_PROGRESS");

    public static readonly ExecutionStatusStackRefactorSummary RollbackComplete = new("ROLLBACK_COMPLETE");

    public static readonly ExecutionStatusStackRefactorSummary RollbackFailed = new("ROLLBACK_FAILED");

    public TResult Match<TResult>(Func<TResult> onUnavailable,
        Func<TResult> onAvailable,
        Func<TResult> onObsolete,
        Func<TResult> onExecuteInProgress,
        Func<TResult> onExecuteComplete,
        Func<TResult> onExecuteFailed,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onRollbackComplete,
        Func<TResult> onRollbackFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unavailable => onUnavailable(),
            _ when this == Available => onAvailable(),
            _ when this == Obsolete => onObsolete(),
            _ when this == ExecuteInProgress => onExecuteInProgress(),
            _ when this == ExecuteComplete => onExecuteComplete(),
            _ when this == ExecuteFailed => onExecuteFailed(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == RollbackComplete => onRollbackComplete(),
            _ when this == RollbackFailed => onRollbackFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnavailable,
        Action onAvailable,
        Action onObsolete,
        Action onExecuteInProgress,
        Action onExecuteComplete,
        Action onExecuteFailed,
        Action onRollbackInProgress,
        Action onRollbackComplete,
        Action onRollbackFailed,
        Action<string> otherwise)
    {
        if (this == Unavailable) onUnavailable();
        else if (this == Available) onAvailable();
        else if (this == Obsolete) onObsolete();
        else if (this == ExecuteInProgress) onExecuteInProgress();
        else if (this == ExecuteComplete) onExecuteComplete();
        else if (this == ExecuteFailed) onExecuteFailed();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackComplete) onRollbackComplete();
        else if (this == RollbackFailed) onRollbackFailed();
        else otherwise(Value);
    }
}
