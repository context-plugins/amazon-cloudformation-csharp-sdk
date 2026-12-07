using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of extension. Conditional: You must specify ConfigurationArn, or Type and TypeName.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantCcdvnp>))]
public sealed class TypeVariantCcdvnp : OpenStringEnum<TypeVariantCcdvnp>
{
    private TypeVariantCcdvnp(string value) : base(value)
    {
    }

    public static readonly TypeVariantCcdvnp Resource = new("RESOURCE");

    public static readonly TypeVariantCcdvnp Module = new("MODULE");

    public static readonly TypeVariantCcdvnp Hook = new("HOOK");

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
