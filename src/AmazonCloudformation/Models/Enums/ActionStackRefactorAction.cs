using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The action that CloudFormation takes on the stack.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionStackRefactorAction>))]
public sealed class ActionStackRefactorAction : OpenStringEnum<ActionStackRefactorAction>
{
    private ActionStackRefactorAction(string value) : base(value)
    {
    }

    public static readonly ActionStackRefactorAction Move = new("MOVE");

    public static readonly ActionStackRefactorAction Create = new("CREATE");

    public TResult Match<TResult>(Func<TResult> onMove, Func<TResult> onCreate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Move => onMove(),
            _ when this == Create => onCreate(),
            _ => otherwise(Value)
        };

    public void Match(Action onMove, Action onCreate, Action<string> otherwise)
    {
        if (this == Move) onMove();
        else if (this == Create) onCreate();
        else otherwise(Value);
    }
}
