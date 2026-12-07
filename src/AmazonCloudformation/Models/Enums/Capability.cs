using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Capability>))]
public sealed class Capability : OpenStringEnum<Capability>
{
    private Capability(string value) : base(value)
    {
    }

    public static readonly Capability CapabilityIam = new("CAPABILITY_IAM");

    public static readonly Capability CapabilityNamedIam = new("CAPABILITY_NAMED_IAM");

    public static readonly Capability CapabilityAutoExpand = new("CAPABILITY_AUTO_EXPAND");

    public TResult Match<TResult>(Func<TResult> onCapabilityIam,
        Func<TResult> onCapabilityNamedIam,
        Func<TResult> onCapabilityAutoExpand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapabilityIam => onCapabilityIam(),
            _ when this == CapabilityNamedIam => onCapabilityNamedIam(),
            _ when this == CapabilityAutoExpand => onCapabilityAutoExpand(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapabilityIam,
        Action onCapabilityNamedIam,
        Action onCapabilityAutoExpand,
        Action<string> otherwise)
    {
        if (this == CapabilityIam) onCapabilityIam();
        else if (this == CapabilityNamedIam) onCapabilityNamedIam();
        else if (this == CapabilityAutoExpand) onCapabilityAutoExpand();
        else otherwise(Value);
    }
}
