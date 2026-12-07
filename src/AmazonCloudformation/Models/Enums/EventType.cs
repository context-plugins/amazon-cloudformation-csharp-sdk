using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType StackEvent = new("STACK_EVENT");

    public static readonly EventType ProgressEvent = new("PROGRESS_EVENT");

    public static readonly EventType ValidationError = new("VALIDATION_ERROR");

    public static readonly EventType ProvisioningError = new("PROVISIONING_ERROR");

    public static readonly EventType HookInvocationError = new("HOOK_INVOCATION_ERROR");

    public TResult Match<TResult>(Func<TResult> onStackEvent,
        Func<TResult> onProgressEvent,
        Func<TResult> onValidationError,
        Func<TResult> onProvisioningError,
        Func<TResult> onHookInvocationError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StackEvent => onStackEvent(),
            _ when this == ProgressEvent => onProgressEvent(),
            _ when this == ValidationError => onValidationError(),
            _ when this == ProvisioningError => onProvisioningError(),
            _ when this == HookInvocationError => onHookInvocationError(),
            _ => otherwise(Value)
        };

    public void Match(Action onStackEvent,
        Action onProgressEvent,
        Action onValidationError,
        Action onProvisioningError,
        Action onHookInvocationError,
        Action<string> otherwise)
    {
        if (this == StackEvent) onStackEvent();
        else if (this == ProgressEvent) onProgressEvent();
        else if (this == ValidationError) onValidationError();
        else if (this == ProvisioningError) onProvisioningError();
        else if (this == HookInvocationError) onHookInvocationError();
        else otherwise(Value);
    }
}
