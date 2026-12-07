using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The current status of the stack.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StackStatusStackSummary>))]
public sealed class StackStatusStackSummary : OpenStringEnum<StackStatusStackSummary>
{
    private StackStatusStackSummary(string value) : base(value)
    {
    }

    public static readonly StackStatusStackSummary CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StackStatusStackSummary CreateFailed = new("CREATE_FAILED");

    public static readonly StackStatusStackSummary CreateComplete = new("CREATE_COMPLETE");

    public static readonly StackStatusStackSummary RollbackInProgress = new("ROLLBACK_IN_PROGRESS");

    public static readonly StackStatusStackSummary RollbackFailed = new("ROLLBACK_FAILED");

    public static readonly StackStatusStackSummary RollbackComplete = new("ROLLBACK_COMPLETE");

    public static readonly StackStatusStackSummary DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StackStatusStackSummary DeleteFailed = new("DELETE_FAILED");

    public static readonly StackStatusStackSummary DeleteComplete = new("DELETE_COMPLETE");

    public static readonly StackStatusStackSummary UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public static readonly StackStatusStackSummary UpdateCompleteCleanupInProgress = new(
        "UPDATE_COMPLETE_CLEANUP_IN_PROGRESS");

    public static readonly StackStatusStackSummary UpdateComplete = new("UPDATE_COMPLETE");

    public static readonly StackStatusStackSummary UpdateFailed = new("UPDATE_FAILED");

    public static readonly StackStatusStackSummary UpdateRollbackInProgress = new("UPDATE_ROLLBACK_IN_PROGRESS");

    public static readonly StackStatusStackSummary UpdateRollbackFailed = new("UPDATE_ROLLBACK_FAILED");

    public static readonly StackStatusStackSummary UpdateRollbackCompleteCleanupInProgress = new(
        "UPDATE_ROLLBACK_COMPLETE_CLEANUP_IN_PROGRESS");

    public static readonly StackStatusStackSummary UpdateRollbackComplete = new("UPDATE_ROLLBACK_COMPLETE");

    public static readonly StackStatusStackSummary ReviewInProgress = new("REVIEW_IN_PROGRESS");

    public static readonly StackStatusStackSummary ImportInProgress = new("IMPORT_IN_PROGRESS");

    public static readonly StackStatusStackSummary ImportComplete = new("IMPORT_COMPLETE");

    public static readonly StackStatusStackSummary ImportRollbackInProgress = new("IMPORT_ROLLBACK_IN_PROGRESS");

    public static readonly StackStatusStackSummary ImportRollbackFailed = new("IMPORT_ROLLBACK_FAILED");

    public static readonly StackStatusStackSummary ImportRollbackComplete = new("IMPORT_ROLLBACK_COMPLETE");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onCreateComplete,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onRollbackFailed,
        Func<TResult> onRollbackComplete,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteFailed,
        Func<TResult> onDeleteComplete,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateCompleteCleanupInProgress,
        Func<TResult> onUpdateComplete,
        Func<TResult> onUpdateFailed,
        Func<TResult> onUpdateRollbackInProgress,
        Func<TResult> onUpdateRollbackFailed,
        Func<TResult> onUpdateRollbackCompleteCleanupInProgress,
        Func<TResult> onUpdateRollbackComplete,
        Func<TResult> onReviewInProgress,
        Func<TResult> onImportInProgress,
        Func<TResult> onImportComplete,
        Func<TResult> onImportRollbackInProgress,
        Func<TResult> onImportRollbackFailed,
        Func<TResult> onImportRollbackComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == RollbackFailed => onRollbackFailed(),
            _ when this == RollbackComplete => onRollbackComplete(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateCompleteCleanupInProgress => onUpdateCompleteCleanupInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == UpdateRollbackInProgress => onUpdateRollbackInProgress(),
            _ when this == UpdateRollbackFailed => onUpdateRollbackFailed(),
            _ when this == UpdateRollbackCompleteCleanupInProgress => onUpdateRollbackCompleteCleanupInProgress(),
            _ when this == UpdateRollbackComplete => onUpdateRollbackComplete(),
            _ when this == ReviewInProgress => onReviewInProgress(),
            _ when this == ImportInProgress => onImportInProgress(),
            _ when this == ImportComplete => onImportComplete(),
            _ when this == ImportRollbackInProgress => onImportRollbackInProgress(),
            _ when this == ImportRollbackFailed => onImportRollbackFailed(),
            _ when this == ImportRollbackComplete => onImportRollbackComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateFailed,
        Action onCreateComplete,
        Action onRollbackInProgress,
        Action onRollbackFailed,
        Action onRollbackComplete,
        Action onDeleteInProgress,
        Action onDeleteFailed,
        Action onDeleteComplete,
        Action onUpdateInProgress,
        Action onUpdateCompleteCleanupInProgress,
        Action onUpdateComplete,
        Action onUpdateFailed,
        Action onUpdateRollbackInProgress,
        Action onUpdateRollbackFailed,
        Action onUpdateRollbackCompleteCleanupInProgress,
        Action onUpdateRollbackComplete,
        Action onReviewInProgress,
        Action onImportInProgress,
        Action onImportComplete,
        Action onImportRollbackInProgress,
        Action onImportRollbackFailed,
        Action onImportRollbackComplete,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackFailed) onRollbackFailed();
        else if (this == RollbackComplete) onRollbackComplete();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateCompleteCleanupInProgress) onUpdateCompleteCleanupInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == UpdateRollbackInProgress) onUpdateRollbackInProgress();
        else if (this == UpdateRollbackFailed) onUpdateRollbackFailed();
        else if (this == UpdateRollbackCompleteCleanupInProgress) onUpdateRollbackCompleteCleanupInProgress();
        else if (this == UpdateRollbackComplete) onUpdateRollbackComplete();
        else if (this == ReviewInProgress) onReviewInProgress();
        else if (this == ImportInProgress) onImportInProgress();
        else if (this == ImportComplete) onImportComplete();
        else if (this == ImportRollbackInProgress) onImportRollbackInProgress();
        else if (this == ImportRollbackFailed) onImportRollbackFailed();
        else if (this == ImportRollbackComplete) onImportRollbackComplete();
        else otherwise(Value);
    }
}
