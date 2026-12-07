using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Determines what action will be taken if stack creation fails. This must be one of: DO_NOTHING, ROLLBACK, or DELETE. You can specify either OnFailure or DisableRollback, but not both. Although the default setting is ROLLBACK, there is one exception. This exception occurs when a StackSet attempts to deploy a stack instance and the stack instance fails to create successfully. In this case, the CreateStack call overrides the default setting and sets the value of OnFailure to DELETE. Default: ROLLBACK
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OnFailure>))]
public sealed class OnFailure : OpenStringEnum<OnFailure>
{
    private OnFailure(string value) : base(value)
    {
    }

    public static readonly OnFailure DoNothing = new("DO_NOTHING");

    public static readonly OnFailure Rollback = new("ROLLBACK");

    public static readonly OnFailure Delete = new("DELETE");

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
