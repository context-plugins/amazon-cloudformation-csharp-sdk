using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionDescribeChangeSetHooksRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeChangeSetHooks";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or Amazon Resource Name (ARN) of the change set that you want to describe.
    /// </summary>
    [JsonPropertyName("ChangeSetName")]
    public required string ChangeSetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If you specified the name of a change set, specify the stack name or stack ID (ARN) of the change set you want to describe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackName")]
    public string? StackName { get; init; }

    /// <summary>
    /// The token for the next set of items to return. (You received this token from a previous call.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// If specified, lists only the Hooks related to the specified LogicalResourceId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogicalResourceId")]
    public string? LogicalResourceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
