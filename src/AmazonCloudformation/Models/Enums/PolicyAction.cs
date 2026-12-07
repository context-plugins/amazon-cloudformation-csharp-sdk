using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The action that will be taken on the physical resource when the change set is executed. Delete The resource will be deleted. Retain The resource will be retained. Snapshot The resource will have a snapshot taken. ReplaceAndDelete The resource will be replaced and then deleted. ReplaceAndRetain The resource will be replaced and then retained. ReplaceAndSnapshot The resource will be replaced and then have a snapshot taken.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyAction>))]
public sealed class PolicyAction : OpenStringEnum<PolicyAction>
{
    private PolicyAction(string value) : base(value)
    {
    }

    public static readonly PolicyAction Delete = new("Delete");

    public static readonly PolicyAction Retain = new("Retain");

    public static readonly PolicyAction Snapshot = new("Snapshot");

    public static readonly PolicyAction ReplaceAndDelete = new("ReplaceAndDelete");

    public static readonly PolicyAction ReplaceAndRetain = new("ReplaceAndRetain");

    public static readonly PolicyAction ReplaceAndSnapshot = new("ReplaceAndSnapshot");

    public TResult Match<TResult>(Func<TResult> onDelete,
        Func<TResult> onRetain,
        Func<TResult> onSnapshot,
        Func<TResult> onReplaceAndDelete,
        Func<TResult> onReplaceAndRetain,
        Func<TResult> onReplaceAndSnapshot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Delete => onDelete(),
            _ when this == Retain => onRetain(),
            _ when this == Snapshot => onSnapshot(),
            _ when this == ReplaceAndDelete => onReplaceAndDelete(),
            _ when this == ReplaceAndRetain => onReplaceAndRetain(),
            _ when this == ReplaceAndSnapshot => onReplaceAndSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onDelete,
        Action onRetain,
        Action onSnapshot,
        Action onReplaceAndDelete,
        Action onReplaceAndRetain,
        Action onReplaceAndSnapshot,
        Action<string> otherwise)
    {
        if (this == Delete) onDelete();
        else if (this == Retain) onRetain();
        else if (this == Snapshot) onSnapshot();
        else if (this == ReplaceAndDelete) onReplaceAndDelete();
        else if (this == ReplaceAndRetain) onReplaceAndRetain();
        else if (this == ReplaceAndSnapshot) onReplaceAndSnapshot();
        else otherwise(Value);
    }
}
