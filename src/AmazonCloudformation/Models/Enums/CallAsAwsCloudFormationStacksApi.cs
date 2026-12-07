using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// By default, SELF is specified. Use SELF for StackSets with self-managed permissions. If you are signed in to the management account, specify SELF. For service managed StackSets, specify DELEGATED_ADMIN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CallAsAwsCloudFormationStacksApi>))]
public sealed class CallAsAwsCloudFormationStacksApi : OpenStringEnum<CallAsAwsCloudFormationStacksApi>
{
    private CallAsAwsCloudFormationStacksApi(string value) : base(value)
    {
    }

    public static readonly CallAsAwsCloudFormationStacksApi Self = new("SELF");

    public static readonly CallAsAwsCloudFormationStacksApi DelegatedAdmin = new("DELEGATED_ADMIN");

    public TResult Match<TResult>(Func<TResult> onSelf,
        Func<TResult> onDelegatedAdmin,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Self => onSelf(),
            _ when this == DelegatedAdmin => onDelegatedAdmin(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelf, Action onDelegatedAdmin, Action<string> otherwise)
    {
        if (this == Self) onSelf();
        else if (this == DelegatedAdmin) onDelegatedAdmin();
        else otherwise(Value);
    }
}
