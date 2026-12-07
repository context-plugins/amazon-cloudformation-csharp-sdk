using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The detection type is one of the following: Auto: CloudFormation figured out the mapping on its own. Manual: The customer provided the mapping in the ResourceMapping parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Detection>))]
public sealed class Detection : OpenStringEnum<Detection>
{
    private Detection(string value) : base(value)
    {
    }

    public static readonly Detection Auto = new("AUTO");

    public static readonly Detection Manual = new("MANUAL");

    public TResult Match<TResult>(Func<TResult> onAuto, Func<TResult> onManual, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onManual, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
