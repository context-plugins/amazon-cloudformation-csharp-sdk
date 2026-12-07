using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DescribePublisherOutput
{
    /// <summary>
    /// The ID of the extension publisher.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublisherId")]
    public string? PublisherId { get; init; }

    /// <summary>
    /// Whether the publisher is verified. Currently, all registered publishers are verified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublisherStatus")]
    public PublisherStatus? PublisherStatus { get; init; }

    /// <summary>
    /// The type of account used as the identity provider when registering this publisher with CloudFormation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityProvider")]
    public IdentityProvider? IdentityProvider { get; init; }

    /// <summary>
    /// The URL to the publisher's profile with the identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublisherProfile")]
    public string? PublisherProfile { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
