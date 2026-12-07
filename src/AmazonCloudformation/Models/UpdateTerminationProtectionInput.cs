using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record UpdateTerminationProtectionInput
{
    /// <summary>
    /// Whether to enable termination protection on the specified stack.
    /// </summary>
    [JsonPropertyName("EnableTerminationProtection")]
    public required bool EnableTerminationProtection { get; init; }

    /// <summary>
    /// The name or unique ID of the stack for which you want to set termination protection.
    /// </summary>
    [JsonPropertyName("StackName")]
    public required string StackName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
