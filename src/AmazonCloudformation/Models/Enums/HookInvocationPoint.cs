using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The point in the operation lifecycle when the Hook was invoked.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HookInvocationPoint>))]
public sealed class HookInvocationPoint : OpenStringEnum<HookInvocationPoint>
{
    private HookInvocationPoint(string value) : base(value)
    {
    }

    public static readonly HookInvocationPoint PreProvision = new("PRE_PROVISION");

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
