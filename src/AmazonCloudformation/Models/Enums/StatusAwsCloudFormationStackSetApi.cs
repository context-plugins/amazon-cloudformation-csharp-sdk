using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the StackSet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudFormationStackSetApi>))]
public sealed class StatusAwsCloudFormationStackSetApi : OpenStringEnum<StatusAwsCloudFormationStackSetApi>
{
    private StatusAwsCloudFormationStackSetApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudFormationStackSetApi Active = new("ACTIVE");

    public static readonly StatusAwsCloudFormationStackSetApi Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDeleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
