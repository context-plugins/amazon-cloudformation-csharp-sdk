using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The kind of extension. Conditional: You must specify either TypeName and Type, or Arn.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantHqnqrw>))]
public sealed class TypeVariantHqnqrw : OpenStringEnum<TypeVariantHqnqrw>
{
    private TypeVariantHqnqrw(string value) : base(value)
    {
    }

    public static readonly TypeVariantHqnqrw Resource = new("RESOURCE");

    public static readonly TypeVariantHqnqrw Module = new("MODULE");

    public static readonly TypeVariantHqnqrw Hook = new("HOOK");

    public TResult Match<TResult>(Func<TResult> onResource,
        Func<TResult> onModule,
        Func<TResult> onHook,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resource => onResource(),
            _ when this == Module => onModule(),
            _ when this == Hook => onHook(),
            _ => otherwise(Value)
        };

    public void Match(Action onResource, Action onModule, Action onHook, Action<string> otherwise)
    {
        if (this == Resource) onResource();
        else if (this == Module) onModule();
        else if (this == Hook) onHook();
        else otherwise(Value);
    }
}
