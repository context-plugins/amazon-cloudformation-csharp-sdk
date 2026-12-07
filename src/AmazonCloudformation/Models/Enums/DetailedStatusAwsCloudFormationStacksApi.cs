using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The detailed status of the resource or stack. If CONFIGURATION_COMPLETE is present, the resource or resource configuration phase has completed and the stabilization of the resources is in progress. The StackSets CONFIGURATION_COMPLETE when all of the resources in the stack have reached that event. For more information, see Understand CloudFormation stack creation events in the CloudFormation User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailedStatusAwsCloudFormationStacksApi>))]
public sealed class DetailedStatusAwsCloudFormationStacksApi : OpenStringEnum<DetailedStatusAwsCloudFormationStacksApi>
{
    private DetailedStatusAwsCloudFormationStacksApi(string value) : base(value)
    {
    }

    public static readonly DetailedStatusAwsCloudFormationStacksApi ConfigurationComplete = new(
        "CONFIGURATION_COMPLETE");

    public static readonly DetailedStatusAwsCloudFormationStacksApi ValidationFailed = new("VALIDATION_FAILED");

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
