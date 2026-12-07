using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The extension type. Conditional: You must specify PublicTypeArn, or TypeName, Type, and PublisherId.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCloudFormationOperationsApi>))]
public sealed class TypeAwsCloudFormationOperationsApi : OpenStringEnum<TypeAwsCloudFormationOperationsApi>
{
    private TypeAwsCloudFormationOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCloudFormationOperationsApi Resource = new("RESOURCE");

    public static readonly TypeAwsCloudFormationOperationsApi Module = new("MODULE");

    public static readonly TypeAwsCloudFormationOperationsApi Hook = new("HOOK");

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
