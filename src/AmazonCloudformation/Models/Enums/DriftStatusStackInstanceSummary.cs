using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the stack instance's actual configuration compared to the expected template and parameter configuration of the StackSet it belongs to. DRIFTED: The stack differs from the expected template and parameter configuration of the StackSet it belongs to. A stack instance is considered to have drifted if one or more of the resources in the associated stack have drifted. NOT_CHECKED: CloudFormation hasn't checked if the stack instance differs from its expected StackSet configuration. IN_SYNC: The stack instance's actual configuration matches its expected StackSet configuration. UNKNOWN: This
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DriftStatusStackInstanceSummary>))]
public sealed class DriftStatusStackInstanceSummary : OpenStringEnum<DriftStatusStackInstanceSummary>
{
    private DriftStatusStackInstanceSummary(string value) : base(value)
    {
    }

    public static readonly DriftStatusStackInstanceSummary Drifted = new("DRIFTED");

    public static readonly DriftStatusStackInstanceSummary InSync = new("IN_SYNC");

    public static readonly DriftStatusStackInstanceSummary Unknown = new("UNKNOWN");

    public static readonly DriftStatusStackInstanceSummary NotChecked = new("NOT_CHECKED");

    public TResult Match<TResult>(Func<TResult> onDrifted,
        Func<TResult> onInSync,
        Func<TResult> onUnknown,
        Func<TResult> onNotChecked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Drifted => onDrifted(),
            _ when this == InSync => onInSync(),
            _ when this == Unknown => onUnknown(),
            _ when this == NotChecked => onNotChecked(),
            _ => otherwise(Value)
        };

    public void Match(Action onDrifted,
        Action onInSync,
        Action onUnknown,
        Action onNotChecked,
        Action<string> otherwise)
    {
        if (this == Drifted) onDrifted();
        else if (this == InSync) onInSync();
        else if (this == Unknown) onUnknown();
        else if (this == NotChecked) onNotChecked();
        else otherwise(Value);
    }
}
