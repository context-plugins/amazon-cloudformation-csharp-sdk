using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The service used to verify the publisher identity. For more information, see Publishing extensions to make them available for public use in the CloudFormation Command Line Interface (CLI) User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublisherIdentity>))]
public sealed class PublisherIdentity : OpenStringEnum<PublisherIdentity>
{
    private PublisherIdentity(string value) : base(value)
    {
    }

    public static readonly PublisherIdentity AwsMarketplace = new("AWS_Marketplace");

    public static readonly PublisherIdentity GitHub = new("GitHub");

    public static readonly PublisherIdentity Bitbucket = new("Bitbucket");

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
