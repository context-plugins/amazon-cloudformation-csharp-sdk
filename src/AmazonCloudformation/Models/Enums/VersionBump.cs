using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Manually updates a previously-activated type to a new major or minor version, if available. You can also use this parameter to update the value of AutoUpdate. MAJOR: CloudFormation updates the extension to the newest major version, if one is available. MINOR: CloudFormation updates the extension to the newest minor version, if one is available.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VersionBump>))]
public sealed class VersionBump : OpenStringEnum<VersionBump>
{
    private VersionBump(string value) : base(value)
    {
    }

    public static readonly VersionBump Major = new("MAJOR");

    public static readonly VersionBump Minor = new("MINOR");

    public TResult Match<TResult>(Func<TResult> onMajor, Func<TResult> onMinor, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Major => onMajor(),
            _ when this == Minor => onMinor(),
            _ => otherwise(Value)
        };

    public void Match(Action onMajor, Action onMinor, Action<string> otherwise)
    {
        if (this == Major) onMajor();
        else if (this == Minor) onMinor();
        else otherwise(Value);
    }
}
