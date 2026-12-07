using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ActionListTypeRegistrationsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ListTypeRegistrations";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The kind of extension. Conditional: You must specify either TypeName and Type, or Arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVariantHqnqrw? Type { get; init; }

    /// <summary>
    /// The name of the extension. Conditional: You must specify either TypeName and Type, or Arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeName")]
    public string? TypeName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the extension. Conditional: You must specify either TypeName and Type, or Arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeArn")]
    public string? TypeArn { get; init; }

    /// <summary>
    /// The current status of the extension registration request. The default is IN_PROGRESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegistrationStatusFilter")]
    public RegistrationStatusFilter? RegistrationStatusFilter { get; init; }

    /// <summary>
    /// The maximum number of results to be returned with a single call. If the number of available results exceeds this maximum, the response includes a NextToken value that you can assign to the NextToken request parameter to get the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of items to return. (You received this token from a previous call.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
