using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The category of extensions to return. REGISTERED: Private extensions that have been registered for this account and Region. ACTIVATED: Public extensions that have been activated for this account and Region. THIRD_PARTY: Extensions available for use from publishers other than Amazon. This includes: Private extensions registered in the account. Public extensions from publishers other than Amazon, whether activated or not. AWS_TYPES: Extensions available for use from Amazon.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category>))]
public sealed class Category : OpenStringEnum<Category>
{
    private Category(string value) : base(value)
    {
    }

    public static readonly Category Registered = new("REGISTERED");

    public static readonly Category Activated = new("ACTIVATED");

    public static readonly Category ThirdParty = new("THIRD_PARTY");

    public static readonly Category AwsTypes = new("AWS_TYPES");

    public TResult Match<TResult>(Func<TResult> onRegistered,
        Func<TResult> onActivated,
        Func<TResult> onThirdParty,
        Func<TResult> onAwsTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Registered => onRegistered(),
            _ when this == Activated => onActivated(),
            _ when this == ThirdParty => onThirdParty(),
            _ when this == AwsTypes => onAwsTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegistered,
        Action onActivated,
        Action onThirdParty,
        Action onAwsTypes,
        Action<string> otherwise)
    {
        if (this == Registered) onRegistered();
        else if (this == Activated) onActivated();
        else if (this == ThirdParty) onThirdParty();
        else if (this == AwsTypes) onAwsTypes();
        else otherwise(Value);
    }
}
