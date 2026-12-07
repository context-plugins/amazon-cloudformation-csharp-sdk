using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of this warning. For more information, see Resolve write-only properties in the CloudFormation User Guide. MUTUALLY_EXCLUSIVE_PROPERTIES - The resource requires mutually-exclusive write-only properties. The IaC generator selects one set of mutually exclusive properties and converts the included properties into parameters. The parameter names have a suffix OneOf and the parameter descriptions indicate that the corresponding property can be replaced with other exclusive properties. UNSUPPORTED_PROPERTIES - Unsupported properties are present in the resource. One example of unsupported pr
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCloudFormationGeneratedTemplateApi>))]
public sealed class TypeAwsCloudFormationGeneratedTemplateApi : OpenStringEnum<TypeAwsCloudFormationGeneratedTemplateApi>
{
    private TypeAwsCloudFormationGeneratedTemplateApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCloudFormationGeneratedTemplateApi MutuallyExclusiveProperties = new(
        "MUTUALLY_EXCLUSIVE_PROPERTIES");

    public static readonly TypeAwsCloudFormationGeneratedTemplateApi UnsupportedProperties = new(
        "UNSUPPORTED_PROPERTIES");

    public static readonly TypeAwsCloudFormationGeneratedTemplateApi MutuallyExclusiveTypes = new(
        "MUTUALLY_EXCLUSIVE_TYPES");

    public static readonly TypeAwsCloudFormationGeneratedTemplateApi ExcludedProperties = new("EXCLUDED_PROPERTIES");

    public static readonly TypeAwsCloudFormationGeneratedTemplateApi ExcludedResources = new("EXCLUDED_RESOURCES");

    public TResult Match<TResult>(Func<TResult> onMutuallyExclusiveProperties,
        Func<TResult> onUnsupportedProperties,
        Func<TResult> onMutuallyExclusiveTypes,
        Func<TResult> onExcludedProperties,
        Func<TResult> onExcludedResources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MutuallyExclusiveProperties => onMutuallyExclusiveProperties(),
            _ when this == UnsupportedProperties => onUnsupportedProperties(),
            _ when this == MutuallyExclusiveTypes => onMutuallyExclusiveTypes(),
            _ when this == ExcludedProperties => onExcludedProperties(),
            _ when this == ExcludedResources => onExcludedResources(),
            _ => otherwise(Value)
        };

    public void Match(Action onMutuallyExclusiveProperties,
        Action onUnsupportedProperties,
        Action onMutuallyExclusiveTypes,
        Action onExcludedProperties,
        Action onExcludedResources,
        Action<string> otherwise)
    {
        if (this == MutuallyExclusiveProperties) onMutuallyExclusiveProperties();
        else if (this == UnsupportedProperties) onUnsupportedProperties();
        else if (this == MutuallyExclusiveTypes) onMutuallyExclusiveTypes();
        else if (this == ExcludedProperties) onExcludedProperties();
        else if (this == ExcludedResources) onExcludedResources();
        else otherwise(Value);
    }
}
