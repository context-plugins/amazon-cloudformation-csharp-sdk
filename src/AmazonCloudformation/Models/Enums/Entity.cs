using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type that will be evaluated in the StackRefactorAction. The following are potential Entity types: Stack Resource
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Entity>))]
public sealed class Entity : OpenStringEnum<Entity>
{
    private Entity(string value) : base(value)
    {
    }

    public static readonly Entity Resource = new("RESOURCE");

    public static readonly Entity Stack = new("STACK");

    public TResult Match<TResult>(Func<TResult> onResource, Func<TResult> onStack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resource => onResource(),
            _ when this == Stack => onStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onResource, Action onStack, Action<string> otherwise)
    {
        if (this == Resource) onResource();
        else if (this == Stack) onStack();
        else otherwise(Value);
    }
}
