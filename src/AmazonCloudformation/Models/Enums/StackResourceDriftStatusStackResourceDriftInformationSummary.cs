using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the resource's actual configuration compared to its expected configuration. DELETED: The resource differs from its expected configuration in that it has been deleted. MODIFIED: The resource differs from its expected configuration. NOT_CHECKED: CloudFormation hasn't checked if the resource differs from its expected configuration. Any resources that don't currently support drift detection have a status of NOT_CHECKED. For more information, see Resource type support for imports and drift detection. If you performed a ContinueUpdateRollback operation on a stack, resources skipped using R
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StackResourceDriftStatusStackResourceDriftInformationSummary>))]
public sealed class StackResourceDriftStatusStackResourceDriftInformationSummary : OpenStringEnum<StackResourceDriftStatusStackResourceDriftInformationSummary>
{
    private StackResourceDriftStatusStackResourceDriftInformationSummary(string value) : base(value)
    {
    }

    public static readonly StackResourceDriftStatusStackResourceDriftInformationSummary InSync = new("IN_SYNC");

    public static readonly StackResourceDriftStatusStackResourceDriftInformationSummary Modified = new("MODIFIED");

    public static readonly StackResourceDriftStatusStackResourceDriftInformationSummary Deleted = new("DELETED");

    public static readonly StackResourceDriftStatusStackResourceDriftInformationSummary NotChecked = new("NOT_CHECKED");

    public static readonly StackResourceDriftStatusStackResourceDriftInformationSummary Unknown = new("UNKNOWN");

    public static readonly StackResourceDriftStatusStackResourceDriftInformationSummary Unsupported = new(
        "UNSUPPORTED");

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
