using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Status of the StackSet's actual configuration compared to its expected template and parameter configuration. DRIFTED: One or more of the stack instances belonging to the StackSet differs from the expected template and parameter configuration. A stack instance is considered to have drifted if one or more of the resources in the associated stack have drifted. NOT_CHECKED: CloudFormation hasn't checked the StackSet for drift. IN_SYNC: All of the stack instances belonging to the StackSet stack match the expected template and parameter configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DriftStatusAwsCloudFormationStackSetApi>))]
public sealed class DriftStatusAwsCloudFormationStackSetApi : OpenStringEnum<DriftStatusAwsCloudFormationStackSetApi>
{
    private DriftStatusAwsCloudFormationStackSetApi(string value) : base(value)
    {
    }

    public static readonly DriftStatusAwsCloudFormationStackSetApi Drifted = new("DRIFTED");

    public static readonly DriftStatusAwsCloudFormationStackSetApi InSync = new("IN_SYNC");

    public static readonly DriftStatusAwsCloudFormationStackSetApi NotChecked = new("NOT_CHECKED");

    public TResult Match<TResult>(Func<TResult> onDrifted,
        Func<TResult> onInSync,
        Func<TResult> onNotChecked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Drifted => onDrifted(),
            _ when this == InSync => onInSync(),
            _ when this == NotChecked => onNotChecked(),
            _ => otherwise(Value)
        };

    public void Match(Action onDrifted, Action onInSync, Action onNotChecked, Action<string> otherwise)
    {
        if (this == Drifted) onDrifted();
        else if (this == InSync) onInSync();
        else if (this == NotChecked) onNotChecked();
        else otherwise(Value);
    }
}
