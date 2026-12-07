using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the resource's actual configuration compared to its expected configuration. DELETED: The resource differs from its expected template configuration because the resource has been deleted. MODIFIED: One or more resource properties differ from their expected values (as defined in the stack template and any values specified as template parameters). IN_SYNC: The resource's actual configuration matches its expected template configuration. NOT_CHECKED: CloudFormation does not currently return this value. UNKNOWN: CloudFormation could not run drift detection for the resource. See the DriftSta
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StackResourceDriftStatus>))]
public sealed class StackResourceDriftStatus : OpenStringEnum<StackResourceDriftStatus>
{
    private StackResourceDriftStatus(string value) : base(value)
    {
    }

    public static readonly StackResourceDriftStatus InSync = new("IN_SYNC");

    public static readonly StackResourceDriftStatus Modified = new("MODIFIED");

    public static readonly StackResourceDriftStatus Deleted = new("DELETED");

    public static readonly StackResourceDriftStatus NotChecked = new("NOT_CHECKED");

    public static readonly StackResourceDriftStatus Unknown = new("UNKNOWN");

    public static readonly StackResourceDriftStatus Unsupported = new("UNSUPPORTED");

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
