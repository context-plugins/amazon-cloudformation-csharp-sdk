using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record DetectStackResourceDriftOutput
{
    [JsonPropertyName("StackResourceDrift")]
    public required StackResourceDrift StackResourceDrift
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
