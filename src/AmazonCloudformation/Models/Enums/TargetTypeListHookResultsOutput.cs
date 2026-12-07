using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The target type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTypeListHookResultsOutput>))]
public sealed class TargetTypeListHookResultsOutput : OpenStringEnum<TargetTypeListHookResultsOutput>
{
    private TargetTypeListHookResultsOutput(string value) : base(value)
    {
    }

    public static readonly TargetTypeListHookResultsOutput ChangeSet = new("CHANGE_SET");

    public static readonly TargetTypeListHookResultsOutput Stack = new("STACK");

    public static readonly TargetTypeListHookResultsOutput Resource = new("RESOURCE");

    public static readonly TargetTypeListHookResultsOutput CloudControl = new("CLOUD_CONTROL");

    public TResult Match<TResult>(Func<TResult> onChangeSet,
        Func<TResult> onStack,
        Func<TResult> onResource,
        Func<TResult> onCloudControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChangeSet => onChangeSet(),
            _ when this == Stack => onStack(),
            _ when this == Resource => onResource(),
            _ when this == CloudControl => onCloudControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onChangeSet,
        Action onStack,
        Action onResource,
        Action onCloudControl,
        Action<string> otherwise)
    {
        if (this == ChangeSet) onChangeSet();
        else if (this == Stack) onStack();
        else if (this == Resource) onResource();
        else if (this == CloudControl) onCloudControl();
        else otherwise(Value);
    }
}
