using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record GetStackPolicyOutput
{
    /// <summary>
    /// Structure that contains the stack policy body. For more information, see Prevent updates to stack resources in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackPolicyBody")]
    public string? StackPolicyBody { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
