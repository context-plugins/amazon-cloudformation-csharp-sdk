using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The action that CloudFormation takes on the resource, such as Add (adds a new resource), Modify (changes a resource), Remove (deletes a resource), Import (imports a resource), Dynamic (exact action for the resource can't be determined), or SyncWithActual (resource will not be changed, only CloudFormation metadata will change).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Add = new("Add");

    public static readonly ActionEnum Modify = new("Modify");

    public static readonly ActionEnum Remove = new("Remove");

    public static readonly ActionEnum Import = new("Import");

    public static readonly ActionEnum Dynamic = new("Dynamic");

    public static readonly ActionEnum SyncWithActual = new("SyncWithActual");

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
