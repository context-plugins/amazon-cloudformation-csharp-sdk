using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// For the Modify action, indicates whether CloudFormation will replace the resource by creating a new one and deleting the old one. This value depends on the value of the RequiresRecreation property in the ResourceTargetDefinition structure. For example, if the RequiresRecreation field is Always and the Evaluation field is Static, Replacement is True. If the RequiresRecreation field is Always and the Evaluation field is Dynamic, Replacement is Conditional. If you have multiple changes with different RequiresRecreation values, the Replacement value depends on the change with the most impact. A Re
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Replacement>))]
public sealed class Replacement : OpenStringEnum<Replacement>
{
    private Replacement(string value) : base(value)
    {
    }

    public static readonly Replacement True = new("True");

    public static readonly Replacement False = new("False");

    public static readonly Replacement Conditional = new("Conditional");

    public TResult Match<TResult>(Func<TResult> onTrue,
        Func<TResult> onFalse,
        Func<TResult> onConditional,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ when this == False => onFalse(),
            _ when this == Conditional => onConditional(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action onFalse, Action onConditional, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else if (this == False) onFalse();
        else if (this == Conditional) onConditional();
        else otherwise(Value);
    }
}
