using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The drift status of the stack when the change set was created. Valid values: DRIFTED – The stack has drifted from its last deployment. IN_SYNC – The stack is in sync with its last deployment. NOT_CHECKED – CloudFormation doesn’t currently return this value. UNKNOWN – The drift status could not be determined. Only present for drift-aware change sets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StackDriftStatus>))]
public sealed class StackDriftStatus : OpenStringEnum<StackDriftStatus>
{
    private StackDriftStatus(string value) : base(value)
    {
    }

    public static readonly StackDriftStatus Drifted = new("DRIFTED");

    public static readonly StackDriftStatus InSync = new("IN_SYNC");

    public static readonly StackDriftStatus Unknown = new("UNKNOWN");

    public static readonly StackDriftStatus NotChecked = new("NOT_CHECKED");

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
