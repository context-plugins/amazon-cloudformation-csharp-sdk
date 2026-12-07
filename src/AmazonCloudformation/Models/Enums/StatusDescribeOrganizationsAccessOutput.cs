using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Presents the status of the OrganizationAccess.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeOrganizationsAccessOutput>))]
public sealed class StatusDescribeOrganizationsAccessOutput : OpenStringEnum<StatusDescribeOrganizationsAccessOutput>
{
    private StatusDescribeOrganizationsAccessOutput(string value) : base(value)
    {
    }

    public static readonly StatusDescribeOrganizationsAccessOutput Enabled = new("ENABLED");

    public static readonly StatusDescribeOrganizationsAccessOutput Disabled = new("DISABLED");

    public static readonly StatusDescribeOrganizationsAccessOutput DisabledPermanently = new("DISABLED_PERMANENTLY");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onDisabledPermanently,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == DisabledPermanently => onDisabledPermanently(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onDisabledPermanently, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == DisabledPermanently) onDisabledPermanently();
        else otherwise(Value);
    }
}
