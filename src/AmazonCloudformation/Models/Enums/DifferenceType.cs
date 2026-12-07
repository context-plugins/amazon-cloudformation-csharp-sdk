using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of property difference. ADD: A value has been added to a resource property that's an array or list data type. REMOVE: The property has been removed from the current resource configuration. NOT_EQUAL: The current property value differs from its expected value (as defined in the stack template and any values specified as template parameters).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DifferenceType>))]
public sealed class DifferenceType : OpenStringEnum<DifferenceType>
{
    private DifferenceType(string value) : base(value)
    {
    }

    public static readonly DifferenceType Add = new("ADD");

    public static readonly DifferenceType Remove = new("REMOVE");

    public static readonly DifferenceType NotEqual = new("NOT_EQUAL");

    public TResult Match<TResult>(Func<TResult> onAdd,
        Func<TResult> onRemove,
        Func<TResult> onNotEqual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Remove => onRemove(),
            _ when this == NotEqual => onNotEqual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd, Action onRemove, Action onNotEqual, Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Remove) onRemove();
        else if (this == NotEqual) onNotEqual();
        else otherwise(Value);
    }
}
