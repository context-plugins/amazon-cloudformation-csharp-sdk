using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackSetOperationPreferences
{
    /// <summary>
    /// The concurrency type of deploying StackSets operations in Regions, could be in parallel or one Region at a time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionConcurrencyType")]
    public RegionConcurrencyType? RegionConcurrencyType { get; init; }

    /// <summary>
    /// The order of the Regions where you want to perform the stack operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionOrder")]
    public IReadOnlyList<string>? RegionOrder { get; init; }

    /// <summary>
    /// The number of accounts per Region this operation can fail in before CloudFormation stops the operation in that Region. If the operation is stopped in a Region, CloudFormation doesn't attempt the operation in any subsequent Regions. You can specify either FailureToleranceCount or FailureTolerancePercentage, but not both. By default, 0 is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureToleranceCount")]
    public int? FailureToleranceCount { get; init; }

    /// <summary>
    /// The percentage of accounts per Region this stack operation can fail in before CloudFormation stops the operation in that Region. If the operation is stopped in a Region, CloudFormation doesn't attempt the operation in any subsequent Regions. When calculating the number of accounts based on the specified percentage, CloudFormation rounds down to the next whole number. You can specify either FailureToleranceCount or FailureTolerancePercentage, but not both. By default, 0 is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureTolerancePercentage")]
    public int? FailureTolerancePercentage { get; init; }

    /// <summary>
    /// The maximum number of accounts in which to perform this operation at one time. This can depend on the value of FailureToleranceCount depending on your ConcurrencyMode. MaxConcurrentCount is at most one more than the FailureToleranceCount if you're using STRICT_FAILURE_TOLERANCE. Note that this setting lets you specify the maximum for operations. For large deployments, under certain circumstances the actual number of accounts acted upon concurrently may be lower due to service throttling. You can specify either MaxConcurrentCount or MaxConcurrentPercentage, but not both. By default, 1 is specif
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxConcurrentCount")]
    public int? MaxConcurrentCount { get; init; }

    /// <summary>
    /// The maximum percentage of accounts in which to perform this operation at one time. When calculating the number of accounts based on the specified percentage, CloudFormation rounds down to the next whole number. This is true except in cases where rounding down would result is zero. In this case, CloudFormation sets the number as one instead. Note that this setting lets you specify the maximum for operations. For large deployments, under certain circumstances the actual number of accounts acted upon concurrently may be lower due to service throttling. You can specify either MaxConcurrentCount or
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxConcurrentPercentage")]
    public int? MaxConcurrentPercentage { get; init; }

    /// <summary>
    /// Specifies how the concurrency level behaves during the operation execution. STRICT_FAILURE_TOLERANCE: This option dynamically lowers the concurrency level to ensure the number of failed accounts never exceeds the value of FailureToleranceCount +1. The initial actual concurrency is set to the lower of either the value of the MaxConcurrentCount, or the value of FailureToleranceCount +1. The actual concurrency is then reduced proportionally by the number of failures. This is the default behavior. If failure tolerance or Maximum concurrent accounts are set to percentages, the behavior is similar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConcurrencyMode")]
    public ConcurrencyMode? ConcurrencyMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackSetOperationPreferences? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionConcurrencyType.ValueEquals(other.RegionConcurrencyType)
            && RegionOrder.ValueEquals(other.RegionOrder)
            && FailureToleranceCount.ValueEquals(other.FailureToleranceCount)
            && FailureTolerancePercentage.ValueEquals(other.FailureTolerancePercentage)
            && MaxConcurrentCount.ValueEquals(other.MaxConcurrentCount)
            && MaxConcurrentPercentage.ValueEquals(other.MaxConcurrentPercentage)
            && ConcurrencyMode.ValueEquals(other.ConcurrencyMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionConcurrencyType);
        hash.AddValue(RegionOrder);
        hash.AddValue(FailureToleranceCount);
        hash.AddValue(FailureTolerancePercentage);
        hash.AddValue(MaxConcurrentCount);
        hash.AddValue(MaxConcurrentPercentage);
        hash.AddValue(ConcurrencyMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
