using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record OperationEvent
{
    /// <summary>
    /// A unique identifier for this event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventId")]
    public string? EventId { get; init; }

    /// <summary>
    /// The unique ID name of the instance of the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackId")]
    public string? StackId { get; init; }

    /// <summary>
    /// The unique identifier of the operation this event belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationId")]
    public string? OperationId { get; init; }

    /// <summary>
    /// The type of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationType")]
    public OperationType? OperationType { get; init; }

    /// <summary>
    /// The current status of the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationStatus")]
    public OperationStatus? OperationStatus { get; init; }

    /// <summary>
    /// The type of event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventType")]
    public EventType? EventType { get; init; }

    /// <summary>
    /// The logical name of the resource as specified in the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogicalResourceId")]
    public string? LogicalResourceId { get; init; }

    /// <summary>
    /// The name or unique identifier that corresponds to a physical instance ID of a resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhysicalResourceId")]
    public string? PhysicalResourceId { get; init; }

    /// <summary>
    /// Type of resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// Time the status was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The time when the event started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time when the event ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Current status of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceStatus")]
    public ResourceStatusAwsCloudFormationOperationsApi? ResourceStatus { get; init; }

    /// <summary>
    /// Success or failure message associated with the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceStatusReason")]
    public string? ResourceStatusReason { get; init; }

    /// <summary>
    /// The properties used to create the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceProperties")]
    public string? ResourceProperties { get; init; }

    /// <summary>
    /// A unique identifier for the request that initiated this operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// The type name of the Hook that was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookType")]
    public string? HookType { get; init; }

    /// <summary>
    /// The status of the Hook invocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookStatus")]
    public HookStatus? HookStatus { get; init; }

    /// <summary>
    /// Additional information about the Hook status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookStatusReason")]
    public string? HookStatusReason { get; init; }

    /// <summary>
    /// The point in the operation lifecycle when the Hook was invoked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookInvocationPoint")]
    public HookInvocationPoint? HookInvocationPoint { get; init; }

    /// <summary>
    /// Specifies how Hook failures are handled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HookFailureMode")]
    public HookFailureMode? HookFailureMode { get; init; }

    /// <summary>
    /// Additional status information about the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetailedStatus")]
    public DetailedStatus? DetailedStatus { get; init; }

    /// <summary>
    /// Specifies how validation failures are handled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationFailureMode")]
    public ValidationFailureMode? ValidationFailureMode { get; init; }

    /// <summary>
    /// The name of the validation that was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationName")]
    public string? ValidationName { get; init; }

    /// <summary>
    /// The status of the validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationStatus")]
    public ValidationStatus? ValidationStatus { get; init; }

    /// <summary>
    /// Additional information about the validation status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationStatusReason")]
    public string? ValidationStatusReason { get; init; }

    /// <summary>
    /// The path within the resource where the validation was applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationPath")]
    public string? ValidationPath { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
