using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the account gate function. SUCCEEDED: The account gate function has determined that the account and Region passes any requirements for a StackSet operation to occur. CloudFormation proceeds with the stack operation in that account and Region. FAILED: The account gate function has determined that the account and Region doesn't meet the requirements for a StackSet operation to occur. CloudFormation cancels the StackSet operation in that account and Region, and sets the StackSet operation result status for that account and Region to FAILED. SKIPPED: CloudFormation has skipped callin
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudFormationOperationsApi>))]
public sealed class StatusAwsCloudFormationOperationsApi : OpenStringEnum<StatusAwsCloudFormationOperationsApi>
{
    private StatusAwsCloudFormationOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudFormationOperationsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsCloudFormationOperationsApi Failed = new("FAILED");

    public static readonly StatusAwsCloudFormationOperationsApi Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action onSkipped, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
