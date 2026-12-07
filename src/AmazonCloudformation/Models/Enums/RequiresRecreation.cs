using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// If the Attribute value is Properties, indicates whether a change to this property causes the resource to be recreated. The value can be Never, Always, or Conditionally. To determine the conditions for a Conditionally recreation, see the update behavior for that property in the Amazon Web Services resource and property types reference in the CloudFormation User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RequiresRecreation>))]
public sealed class RequiresRecreation : OpenStringEnum<RequiresRecreation>
{
    private RequiresRecreation(string value) : base(value)
    {
    }

    public static readonly RequiresRecreation Never = new("Never");

    public static readonly RequiresRecreation Conditionally = new("Conditionally");

    public static readonly RequiresRecreation Always = new("Always");

    public TResult Match<TResult>(Func<TResult> onNever,
        Func<TResult> onConditionally,
        Func<TResult> onAlways,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Never => onNever(),
            _ when this == Conditionally => onConditionally(),
            _ when this == Always => onAlways(),
            _ => otherwise(Value)
        };

    public void Match(Action onNever, Action onConditionally, Action onAlways, Action<string> otherwise)
    {
        if (this == Never) onNever();
        else if (this == Conditionally) onConditionally();
        else if (this == Always) onAlways();
        else otherwise(Value);
    }
}
