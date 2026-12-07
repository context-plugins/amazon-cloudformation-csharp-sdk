using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StackResourceDriftStatusFilter>))]
public sealed class StackResourceDriftStatusFilter : OpenStringEnum<StackResourceDriftStatusFilter>
{
    private StackResourceDriftStatusFilter(string value) : base(value)
    {
    }

    public static readonly StackResourceDriftStatusFilter InSync = new("IN_SYNC");

    public static readonly StackResourceDriftStatusFilter Modified = new("MODIFIED");

    public static readonly StackResourceDriftStatusFilter Deleted = new("DELETED");

    public static readonly StackResourceDriftStatusFilter NotChecked = new("NOT_CHECKED");

    public static readonly StackResourceDriftStatusFilter Unknown = new("UNKNOWN");

    public static readonly StackResourceDriftStatusFilter Unsupported = new("UNSUPPORTED");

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
