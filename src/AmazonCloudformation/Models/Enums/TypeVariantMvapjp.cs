using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The extension type. Conditional: You must specify either Arn, or TypeName and Type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantMvapjp>))]
public sealed class TypeVariantMvapjp : OpenStringEnum<TypeVariantMvapjp>
{
    private TypeVariantMvapjp(string value) : base(value)
    {
    }

    public static readonly TypeVariantMvapjp Resource = new("RESOURCE");

    public static readonly TypeVariantMvapjp Module = new("MODULE");

    public static readonly TypeVariantMvapjp Hook = new("HOOK");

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
