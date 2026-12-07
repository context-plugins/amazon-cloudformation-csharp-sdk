using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// [Service-managed permissions] Specifies whether you are acting as an account administrator in the organization's management account or as a delegated administrator in a member account. By default, SELF is specified. Use SELF for StackSets with self-managed permissions. If you are signed in to the management account, specify SELF. If you are signed in to a delegated administrator account, specify DELEGATED_ADMIN. Your Amazon Web Services account must be registered as a delegated administrator in the management account. For more information, see Register a delegated administrator in the CloudFor
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CallAsVariantLzhhnh>))]
public sealed class CallAsVariantLzhhnh : OpenStringEnum<CallAsVariantLzhhnh>
{
    private CallAsVariantLzhhnh(string value) : base(value)
    {
    }

    public static readonly CallAsVariantLzhhnh Self = new("SELF");

    public static readonly CallAsVariantLzhhnh DelegatedAdmin = new("DELEGATED_ADMIN");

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
