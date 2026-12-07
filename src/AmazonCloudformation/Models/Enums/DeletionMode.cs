using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Specifies the deletion mode for the stack. Possible values are: STANDARD - Use the standard behavior. Specifying this value is the same as not specifying this parameter. FORCE_DELETE_STACK - Delete the stack if it's stuck in a DELETE_FAILED state due to resource deletion failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeletionMode>))]
public sealed class DeletionMode : OpenStringEnum<DeletionMode>
{
    private DeletionMode(string value) : base(value)
    {
    }

    public static readonly DeletionMode Standard = new("STANDARD");

    public static readonly DeletionMode ForceDeleteStack = new("FORCE_DELETE_STACK");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onForceDeleteStack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == ForceDeleteStack => onForceDeleteStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onForceDeleteStack, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == ForceDeleteStack) onForceDeleteStack();
        else otherwise(Value);
    }
}
