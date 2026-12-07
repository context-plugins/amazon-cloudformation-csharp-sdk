using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The action that invoked the Hook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAwsCloudFormationOperationsApi>))]
public sealed class ActionAwsCloudFormationOperationsApi : OpenStringEnum<ActionAwsCloudFormationOperationsApi>
{
    private ActionAwsCloudFormationOperationsApi(string value) : base(value)
    {
    }

    public static readonly ActionAwsCloudFormationOperationsApi Create = new("CREATE");

    public static readonly ActionAwsCloudFormationOperationsApi Update = new("UPDATE");

    public static readonly ActionAwsCloudFormationOperationsApi Delete = new("DELETE");

    public static readonly ActionAwsCloudFormationOperationsApi Import = new("IMPORT");

    public TResult Match<TResult>(Func<TResult> onCreate,
        Func<TResult> onUpdate,
        Func<TResult> onDelete,
        Func<TResult> onImport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Create => onCreate(),
            _ when this == Update => onUpdate(),
            _ when this == Delete => onDelete(),
            _ when this == Import => onImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreate, Action onUpdate, Action onDelete, Action onImport, Action<string> otherwise)
    {
        if (this == Create) onCreate();
        else if (this == Update) onUpdate();
        else if (this == Delete) onDelete();
        else if (this == Import) onImport();
        else otherwise(Value);
    }
}
