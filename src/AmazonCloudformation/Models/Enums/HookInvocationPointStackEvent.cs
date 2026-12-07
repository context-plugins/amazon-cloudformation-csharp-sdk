using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The specific point in the provisioning process where the Hook is invoked.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HookInvocationPointStackEvent>))]
public sealed class HookInvocationPointStackEvent : OpenStringEnum<HookInvocationPointStackEvent>
{
    private HookInvocationPointStackEvent(string value) : base(value)
    {
    }

    public static readonly HookInvocationPointStackEvent PreProvision = new("PRE_PROVISION");

    public TResult Match<TResult>(Func<TResult> onPreProvision, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreProvision => onPreProvision(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreProvision, Action<string> otherwise)
    {
        if (this == PreProvision) onPreProvision();
        else otherwise(Value);
    }
}
