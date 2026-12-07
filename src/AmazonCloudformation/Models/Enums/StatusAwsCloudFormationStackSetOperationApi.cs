using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the operation. FAILED: The operation exceeded the specified failure tolerance. The failure tolerance value that you've set for an operation is applied for each Region during stack create and update operations. If the number of failed stacks within a Region exceeds the failure tolerance, the status of the operation in the Region is set to FAILED. This in turn sets the status of the operation as a whole to FAILED, and CloudFormation cancels the operation in any remaining Regions. QUEUED: [Service-managed permissions] For automatic deployments that require a sequence of operations,
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudFormationStackSetOperationApi>))]
public sealed class StatusAwsCloudFormationStackSetOperationApi : OpenStringEnum<StatusAwsCloudFormationStackSetOperationApi>
{
    private StatusAwsCloudFormationStackSetOperationApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudFormationStackSetOperationApi Running = new("RUNNING");

    public static readonly StatusAwsCloudFormationStackSetOperationApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsCloudFormationStackSetOperationApi Failed = new("FAILED");

    public static readonly StatusAwsCloudFormationStackSetOperationApi Stopping = new("STOPPING");

    public static readonly StatusAwsCloudFormationStackSetOperationApi Stopped = new("STOPPED");

    public static readonly StatusAwsCloudFormationStackSetOperationApi Queued = new("QUEUED");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onQueued,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Queued => onQueued(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action onStopping,
        Action onStopped,
        Action onQueued,
        Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Queued) onQueued();
        else otherwise(Value);
    }
}
