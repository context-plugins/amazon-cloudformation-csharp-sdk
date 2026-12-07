using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The Hook target type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetType>))]
public sealed class TargetType : OpenStringEnum<TargetType>
{
    private TargetType(string value) : base(value)
    {
    }

    public static readonly TargetType Resource = new("RESOURCE");

    public TResult Match<TResult>(Func<TResult> onResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resource => onResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onResource, Action<string> otherwise)
    {
        if (this == Resource) onResource();
        else otherwise(Value);
    }
}
