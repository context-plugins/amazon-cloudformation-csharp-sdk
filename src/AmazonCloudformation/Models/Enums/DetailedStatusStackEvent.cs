using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// An optional field that contains information about the detailed status of the stack event. CONFIGURATION_COMPLETE - all of the resources in the stack have reached that event. For more information, see Understand CloudFormation stack creation events in the CloudFormation User Guide. VALIDATION_FAILED - template validation failed because of invalid properties in the template. The ResourceStatusReason field shows what properties are defined incorrectly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailedStatusStackEvent>))]
public sealed class DetailedStatusStackEvent : OpenStringEnum<DetailedStatusStackEvent>
{
    private DetailedStatusStackEvent(string value) : base(value)
    {
    }

    public static readonly DetailedStatusStackEvent ConfigurationComplete = new("CONFIGURATION_COMPLETE");

    public static readonly DetailedStatusStackEvent ValidationFailed = new("VALIDATION_FAILED");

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
