using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// For templates that include transforms, the stage of the template that CloudFormation returns. To get the user-submitted template, specify Original. To get the template after CloudFormation has processed all transforms, specify Processed. If the template doesn't include transforms, Original and Processed return the same template. By default, CloudFormation specifies Processed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateStage>))]
public sealed class TemplateStage : OpenStringEnum<TemplateStage>
{
    private TemplateStage(string value) : base(value)
    {
    }

    public static readonly TemplateStage Original = new("Original");

    public static readonly TemplateStage Processed = new("Processed");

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
