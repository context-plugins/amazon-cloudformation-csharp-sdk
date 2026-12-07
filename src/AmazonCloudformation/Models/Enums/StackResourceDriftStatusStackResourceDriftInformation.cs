using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the resource's actual configuration compared to its expected configuration DELETED: The resource differs from its expected configuration in that it has been deleted. MODIFIED: The resource differs from its expected configuration. NOT_CHECKED: CloudFormation has not checked if the resource differs from its expected configuration. Any resources that do not currently support drift detection have a status of NOT_CHECKED. For more information, see Resource type support for imports and drift detection. IN_SYNC: The resource's actual configuration matches its expected configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StackResourceDriftStatusStackResourceDriftInformation>))]
public sealed class StackResourceDriftStatusStackResourceDriftInformation : OpenStringEnum<StackResourceDriftStatusStackResourceDriftInformation>
{
    private StackResourceDriftStatusStackResourceDriftInformation(string value) : base(value)
    {
    }

    public static readonly StackResourceDriftStatusStackResourceDriftInformation InSync = new("IN_SYNC");

    public static readonly StackResourceDriftStatusStackResourceDriftInformation Modified = new("MODIFIED");

    public static readonly StackResourceDriftStatusStackResourceDriftInformation Deleted = new("DELETED");

    public static readonly StackResourceDriftStatusStackResourceDriftInformation NotChecked = new("NOT_CHECKED");

    public static readonly StackResourceDriftStatusStackResourceDriftInformation Unknown = new("UNKNOWN");

    public static readonly StackResourceDriftStatusStackResourceDriftInformation Unsupported = new("UNSUPPORTED");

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
