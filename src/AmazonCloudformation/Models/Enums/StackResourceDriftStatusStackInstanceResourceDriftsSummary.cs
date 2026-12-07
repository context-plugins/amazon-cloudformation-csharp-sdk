using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The drift status of the resource in a stack instance. DELETED: The resource differs from its expected template configuration in that the resource has been deleted. MODIFIED: One or more resource properties differ from their expected template values. IN_SYNC: The resource's actual configuration matches its expected template configuration. NOT_CHECKED: CloudFormation doesn't currently return this value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StackResourceDriftStatusStackInstanceResourceDriftsSummary>))]
public sealed class StackResourceDriftStatusStackInstanceResourceDriftsSummary : OpenStringEnum<StackResourceDriftStatusStackInstanceResourceDriftsSummary>
{
    private StackResourceDriftStatusStackInstanceResourceDriftsSummary(string value) : base(value)
    {
    }

    public static readonly StackResourceDriftStatusStackInstanceResourceDriftsSummary InSync = new("IN_SYNC");

    public static readonly StackResourceDriftStatusStackInstanceResourceDriftsSummary Modified = new("MODIFIED");

    public static readonly StackResourceDriftStatusStackInstanceResourceDriftsSummary Deleted = new("DELETED");

    public static readonly StackResourceDriftStatusStackInstanceResourceDriftsSummary NotChecked = new("NOT_CHECKED");

    public static readonly StackResourceDriftStatusStackInstanceResourceDriftsSummary Unknown = new("UNKNOWN");

    public static readonly StackResourceDriftStatusStackInstanceResourceDriftsSummary Unsupported = new("UNSUPPORTED");

    public TResult Match<TResult>(Func<TResult> onInSync,
        Func<TResult> onModified,
        Func<TResult> onDeleted,
        Func<TResult> onNotChecked,
        Func<TResult> onUnknown,
        Func<TResult> onUnsupported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InSync => onInSync(),
            _ when this == Modified => onModified(),
            _ when this == Deleted => onDeleted(),
            _ when this == NotChecked => onNotChecked(),
            _ when this == Unknown => onUnknown(),
            _ when this == Unsupported => onUnsupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onInSync,
        Action onModified,
        Action onDeleted,
        Action onNotChecked,
        Action onUnknown,
        Action onUnsupported,
        Action<string> otherwise)
    {
        if (this == InSync) onInSync();
        else if (this == Modified) onModified();
        else if (this == Deleted) onDeleted();
        else if (this == NotChecked) onNotChecked();
        else if (this == Unknown) onUnknown();
        else if (this == Unsupported) onUnsupported();
        else otherwise(Value);
    }
}
