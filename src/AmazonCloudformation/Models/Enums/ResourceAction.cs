using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Specifies the action of the resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceAction>))]
public sealed class ResourceAction : OpenStringEnum<ResourceAction>
{
    private ResourceAction(string value) : base(value)
    {
    }

    public static readonly ResourceAction Add = new("Add");

    public static readonly ResourceAction Modify = new("Modify");

    public static readonly ResourceAction Remove = new("Remove");

    public static readonly ResourceAction Import = new("Import");

    public static readonly ResourceAction Dynamic = new("Dynamic");

    public static readonly ResourceAction SyncWithActual = new("SyncWithActual");

    public TResult Match<TResult>(Func<TResult> onAdd,
        Func<TResult> onModify,
        Func<TResult> onRemove,
        Func<TResult> onImport,
        Func<TResult> onDynamic,
        Func<TResult> onSyncWithActual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Modify => onModify(),
            _ when this == Remove => onRemove(),
            _ when this == Import => onImport(),
            _ when this == Dynamic => onDynamic(),
            _ when this == SyncWithActual => onSyncWithActual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd,
        Action onModify,
        Action onRemove,
        Action onImport,
        Action onDynamic,
        Action onSyncWithActual,
        Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Modify) onModify();
        else if (this == Remove) onRemove();
        else if (this == Import) onImport();
        else if (this == Dynamic) onDynamic();
        else if (this == SyncWithActual) onSyncWithActual();
        else otherwise(Value);
    }
}
