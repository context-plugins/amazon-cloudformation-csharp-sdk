using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The contract test status of the registered extension version. To return the extension test status of a specific extension version, you must specify VersionId. This applies only to registered private extension versions. CloudFormation doesn't return this information for public extensions, whether they are activated in your account. PASSED: The extension has passed all its contract tests. An extension must have a test status of PASSED before it can be published. For more information, see Publishing extensions to make them available for public use in the CloudFormation Command Line Interface (CLI
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeTestsStatus>))]
public sealed class TypeTestsStatus : OpenStringEnum<TypeTestsStatus>
{
    private TypeTestsStatus(string value) : base(value)
    {
    }

    public static readonly TypeTestsStatus Passed = new("PASSED");

    public static readonly TypeTestsStatus Failed = new("FAILED");

    public static readonly TypeTestsStatus InProgress = new("IN_PROGRESS");

    public static readonly TypeTestsStatus NotTested = new("NOT_TESTED");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<TResult> onNotTested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ when this == NotTested => onNotTested(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed,
        Action onFailed,
        Action onInProgress,
        Action onNotTested,
        Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else if (this == NotTested) onNotTested();
        else otherwise(Value);
    }
}
