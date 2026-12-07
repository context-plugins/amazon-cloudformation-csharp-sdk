using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope Properties = new("Properties");

    public static readonly Scope Metadata = new("Metadata");

    public static readonly Scope CreationPolicy = new("CreationPolicy");

    public static readonly Scope UpdatePolicy = new("UpdatePolicy");

    public static readonly Scope DeletionPolicy = new("DeletionPolicy");

    public static readonly Scope UpdateReplacePolicy = new("UpdateReplacePolicy");

    public static readonly Scope Tags = new("Tags");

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
