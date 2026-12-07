using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ActionRecordHandlerProgressRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "RecordHandlerProgress";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// Reserved for use by the CloudFormation CLI.
    /// </summary>
    [JsonPropertyName("BearerToken")]
    public required string BearerToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reserved for use by the CloudFormation CLI.
    /// </summary>
    [JsonPropertyName("OperationStatus")]
    public required OperationStatusPending OperationStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reserved for use by the CloudFormation CLI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentOperationStatus")]
    public CurrentOperationStatus? CurrentOperationStatus { get; init; }

    /// <summary>
    /// Reserved for use by the CloudFormation CLI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// Reserved for use by the CloudFormation CLI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public ErrorCode? ErrorCode { get; init; }

    /// <summary>
    /// Reserved for use by the CloudFormation CLI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceModel")]
    public string? ResourceModel { get; init; }

    /// <summary>
    /// Reserved for use by the CloudFormation CLI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
