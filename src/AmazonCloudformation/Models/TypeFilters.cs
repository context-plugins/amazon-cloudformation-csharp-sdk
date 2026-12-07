using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record TypeFilters
{
    /// <summary>
    /// The category of extensions to return. REGISTERED: Private extensions that have been registered for this account and Region. ACTIVATED: Public extensions that have been activated for this account and Region. THIRD_PARTY: Extensions available for use from publishers other than Amazon. This includes: Private extensions registered in the account. Public extensions from publishers other than Amazon, whether activated or not. AWS_TYPES: Extensions available for use from Amazon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Category")]
    public Category? Category { get; init; }

    /// <summary>
    /// The id of the publisher of the extension. Extensions published by Amazon aren't assigned a publisher ID. Use the AWS_TYPES category to specify a list of types published by Amazon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublisherId")]
    public string? PublisherId { get; init; }

    /// <summary>
    /// A prefix to use as a filter for results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeNamePrefix")]
    public string? TypeNamePrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
