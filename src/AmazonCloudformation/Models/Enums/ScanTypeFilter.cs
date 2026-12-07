using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The scan type that you want to get summary information about. The default is FULL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanTypeFilter>))]
public sealed class ScanTypeFilter : OpenStringEnum<ScanTypeFilter>
{
    private ScanTypeFilter(string value) : base(value)
    {
    }

    public static readonly ScanTypeFilter Full = new("FULL");

    public static readonly ScanTypeFilter Partial = new("PARTIAL");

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
