using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the signal, which is either success or failure. A failure signal causes CloudFormation to immediately fail the stack creation or update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSuccess>))]
public sealed class StatusSuccess : OpenStringEnum<StatusSuccess>
{
    private StatusSuccess(string value) : base(value)
    {
    }

    public static readonly StatusSuccess Success = new("SUCCESS");

    public static readonly StatusSuccess Failure = new("FAILURE");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onFailure, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failure => onFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onFailure, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failure) onFailure();
        else otherwise(Value);
    }
}
