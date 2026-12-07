using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Whether the publisher is verified. Currently, all registered publishers are verified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublisherStatus>))]
public sealed class PublisherStatus : OpenStringEnum<PublisherStatus>
{
    private PublisherStatus(string value) : base(value)
    {
    }

    public static readonly PublisherStatus Verified = new("VERIFIED");

    public static readonly PublisherStatus Unverified = new("UNVERIFIED");

    public TResult Match<TResult>(Func<TResult> onVerified,
        Func<TResult> onUnverified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Verified => onVerified(),
            _ when this == Unverified => onUnverified(),
            _ => otherwise(Value)
        };

    public void Match(Action onVerified, Action onUnverified, Action<string> otherwise)
    {
        if (this == Verified) onVerified();
        else if (this == Unverified) onUnverified();
        else otherwise(Value);
    }
}
