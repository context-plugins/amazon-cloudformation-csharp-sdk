using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Filters results by target type. Currently, only CHANGE_SET and CLOUD_CONTROL are supported filter options. Required when TargetId is specified and cannot be used otherwise.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTypeChangeset>))]
public sealed class TargetTypeChangeset : OpenStringEnum<TargetTypeChangeset>
{
    private TargetTypeChangeset(string value) : base(value)
    {
    }

    public static readonly TargetTypeChangeset ChangeSet = new("CHANGE_SET");

    public static readonly TargetTypeChangeset Stack = new("STACK");

    public static readonly TargetTypeChangeset Resource = new("RESOURCE");

    public static readonly TargetTypeChangeset CloudControl = new("CLOUD_CONTROL");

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
