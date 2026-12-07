using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Additional status information about the operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailedStatus>))]
public sealed class DetailedStatus : OpenStringEnum<DetailedStatus>
{
    private DetailedStatus(string value) : base(value)
    {
    }

    public static readonly DetailedStatus ConfigurationComplete = new("CONFIGURATION_COMPLETE");

    public static readonly DetailedStatus ValidationFailed = new("VALIDATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onConfigurationComplete,
        Func<TResult> onValidationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConfigurationComplete => onConfigurationComplete(),
            _ when this == ValidationFailed => onValidationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfigurationComplete, Action onValidationFailed, Action<string> otherwise)
    {
        if (this == ConfigurationComplete) onConfigurationComplete();
        else if (this == ValidationFailed) onValidationFailed();
        else otherwise(Value);
    }
}
