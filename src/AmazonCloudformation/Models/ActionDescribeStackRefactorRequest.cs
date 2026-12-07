using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionDescribeStackRefactorRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeStackRefactor";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The ID associated with the stack refactor created from the CreateStackRefactor action.
    /// </summary>
    [JsonPropertyName("StackRefactorId")]
    public required string StackRefactorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
