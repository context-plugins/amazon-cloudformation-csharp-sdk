using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of extension.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantFvirgl>))]
public sealed class TypeVariantFvirgl : OpenStringEnum<TypeVariantFvirgl>
{
    private TypeVariantFvirgl(string value) : base(value)
    {
    }

    public static readonly TypeVariantFvirgl Resource = new("RESOURCE");

    public static readonly TypeVariantFvirgl Module = new("MODULE");

    public static readonly TypeVariantFvirgl Hook = new("HOOK");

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
