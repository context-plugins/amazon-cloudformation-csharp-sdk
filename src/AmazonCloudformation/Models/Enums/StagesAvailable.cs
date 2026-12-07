using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StagesAvailable>))]
public sealed class StagesAvailable : OpenStringEnum<StagesAvailable>
{
    private StagesAvailable(string value) : base(value)
    {
    }

    public static readonly StagesAvailable Original = new("Original");

    public static readonly StagesAvailable Processed = new("Processed");

    public TResult Match<TResult>(Func<TResult> onOriginal,
        Func<TResult> onProcessed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Original => onOriginal(),
            _ when this == Processed => onProcessed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOriginal, Action onProcessed, Action<string> otherwise)
    {
        if (this == Original) onOriginal();
        else if (this == Processed) onProcessed();
        else otherwise(Value);
    }
}
