using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionDescribeGeneratedTemplateRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeGeneratedTemplate";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or Amazon Resource Name (ARN) of a generated template.
    /// </summary>
    [JsonPropertyName("GeneratedTemplateName")]
    public required string GeneratedTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
