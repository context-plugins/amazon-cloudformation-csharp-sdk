using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationType>))]
public sealed class OperationType : OpenStringEnum<OperationType>
{
    private OperationType(string value) : base(value)
    {
    }

    public static readonly OperationType CreateStack = new("CREATE_STACK");

    public static readonly OperationType UpdateStack = new("UPDATE_STACK");

    public static readonly OperationType DeleteStack = new("DELETE_STACK");

    public static readonly OperationType ContinueRollback = new("CONTINUE_ROLLBACK");

    public static readonly OperationType Rollback = new("ROLLBACK");

    public static readonly OperationType CreateChangeset = new("CREATE_CHANGESET");

    public TResult Match<TResult>(Func<TResult> onCreateStack,
        Func<TResult> onUpdateStack,
        Func<TResult> onDeleteStack,
        Func<TResult> onContinueRollback,
        Func<TResult> onRollback,
        Func<TResult> onCreateChangeset,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateStack => onCreateStack(),
            _ when this == UpdateStack => onUpdateStack(),
            _ when this == DeleteStack => onDeleteStack(),
            _ when this == ContinueRollback => onContinueRollback(),
            _ when this == Rollback => onRollback(),
            _ when this == CreateChangeset => onCreateChangeset(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateStack,
        Action onUpdateStack,
        Action onDeleteStack,
        Action onContinueRollback,
        Action onRollback,
        Action onCreateChangeset,
        Action<string> otherwise)
    {
        if (this == CreateStack) onCreateStack();
        else if (this == UpdateStack) onUpdateStack();
        else if (this == DeleteStack) onDeleteStack();
        else if (this == ContinueRollback) onContinueRollback();
        else if (this == Rollback) onRollback();
        else if (this == CreateChangeset) onCreateChangeset();
        else otherwise(Value);
    }
}
