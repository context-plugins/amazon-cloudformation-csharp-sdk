using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record HookTarget
{
    /// <summary>
    /// The target type.
    /// </summary>
    [JsonPropertyName("TargetType")]
    public string TargetType { get; } = "RESOURCE";

    /// <summary>
    /// The target name, for example, AWS::S3::Bucket.
    /// </summary>
    [JsonPropertyName("TargetTypeName")]
    public required string TargetTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the Hook invocation target.
    /// </summary>
    [JsonPropertyName("TargetId")]
    public required string TargetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The action that invoked the Hook.
    /// </summary>
    [JsonPropertyName("Action")]
    public required ActionAwsCloudFormationOperationsApi Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
