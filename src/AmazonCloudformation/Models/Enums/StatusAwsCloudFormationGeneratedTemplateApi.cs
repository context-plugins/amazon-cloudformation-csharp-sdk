using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the template generation. Supported values are: CreatePending - the creation of the template is pending. CreateInProgress - the creation of the template is in progress. DeletePending - the deletion of the template is pending. DeleteInProgress - the deletion of the template is in progress. UpdatePending - the update of the template is pending. UpdateInProgress - the update of the template is in progress. Failed - the template operation failed. Complete - the template operation is complete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudFormationGeneratedTemplateApi>))]
public sealed class StatusAwsCloudFormationGeneratedTemplateApi : OpenStringEnum<StatusAwsCloudFormationGeneratedTemplateApi>
{
    private StatusAwsCloudFormationGeneratedTemplateApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi CreatePending = new("CREATE_PENDING");

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi UpdatePending = new("UPDATE_PENDING");

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi DeletePending = new("DELETE_PENDING");

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi Failed = new("FAILED");

    public static readonly StatusAwsCloudFormationGeneratedTemplateApi Complete = new("COMPLETE");

    public TResult Match<TResult>(Func<TResult> onCreatePending,
        Func<TResult> onUpdatePending,
        Func<TResult> onDeletePending,
        Func<TResult> onCreateInProgress,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onFailed,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatePending => onCreatePending(),
            _ when this == UpdatePending => onUpdatePending(),
            _ when this == DeletePending => onDeletePending(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatePending,
        Action onUpdatePending,
        Action onDeletePending,
        Action onCreateInProgress,
        Action onUpdateInProgress,
        Action onDeleteInProgress,
        Action onFailed,
        Action onComplete,
        Action<string> otherwise)
    {
        if (this == CreatePending) onCreatePending();
        else if (this == UpdatePending) onUpdatePending();
        else if (this == DeletePending) onDeletePending();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == Failed) onFailed();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
