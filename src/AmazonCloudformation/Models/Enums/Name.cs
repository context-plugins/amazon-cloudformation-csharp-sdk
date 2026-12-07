using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The type of filter to apply.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name OperationResultStatus = new("OPERATION_RESULT_STATUS");

    public TResult Match<TResult>(Func<TResult> onOperationResultStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OperationResultStatus => onOperationResultStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onOperationResultStatus, Action<string> otherwise)
    {
        if (this == OperationResultStatus) onOperationResultStatus();
        else otherwise(Value);
    }
}
