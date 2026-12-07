using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the stack's actual configuration compared to its expected configuration. DRIFTED: The stack differs from its expected template configuration. A stack is considered to have drifted if one or more of its resources have drifted. NOT_CHECKED: CloudFormation hasn't checked if the stack differs from its expected template configuration. IN_SYNC: The stack's actual configuration matches its expected template configuration. UNKNOWN: CloudFormation could not run drift detection for a resource in the stack. See the DetectionStatusReason for details.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StackDriftStatusAwsCloudFormationOperationsApi>))]
public sealed class StackDriftStatusAwsCloudFormationOperationsApi : OpenStringEnum<StackDriftStatusAwsCloudFormationOperationsApi>
{
    private StackDriftStatusAwsCloudFormationOperationsApi(string value) : base(value)
    {
    }

    public static readonly StackDriftStatusAwsCloudFormationOperationsApi Drifted = new("DRIFTED");

    public static readonly StackDriftStatusAwsCloudFormationOperationsApi InSync = new("IN_SYNC");

    public static readonly StackDriftStatusAwsCloudFormationOperationsApi Unknown = new("UNKNOWN");

    public static readonly StackDriftStatusAwsCloudFormationOperationsApi NotChecked = new("NOT_CHECKED");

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
