using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionGetHookResultRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetHookResult";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The unique identifier (ID) of the Hook invocation result that you want details about. You can get the ID from the ListHookResults operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookResultId")]
    public string? HookResultId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
