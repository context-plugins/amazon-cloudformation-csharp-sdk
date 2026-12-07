using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of change set operation. To create a change set for a new stack, specify CREATE. To create a change set for an existing stack, specify UPDATE. To create a change set for an import operation, specify IMPORT. If you create a change set for a new stack, CloudFormation creates a stack with a unique stack ID, but no template or resources. The stack will be in the REVIEW_IN_PROGRESS state until you execute the change set. By default, CloudFormation specifies UPDATE. You can't use the UPDATE type to create a change set for a new stack or the CREATE type to create a change set for an existing
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeSetType>))]
public sealed class ChangeSetType : OpenStringEnum<ChangeSetType>
{
    private ChangeSetType(string value) : base(value)
    {
    }

    public static readonly ChangeSetType Create = new("CREATE");

    public static readonly ChangeSetType Update = new("UPDATE");

    public static readonly ChangeSetType Import = new("IMPORT");

    public TResult Match<TResult>(Func<TResult> onCreate,
        Func<TResult> onUpdate,
        Func<TResult> onImport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Create => onCreate(),
            _ when this == Update => onUpdate(),
            _ when this == Import => onImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreate, Action onUpdate, Action onImport, Action<string> otherwise)
    {
        if (this == Create) onCreate();
        else if (this == Update) onUpdate();
        else if (this == Import) onImport();
        else otherwise(Value);
    }
}
