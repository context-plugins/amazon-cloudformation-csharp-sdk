using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionDescribeStackEventsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeStackEvents";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or the unique stack ID that's associated with the stack, which aren't always interchangeable: Running stacks: You can specify either the stack's name or its unique stack ID. Deleted stacks: You must specify the unique stack ID.
    /// </summary>
    [JsonPropertyName("StackName")]
    public required string StackName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token for the next set of items to return. (You received this token from a previous call.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
