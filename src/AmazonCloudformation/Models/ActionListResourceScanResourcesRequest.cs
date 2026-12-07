using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionListResourceScanResourcesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ListResourceScanResources";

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

    /// <summary>
    /// If specified, the returned resources will have the specified resource identifier (or one of them in the case where the resource has multiple identifiers).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

    /// <summary>
    /// If specified, the returned resources will be of any of the resource types with the specified prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypePrefix")]
    public string? ResourceTypePrefix { get; init; }

    /// <summary>
    /// If specified, the returned resources will have a matching tag key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagKey")]
    public string? TagKey { get; init; }

    /// <summary>
    /// If specified, the returned resources will have a matching tag value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagValue")]
    public string? TagValue { get; init; }

    /// <summary>
    /// The token for the next set of items to return. (You received this token from a previous call.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// If the number of available results exceeds this maximum, the response includes a NextToken value that you can use for the NextToken parameter to get the next set of results. By default the ListResourceScanResources API action will return at most 100 results in each response. The maximum value is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
