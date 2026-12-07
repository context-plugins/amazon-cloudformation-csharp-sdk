using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of filter to apply.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAwsCloudFormationStackInstanceApi>))]
public sealed class NameAwsCloudFormationStackInstanceApi : OpenStringEnum<NameAwsCloudFormationStackInstanceApi>
{
    private NameAwsCloudFormationStackInstanceApi(string value) : base(value)
    {
    }

    public static readonly NameAwsCloudFormationStackInstanceApi DetailedStatus = new("DETAILED_STATUS");

    public static readonly NameAwsCloudFormationStackInstanceApi LastOperationId = new("LAST_OPERATION_ID");

    public static readonly NameAwsCloudFormationStackInstanceApi DriftStatus = new("DRIFT_STATUS");

    public TResult Match<TResult>(Func<TResult> onDetailedStatus,
        Func<TResult> onLastOperationId,
        Func<TResult> onDriftStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DetailedStatus => onDetailedStatus(),
            _ when this == LastOperationId => onLastOperationId(),
            _ when this == DriftStatus => onDriftStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onDetailedStatus, Action onLastOperationId, Action onDriftStatus, Action<string> otherwise)
    {
        if (this == DetailedStatus) onDetailedStatus();
        else if (this == LastOperationId) onLastOperationId();
        else if (this == DriftStatus) onDriftStatus();
        else otherwise(Value);
    }
}
