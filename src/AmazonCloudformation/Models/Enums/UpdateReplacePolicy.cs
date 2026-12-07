using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The UpdateReplacePolicy assigned to resources in the generated template. Supported values are: DELETE - delete all resources when the resource is replaced during an update operation. RETAIN - retain all resources when the resource is replaced during an update operation. For more information, see UpdateReplacePolicy attribute in the CloudFormation User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateReplacePolicy>))]
public sealed class UpdateReplacePolicy : OpenStringEnum<UpdateReplacePolicy>
{
    private UpdateReplacePolicy(string value) : base(value)
    {
    }

    public static readonly UpdateReplacePolicy Delete = new("DELETE");

    public static readonly UpdateReplacePolicy Retain = new("RETAIN");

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
