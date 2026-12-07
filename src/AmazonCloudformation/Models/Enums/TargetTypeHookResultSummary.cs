using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The target type that the Hook was invoked against.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTypeHookResultSummary>))]
public sealed class TargetTypeHookResultSummary : OpenStringEnum<TargetTypeHookResultSummary>
{
    private TargetTypeHookResultSummary(string value) : base(value)
    {
    }

    public static readonly TargetTypeHookResultSummary ChangeSet = new("CHANGE_SET");

    public static readonly TargetTypeHookResultSummary Stack = new("STACK");

    public static readonly TargetTypeHookResultSummary Resource = new("RESOURCE");

    public static readonly TargetTypeHookResultSummary CloudControl = new("CLOUD_CONTROL");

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
