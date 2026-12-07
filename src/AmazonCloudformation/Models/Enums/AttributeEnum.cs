using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Indicates which resource attribute is triggering this update, such as a change in the resource attribute's Metadata, Properties, or Tags.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeEnum>))]
public sealed class AttributeEnum : OpenStringEnum<AttributeEnum>
{
    private AttributeEnum(string value) : base(value)
    {
    }

    public static readonly AttributeEnum Properties = new("Properties");

    public static readonly AttributeEnum Metadata = new("Metadata");

    public static readonly AttributeEnum CreationPolicy = new("CreationPolicy");

    public static readonly AttributeEnum UpdatePolicy = new("UpdatePolicy");

    public static readonly AttributeEnum DeletionPolicy = new("DeletionPolicy");

    public static readonly AttributeEnum UpdateReplacePolicy = new("UpdateReplacePolicy");

    public static readonly AttributeEnum Tags = new("Tags");

    public TResult Match<TResult>(Func<TResult> onProperties,
        Func<TResult> onMetadata,
        Func<TResult> onCreationPolicy,
        Func<TResult> onUpdatePolicy,
        Func<TResult> onDeletionPolicy,
        Func<TResult> onUpdateReplacePolicy,
        Func<TResult> onTags,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Properties => onProperties(),
            _ when this == Metadata => onMetadata(),
            _ when this == CreationPolicy => onCreationPolicy(),
            _ when this == UpdatePolicy => onUpdatePolicy(),
            _ when this == DeletionPolicy => onDeletionPolicy(),
            _ when this == UpdateReplacePolicy => onUpdateReplacePolicy(),
            _ when this == Tags => onTags(),
            _ => otherwise(Value)
        };

    public void Match(Action onProperties,
        Action onMetadata,
        Action onCreationPolicy,
        Action onUpdatePolicy,
        Action onDeletionPolicy,
        Action onUpdateReplacePolicy,
        Action onTags,
        Action<string> otherwise)
    {
        if (this == Properties) onProperties();
        else if (this == Metadata) onMetadata();
        else if (this == CreationPolicy) onCreationPolicy();
        else if (this == UpdatePolicy) onUpdatePolicy();
        else if (this == DeletionPolicy) onDeletionPolicy();
        else if (this == UpdateReplacePolicy) onUpdateReplacePolicy();
        else if (this == Tags) onTags();
        else otherwise(Value);
    }
}
