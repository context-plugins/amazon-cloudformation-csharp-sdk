using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The deprecation status of the extension versions that you want to get summary information about. Valid values include: LIVE: The extension version is registered and can be used in CloudFormation operations, dependent on its provisioning behavior and visibility scope. DEPRECATED: The extension version has been deregistered and can no longer be used in CloudFormation operations. The default is LIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeprecatedStatus>))]
public sealed class DeprecatedStatus : OpenStringEnum<DeprecatedStatus>
{
    private DeprecatedStatus(string value) : base(value)
    {
    }

    public static readonly DeprecatedStatus Live = new("LIVE");

    public static readonly DeprecatedStatus Deprecated = new("DEPRECATED");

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
