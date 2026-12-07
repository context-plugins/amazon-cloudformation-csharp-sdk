using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of change to be made to the property if the change is executed. Add The item will be added. Remove The item will be removed. Modify The item will be modified. SyncWithActual The drift status of this item will be reset but the item will not be modified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeChangeType>))]
public sealed class AttributeChangeType : OpenStringEnum<AttributeChangeType>
{
    private AttributeChangeType(string value) : base(value)
    {
    }

    public static readonly AttributeChangeType Add = new("Add");

    public static readonly AttributeChangeType Remove = new("Remove");

    public static readonly AttributeChangeType Modify = new("Modify");

    public static readonly AttributeChangeType SyncWithActual = new("SyncWithActual");

    public TResult Match<TResult>(Func<TResult> onAdd,
        Func<TResult> onRemove,
        Func<TResult> onModify,
        Func<TResult> onSyncWithActual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Remove => onRemove(),
            _ when this == Modify => onModify(),
            _ when this == SyncWithActual => onSyncWithActual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd, Action onRemove, Action onModify, Action onSyncWithActual, Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Remove) onRemove();
        else if (this == Modify) onModify();
        else if (this == SyncWithActual) onSyncWithActual();
        else otherwise(Value);
    }
}
