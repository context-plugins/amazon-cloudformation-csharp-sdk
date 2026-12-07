using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The deprecation status of the extension that you want to get summary information about. Valid values include: LIVE: The extension is registered for use in CloudFormation operations. DEPRECATED: The extension has been deregistered and can no longer be used in CloudFormation operations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeprecatedStatusVariantIsolua>))]
public sealed class DeprecatedStatusVariantIsolua : OpenStringEnum<DeprecatedStatusVariantIsolua>
{
    private DeprecatedStatusVariantIsolua(string value) : base(value)
    {
    }

    public static readonly DeprecatedStatusVariantIsolua Live = new("LIVE");

    public static readonly DeprecatedStatusVariantIsolua Deprecated = new("DEPRECATED");

    public TResult Match<TResult>(Func<TResult> onLive, Func<TResult> onDeprecated, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Live => onLive(),
            _ when this == Deprecated => onDeprecated(),
            _ => otherwise(Value)
        };

    public void Match(Action onLive, Action onDeprecated, Action<string> otherwise)
    {
        if (this == Live) onLive();
        else if (this == Deprecated) onDeprecated();
        else otherwise(Value);
    }
}
