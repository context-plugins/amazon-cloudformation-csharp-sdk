using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Indicates the source of the after value. Valid value: TEMPLATE – The after value comes from the new template. Only present for drift-aware change sets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AfterValueFrom>))]
public sealed class AfterValueFrom : OpenStringEnum<AfterValueFrom>
{
    private AfterValueFrom(string value) : base(value)
    {
    }

    public static readonly AfterValueFrom Template = new("TEMPLATE");

    public TResult Match<TResult>(Func<TResult> onTemplate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Template => onTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onTemplate, Action<string> otherwise)
    {
        if (this == Template) onTemplate();
        else otherwise(Value);
    }
}
