using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record DescribeResourceScanInput
{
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
