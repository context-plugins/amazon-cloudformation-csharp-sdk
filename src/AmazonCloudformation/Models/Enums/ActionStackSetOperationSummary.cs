using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of operation: CREATE, UPDATE, or DELETE. Create and delete operations affect only the specified stack instances that are associated with the specified StackSet. Update operations affect both the StackSet itself and all associated StackSet instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionStackSetOperationSummary>))]
public sealed class ActionStackSetOperationSummary : OpenStringEnum<ActionStackSetOperationSummary>
{
    private ActionStackSetOperationSummary(string value) : base(value)
    {
    }

    public static readonly ActionStackSetOperationSummary Create = new("CREATE");

    public static readonly ActionStackSetOperationSummary Update = new("UPDATE");

    public static readonly ActionStackSetOperationSummary Delete = new("DELETE");

    public static readonly ActionStackSetOperationSummary DetectDrift = new("DETECT_DRIFT");

    public TResult Match<TResult>(Func<TResult> onCreate,
        Func<TResult> onUpdate,
        Func<TResult> onDelete,
        Func<TResult> onDetectDrift,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Create => onCreate(),
            _ when this == Update => onUpdate(),
            _ when this == Delete => onDelete(),
            _ when this == DetectDrift => onDetectDrift(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreate, Action onUpdate, Action onDelete, Action onDetectDrift, Action<string> otherwise)
    {
        if (this == Create) onCreate();
        else if (this == Update) onUpdate();
        else if (this == Delete) onDelete();
        else if (this == DetectDrift) onDetectDrift();
        else otherwise(Value);
    }
}
