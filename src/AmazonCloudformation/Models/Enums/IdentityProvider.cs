using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of account used as the identity provider when registering this publisher with CloudFormation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdentityProvider>))]
public sealed class IdentityProvider : OpenStringEnum<IdentityProvider>
{
    private IdentityProvider(string value) : base(value)
    {
    }

    public static readonly IdentityProvider AwsMarketplace = new("AWS_Marketplace");

    public static readonly IdentityProvider GitHub = new("GitHub");

    public static readonly IdentityProvider Bitbucket = new("Bitbucket");

    public TResult Match<TResult>(Func<TResult> onAwsMarketplace,
        Func<TResult> onGitHub,
        Func<TResult> onBitbucket,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsMarketplace => onAwsMarketplace(),
            _ when this == GitHub => onGitHub(),
            _ when this == Bitbucket => onBitbucket(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsMarketplace, Action onGitHub, Action onBitbucket, Action<string> otherwise)
    {
        if (this == AwsMarketplace) onAwsMarketplace();
        else if (this == GitHub) onGitHub();
        else if (this == Bitbucket) onBitbucket();
        else otherwise(Value);
    }
}
