using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionDeactivateOrganizationsAccessRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeactivateOrganizationsAccess";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
