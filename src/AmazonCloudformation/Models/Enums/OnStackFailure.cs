using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Determines what action will be taken if stack creation fails. If this parameter is specified, the DisableRollback parameter to the ExecuteChangeSet API operation must not be specified. This must be one of these values: DELETE - Deletes the change set if the stack creation fails. This is only valid when the ChangeSetType parameter is set to CREATE. If the deletion of the stack fails, the status of the stack is DELETE_FAILED. DO_NOTHING - if the stack creation fails, do nothing. This is equivalent to specifying true for the DisableRollback parameter to the ExecuteChangeSet API operation. ROLLBAC
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OnStackFailure>))]
public sealed class OnStackFailure : OpenStringEnum<OnStackFailure>
{
    private OnStackFailure(string value) : base(value)
    {
    }

    public static readonly OnStackFailure DoNothing = new("DO_NOTHING");

    public static readonly OnStackFailure Rollback = new("ROLLBACK");

    public static readonly OnStackFailure Delete = new("DELETE");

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
