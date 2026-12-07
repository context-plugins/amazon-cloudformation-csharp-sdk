using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The scan type that has been completed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanType>))]
public sealed class ScanType : OpenStringEnum<ScanType>
{
    private ScanType(string value) : base(value)
    {
    }

    public static readonly ScanType Full = new("FULL");

    public static readonly ScanType Partial = new("PARTIAL");

    public TResult Match<TResult>(Func<TResult> onFull, Func<TResult> onPartial, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Full => onFull(),
            _ when this == Partial => onPartial(),
            _ => otherwise(Value)
        };

    public void Match(Action onFull, Action onPartial, Action<string> otherwise)
    {
        if (this == Full) onFull();
        else if (this == Partial) onPartial();
        else otherwise(Value);
    }
}
