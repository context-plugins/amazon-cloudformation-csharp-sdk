using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The DeletionPolicy assigned to resources in the generated template. Supported values are: DELETE - delete all resources when the stack is deleted. RETAIN - retain all resources when the stack is deleted. For more information, see DeletionPolicy attribute in the CloudFormation User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeletionPolicy>))]
public sealed class DeletionPolicy : OpenStringEnum<DeletionPolicy>
{
    private DeletionPolicy(string value) : base(value)
    {
    }

    public static readonly DeletionPolicy Delete = new("DELETE");

    public static readonly DeletionPolicy Retain = new("RETAIN");

    public TResult Match<TResult>(Func<TResult> onDelete, Func<TResult> onRetain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Delete => onDelete(),
            _ when this == Retain => onRetain(),
            _ => otherwise(Value)
        };

    public void Match(Action onDelete, Action onRetain, Action<string> otherwise)
    {
        if (this == Delete) onDelete();
        else if (this == Retain) onRetain();
        else otherwise(Value);
    }
}
