using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Determines what action will be taken if stack creation fails. When this parameter is specified, the DisableRollback parameter to the ExecuteChangeSet API operation must not be specified. This must be one of these values: DELETE - Deletes the change set if the stack creation fails. This is only valid when the ChangeSetType parameter is set to CREATE. If the deletion of the stack fails, the status of the stack is DELETE_FAILED. DO_NOTHING - if the stack creation fails, do nothing. This is equivalent to specifying true for the DisableRollback parameter to the ExecuteChangeSet API operation. ROLLB
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OnStackFailureDescribeChangeSetOutput>))]
public sealed class OnStackFailureDescribeChangeSetOutput : OpenStringEnum<OnStackFailureDescribeChangeSetOutput>
{
    private OnStackFailureDescribeChangeSetOutput(string value) : base(value)
    {
    }

    public static readonly OnStackFailureDescribeChangeSetOutput DoNothing = new("DO_NOTHING");

    public static readonly OnStackFailureDescribeChangeSetOutput Rollback = new("ROLLBACK");

    public static readonly OnStackFailureDescribeChangeSetOutput Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onDoNothing,
        Func<TResult> onRollback,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DoNothing => onDoNothing(),
            _ when this == Rollback => onRollback(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onDoNothing, Action onRollback, Action onDelete, Action<string> otherwise)
    {
        if (this == DoNothing) onDoNothing();
        else if (this == Rollback) onRollback();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
