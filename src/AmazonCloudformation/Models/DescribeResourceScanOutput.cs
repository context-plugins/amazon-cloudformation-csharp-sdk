using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DescribeResourceScanOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource scan. The format is arn:${Partition}:cloudformation:${Region}:${Account}:resourceScan/${Id}. An example is arn:aws:cloudformation:us-east-1:123456789012:resourceScan/f5b490f7-7ed4-428a-aa06-31ff25db0772 .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceScanId")]
    public string? ResourceScanId { get; init; }

    /// <summary>
    /// Status of the resource scan. IN_PROGRESS The resource scan is still in progress. COMPLETE The resource scan is complete. EXPIRED The resource scan has expired. FAILED The resource scan has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsCloudFormationResourceScanApi? Status { get; init; }

    /// <summary>
    /// The reason for the resource scan status, providing more information if a failure happened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The time that the resource scan was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time that the resource scan was finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The percentage of the resource scan that has been completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PercentageCompleted")]
    public double? PercentageCompleted { get; init; }

    /// <summary>
    /// The list of resource types for the specified scan. Resource types are only available for scans with a Status set to COMPLETE or FAILED .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<string>? ResourceTypes { get; init; }

    /// <summary>
    /// The number of resources that were listed. This is only available for scans with a Status set to COMPLETE, EXPIRED, or FAILED .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesScanned")]
    public int? ResourcesScanned { get; init; }

    /// <summary>
    /// The number of resources that were read. This is only available for scans with a Status set to COMPLETE, EXPIRED, or FAILED. This field may be 0 if the resource scan failed with a ResourceScanLimitExceededException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesRead")]
    public int? ResourcesRead { get; init; }

    /// <summary>
    /// The scan filters that were used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanFilters")]
    public IReadOnlyList<ScanFilter>? ScanFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeResourceScanOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceScanId.ValueEquals(other.ResourceScanId)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && PercentageCompleted.ValueEquals(other.PercentageCompleted)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && ResourcesScanned.ValueEquals(other.ResourcesScanned)
            && ResourcesRead.ValueEquals(other.ResourcesRead)
            && ScanFilters.ValueEquals(other.ScanFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceScanId);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(PercentageCompleted);
        hash.AddValue(ResourceTypes);
        hash.AddValue(ResourcesScanned);
        hash.AddValue(ResourcesRead);
        hash.AddValue(ScanFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
