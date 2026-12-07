using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// If the change set execution status is AVAILABLE, you can execute the change set. If you can't execute the change set, the status indicates why. For example, a change set might be in an UNAVAILABLE state because CloudFormation is still creating it or in an OBSOLETE state because the stack was already updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionStatus>))]
public sealed class ExecutionStatus : OpenStringEnum<ExecutionStatus>
{
    private ExecutionStatus(string value) : base(value)
    {
    }

    public static readonly ExecutionStatus Unavailable = new("UNAVAILABLE");

    public static readonly ExecutionStatus Available = new("AVAILABLE");

    public static readonly ExecutionStatus ExecuteInProgress = new("EXECUTE_IN_PROGRESS");

    public static readonly ExecutionStatus ExecuteComplete = new("EXECUTE_COMPLETE");

    public static readonly ExecutionStatus ExecuteFailed = new("EXECUTE_FAILED");

    public static readonly ExecutionStatus Obsolete = new("OBSOLETE");

    public TResult Match<TResult>(Func<TResult> onUnavailable,
        Func<TResult> onAvailable,
        Func<TResult> onExecuteInProgress,
        Func<TResult> onExecuteComplete,
        Func<TResult> onExecuteFailed,
        Func<TResult> onObsolete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unavailable => onUnavailable(),
            _ when this == Available => onAvailable(),
            _ when this == ExecuteInProgress => onExecuteInProgress(),
            _ when this == ExecuteComplete => onExecuteComplete(),
            _ when this == ExecuteFailed => onExecuteFailed(),
            _ when this == Obsolete => onObsolete(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnavailable,
        Action onAvailable,
        Action onExecuteInProgress,
        Action onExecuteComplete,
        Action onExecuteFailed,
        Action onObsolete,
        Action<string> otherwise)
    {
        if (this == Unavailable) onUnavailable();
        else if (this == Available) onAvailable();
        else if (this == ExecuteInProgress) onExecuteInProgress();
        else if (this == ExecuteComplete) onExecuteComplete();
        else if (this == ExecuteFailed) onExecuteFailed();
        else if (this == Obsolete) onObsolete();
        else otherwise(Value);
    }
}
