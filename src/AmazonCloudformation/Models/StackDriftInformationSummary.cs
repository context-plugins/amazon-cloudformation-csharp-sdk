using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackDriftInformationSummary
{
    /// <summary>
    /// Status of the stack's actual configuration compared to its expected template configuration. DRIFTED: The stack differs from its expected template configuration. A stack is considered to have drifted if one or more of its resources have drifted. NOT_CHECKED: CloudFormation hasn't checked if the stack differs from its expected template configuration. IN_SYNC: The stack's actual configuration matches its expected template configuration. UNKNOWN: CloudFormation could not run drift detection for a resource in the stack.
    /// </summary>
    [JsonPropertyName("StackDriftStatus")]
    public required StackDriftStatusAwsCloudFormationStacksApi StackDriftStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Most recent time when a drift detection operation was initiated on the stack, or any of its individual resources that support drift detection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastCheckTimestamp")]
    public DateTimeOffset? LastCheckTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
