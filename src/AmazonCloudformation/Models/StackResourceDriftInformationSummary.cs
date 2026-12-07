using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackResourceDriftInformationSummary
{
    /// <summary>
    /// Status of the resource's actual configuration compared to its expected configuration. DELETED: The resource differs from its expected configuration in that it has been deleted. MODIFIED: The resource differs from its expected configuration. NOT_CHECKED: CloudFormation hasn't checked if the resource differs from its expected configuration. Any resources that don't currently support drift detection have a status of NOT_CHECKED. For more information, see Resource type support for imports and drift detection. If you performed a ContinueUpdateRollback operation on a stack, resources skipped using R
    /// </summary>
    [JsonPropertyName("StackResourceDriftStatus")]
    public required StackResourceDriftStatusStackResourceDriftInformationSummary StackResourceDriftStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When CloudFormation last checked if the resource had drifted from its expected configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastCheckTimestamp")]
    public DateTimeOffset? LastCheckTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
