using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionDescribeResourceScanRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeResourceScan";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource scan.
    /// </summary>
    [JsonPropertyName("ResourceScanId")]
    public required string ResourceScanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
