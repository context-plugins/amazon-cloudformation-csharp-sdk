using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Current status of the resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceStatusAwsCloudFormationOperationsApi>))]
public sealed class ResourceStatusAwsCloudFormationOperationsApi : OpenStringEnum<ResourceStatusAwsCloudFormationOperationsApi>
{
    private ResourceStatusAwsCloudFormationOperationsApi(string value) : base(value)
    {
    }

    public static readonly ResourceStatusAwsCloudFormationOperationsApi CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi CreateFailed = new("CREATE_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi CreateComplete = new("CREATE_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi DeleteFailed = new("DELETE_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi DeleteComplete = new("DELETE_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi DeleteSkipped = new("DELETE_SKIPPED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi UpdateFailed = new("UPDATE_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi UpdateComplete = new("UPDATE_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ImportFailed = new("IMPORT_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ImportComplete = new("IMPORT_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ImportInProgress = new("IMPORT_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ImportRollbackInProgress = new(
        "IMPORT_ROLLBACK_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ImportRollbackFailed = new(
        "IMPORT_ROLLBACK_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ImportRollbackComplete = new(
        "IMPORT_ROLLBACK_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ExportFailed = new("EXPORT_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ExportComplete = new("EXPORT_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ExportInProgress = new("EXPORT_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ExportRollbackInProgress = new(
        "EXPORT_ROLLBACK_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ExportRollbackFailed = new(
        "EXPORT_ROLLBACK_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi ExportRollbackComplete = new(
        "EXPORT_ROLLBACK_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi UpdateRollbackInProgress = new(
        "UPDATE_ROLLBACK_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi UpdateRollbackComplete = new(
        "UPDATE_ROLLBACK_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi UpdateRollbackFailed = new(
        "UPDATE_ROLLBACK_FAILED");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi RollbackInProgress = new(
        "ROLLBACK_IN_PROGRESS");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi RollbackComplete = new("ROLLBACK_COMPLETE");

    public static readonly ResourceStatusAwsCloudFormationOperationsApi RollbackFailed = new("ROLLBACK_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onCreateComplete,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteFailed,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteSkipped,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateFailed,
        Func<TResult> onUpdateComplete,
        Func<TResult> onImportFailed,
        Func<TResult> onImportComplete,
        Func<TResult> onImportInProgress,
        Func<TResult> onImportRollbackInProgress,
        Func<TResult> onImportRollbackFailed,
        Func<TResult> onImportRollbackComplete,
        Func<TResult> onExportFailed,
        Func<TResult> onExportComplete,
        Func<TResult> onExportInProgress,
        Func<TResult> onExportRollbackInProgress,
        Func<TResult> onExportRollbackFailed,
        Func<TResult> onExportRollbackComplete,
        Func<TResult> onUpdateRollbackInProgress,
        Func<TResult> onUpdateRollbackComplete,
        Func<TResult> onUpdateRollbackFailed,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onRollbackComplete,
        Func<TResult> onRollbackFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteSkipped => onDeleteSkipped(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == ImportFailed => onImportFailed(),
            _ when this == ImportComplete => onImportComplete(),
            _ when this == ImportInProgress => onImportInProgress(),
            _ when this == ImportRollbackInProgress => onImportRollbackInProgress(),
            _ when this == ImportRollbackFailed => onImportRollbackFailed(),
            _ when this == ImportRollbackComplete => onImportRollbackComplete(),
            _ when this == ExportFailed => onExportFailed(),
            _ when this == ExportComplete => onExportComplete(),
            _ when this == ExportInProgress => onExportInProgress(),
            _ when this == ExportRollbackInProgress => onExportRollbackInProgress(),
            _ when this == ExportRollbackFailed => onExportRollbackFailed(),
            _ when this == ExportRollbackComplete => onExportRollbackComplete(),
            _ when this == UpdateRollbackInProgress => onUpdateRollbackInProgress(),
            _ when this == UpdateRollbackComplete => onUpdateRollbackComplete(),
            _ when this == UpdateRollbackFailed => onUpdateRollbackFailed(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == RollbackComplete => onRollbackComplete(),
            _ when this == RollbackFailed => onRollbackFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateFailed,
        Action onCreateComplete,
        Action onDeleteInProgress,
        Action onDeleteFailed,
        Action onDeleteComplete,
        Action onDeleteSkipped,
        Action onUpdateInProgress,
        Action onUpdateFailed,
        Action onUpdateComplete,
        Action onImportFailed,
        Action onImportComplete,
        Action onImportInProgress,
        Action onImportRollbackInProgress,
        Action onImportRollbackFailed,
        Action onImportRollbackComplete,
        Action onExportFailed,
        Action onExportComplete,
        Action onExportInProgress,
        Action onExportRollbackInProgress,
        Action onExportRollbackFailed,
        Action onExportRollbackComplete,
        Action onUpdateRollbackInProgress,
        Action onUpdateRollbackComplete,
        Action onUpdateRollbackFailed,
        Action onRollbackInProgress,
        Action onRollbackComplete,
        Action onRollbackFailed,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteSkipped) onDeleteSkipped();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == ImportFailed) onImportFailed();
        else if (this == ImportComplete) onImportComplete();
        else if (this == ImportInProgress) onImportInProgress();
        else if (this == ImportRollbackInProgress) onImportRollbackInProgress();
        else if (this == ImportRollbackFailed) onImportRollbackFailed();
        else if (this == ImportRollbackComplete) onImportRollbackComplete();
        else if (this == ExportFailed) onExportFailed();
        else if (this == ExportComplete) onExportComplete();
        else if (this == ExportInProgress) onExportInProgress();
        else if (this == ExportRollbackInProgress) onExportRollbackInProgress();
        else if (this == ExportRollbackFailed) onExportRollbackFailed();
        else if (this == ExportRollbackComplete) onExportRollbackComplete();
        else if (this == UpdateRollbackInProgress) onUpdateRollbackInProgress();
        else if (this == UpdateRollbackComplete) onUpdateRollbackComplete();
        else if (this == UpdateRollbackFailed) onUpdateRollbackFailed();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackComplete) onRollbackComplete();
        else if (this == RollbackFailed) onRollbackFailed();
        else otherwise(Value);
    }
}
