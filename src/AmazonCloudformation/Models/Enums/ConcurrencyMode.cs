using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Specifies how the concurrency level behaves during the operation execution. STRICT_FAILURE_TOLERANCE: This option dynamically lowers the concurrency level to ensure the number of failed accounts never exceeds the value of FailureToleranceCount +1. The initial actual concurrency is set to the lower of either the value of the MaxConcurrentCount, or the value of FailureToleranceCount +1. The actual concurrency is then reduced proportionally by the number of failures. This is the default behavior. If failure tolerance or Maximum concurrent accounts are set to percentages, the behavior is similar.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConcurrencyMode>))]
public sealed class ConcurrencyMode : OpenStringEnum<ConcurrencyMode>
{
    private ConcurrencyMode(string value) : base(value)
    {
    }

    public static readonly ConcurrencyMode StrictFailureTolerance = new("STRICT_FAILURE_TOLERANCE");

    public static readonly ConcurrencyMode SoftFailureTolerance = new("SOFT_FAILURE_TOLERANCE");

    public TResult Match<TResult>(Func<TResult> onStrictFailureTolerance,
        Func<TResult> onSoftFailureTolerance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StrictFailureTolerance => onStrictFailureTolerance(),
            _ when this == SoftFailureTolerance => onSoftFailureTolerance(),
            _ => otherwise(Value)
        };

    public void Match(Action onStrictFailureTolerance, Action onSoftFailureTolerance, Action<string> otherwise)
    {
        if (this == StrictFailureTolerance) onStrictFailureTolerance();
        else if (this == SoftFailureTolerance) onSoftFailureTolerance();
        else otherwise(Value);
    }
}
