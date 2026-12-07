using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ActionSignalResourceRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "SignalResource";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The stack name or unique stack ID that includes the resource that you want to signal.
    /// </summary>
    [JsonPropertyName("StackName")]
    public required string StackName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The logical ID of the resource that you want to signal. The logical ID is the name of the resource that given in the template.
    /// </summary>
    [JsonPropertyName("LogicalResourceId")]
    public required string LogicalResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique ID of the signal. When you signal Amazon EC2 instances or Auto Scaling groups, specify the instance ID that you are signaling as the unique ID. If you send multiple signals to a single resource (such as signaling a wait condition), each signal requires a different unique ID.
    /// </summary>
    [JsonPropertyName("UniqueId")]
    public required string UniqueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the signal, which is either success or failure. A failure signal causes CloudFormation to immediately fail the stack creation or update.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusSuccess Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
