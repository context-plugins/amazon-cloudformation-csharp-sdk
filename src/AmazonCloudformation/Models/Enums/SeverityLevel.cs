using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The relative risk associated with any violations of this type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SeverityLevel>))]
public sealed class SeverityLevel : OpenStringEnum<SeverityLevel>
{
    private SeverityLevel(string value) : base(value)
    {
    }

    public static readonly SeverityLevel Informational = new("INFORMATIONAL");

    public static readonly SeverityLevel Low = new("LOW");

    public static readonly SeverityLevel Medium = new("MEDIUM");

    public static readonly SeverityLevel High = new("HIGH");

    public static readonly SeverityLevel Critical = new("CRITICAL");

    public TResult Match<TResult>(Func<TResult> onInformational,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onCritical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Informational => onInformational(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Critical => onCritical(),
            _ => otherwise(Value)
        };

    public void Match(Action onInformational,
        Action onLow,
        Action onMedium,
        Action onHigh,
        Action onCritical,
        Action<string> otherwise)
    {
        if (this == Informational) onInformational();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Critical) onCritical();
        else otherwise(Value);
    }
}
