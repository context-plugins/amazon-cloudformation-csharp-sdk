using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The stack refactor operation status that's provided after calling the CreateStackRefactor action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudFormationStackRefactorApi>))]
public sealed class StatusAwsCloudFormationStackRefactorApi : OpenStringEnum<StatusAwsCloudFormationStackRefactorApi>
{
    private StatusAwsCloudFormationStackRefactorApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudFormationStackRefactorApi CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusAwsCloudFormationStackRefactorApi CreateComplete = new("CREATE_COMPLETE");

    public static readonly StatusAwsCloudFormationStackRefactorApi CreateFailed = new("CREATE_FAILED");

    public static readonly StatusAwsCloudFormationStackRefactorApi DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusAwsCloudFormationStackRefactorApi DeleteComplete = new("DELETE_COMPLETE");

    public static readonly StatusAwsCloudFormationStackRefactorApi DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
