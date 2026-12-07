using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the StackSets that you want to get summary information about.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVariantJjftig>))]
public sealed class StatusVariantJjftig : OpenStringEnum<StatusVariantJjftig>
{
    private StatusVariantJjftig(string value) : base(value)
    {
    }

    public static readonly StatusVariantJjftig Active = new("ACTIVE");

    public static readonly StatusVariantJjftig Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDeleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
