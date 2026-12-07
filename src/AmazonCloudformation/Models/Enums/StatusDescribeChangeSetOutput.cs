using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The current status of the change set, such as CREATE_PENDING, CREATE_COMPLETE, or FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeChangeSetOutput>))]
public sealed class StatusDescribeChangeSetOutput : OpenStringEnum<StatusDescribeChangeSetOutput>
{
    private StatusDescribeChangeSetOutput(string value) : base(value)
    {
    }

    public static readonly StatusDescribeChangeSetOutput CreatePending = new("CREATE_PENDING");

    public static readonly StatusDescribeChangeSetOutput CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusDescribeChangeSetOutput CreateComplete = new("CREATE_COMPLETE");

    public static readonly StatusDescribeChangeSetOutput DeletePending = new("DELETE_PENDING");

    public static readonly StatusDescribeChangeSetOutput DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusDescribeChangeSetOutput DeleteComplete = new("DELETE_COMPLETE");

    public static readonly StatusDescribeChangeSetOutput DeleteFailed = new("DELETE_FAILED");

    public static readonly StatusDescribeChangeSetOutput Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreatePending,
        Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onDeletePending,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatePending => onCreatePending(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == DeletePending => onDeletePending(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatePending,
        Action onCreateInProgress,
        Action onCreateComplete,
        Action onDeletePending,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == CreatePending) onCreatePending();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == DeletePending) onDeletePending();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
