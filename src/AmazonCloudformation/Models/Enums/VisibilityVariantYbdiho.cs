using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The scope at which the extensions are visible and usable in CloudFormation operations. Valid values include: PRIVATE: Extensions that are visible and usable within this account and Region. This includes: Private extensions you have registered in this account and Region. Public extensions that you have activated in this account and Region. PUBLIC: Extensions that are publicly visible and available to be activated within any Amazon Web Services account. This includes extensions from Amazon Web Services and third-party publishers. The default is PRIVATE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VisibilityVariantYbdiho>))]
public sealed class VisibilityVariantYbdiho : OpenStringEnum<VisibilityVariantYbdiho>
{
    private VisibilityVariantYbdiho(string value) : base(value)
    {
    }

    public static readonly VisibilityVariantYbdiho Public = new("PUBLIC");

    public static readonly VisibilityVariantYbdiho Private = new("PRIVATE");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onPrivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onPrivate, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else otherwise(Value);
    }
}
