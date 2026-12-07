using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The deprecation status of the extension version. Valid values include: LIVE: The extension is activated or registered and can be used in CloudFormation operations, dependent on its provisioning behavior and visibility scope. DEPRECATED: The extension has been deactivated or deregistered and can no longer be used in CloudFormation operations. For public third-party extensions, CloudFormation returns null.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeprecatedStatusAwsCloudFormationTypeApi>))]
public sealed class DeprecatedStatusAwsCloudFormationTypeApi : OpenStringEnum<DeprecatedStatusAwsCloudFormationTypeApi>
{
    private DeprecatedStatusAwsCloudFormationTypeApi(string value) : base(value)
    {
    }

    public static readonly DeprecatedStatusAwsCloudFormationTypeApi Live = new("LIVE");

    public static readonly DeprecatedStatusAwsCloudFormationTypeApi Deprecated = new("DEPRECATED");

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
