using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The drift status of the resource. Valid values: IN_SYNC – The resource matches its template definition. MODIFIED – Resource properties were modified outside CloudFormation. DELETED – The resource was deleted outside CloudFormation. NOT_CHECKED – CloudFormation doesn’t currently return this value. UNKNOWN – Drift status could not be determined. UNSUPPORTED – Resource type does not support actual state comparison. Only present for drift-aware change sets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceDriftStatus>))]
public sealed class ResourceDriftStatus : OpenStringEnum<ResourceDriftStatus>
{
    private ResourceDriftStatus(string value) : base(value)
    {
    }

    public static readonly ResourceDriftStatus InSync = new("IN_SYNC");

    public static readonly ResourceDriftStatus Modified = new("MODIFIED");

    public static readonly ResourceDriftStatus Deleted = new("DELETED");

    public static readonly ResourceDriftStatus NotChecked = new("NOT_CHECKED");

    public static readonly ResourceDriftStatus Unknown = new("UNKNOWN");

    public static readonly ResourceDriftStatus Unsupported = new("UNSUPPORTED");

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
