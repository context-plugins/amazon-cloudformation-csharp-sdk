using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of entity that CloudFormation changes. Resource This change is for a resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Resource = new("Resource");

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
