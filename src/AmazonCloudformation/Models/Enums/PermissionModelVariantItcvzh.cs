using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Describes how the IAM roles required for StackSet operations are created. With self-managed permissions, you must create the administrator and execution roles required to deploy to target accounts. For more information, see Grant self-managed permissions. With service-managed permissions, StackSets automatically creates the IAM roles required to deploy to accounts managed by Organizations. For more information, see Activate trusted access for StackSets with Organizations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PermissionModelVariantItcvzh>))]
public sealed class PermissionModelVariantItcvzh : OpenStringEnum<PermissionModelVariantItcvzh>
{
    private PermissionModelVariantItcvzh(string value) : base(value)
    {
    }

    public static readonly PermissionModelVariantItcvzh ServiceManaged = new("SERVICE_MANAGED");

    public static readonly PermissionModelVariantItcvzh SelfManaged = new("SELF_MANAGED");

    public TResult Match<TResult>(Func<TResult> onServiceManaged,
        Func<TResult> onSelfManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceManaged => onServiceManaged(),
            _ when this == SelfManaged => onSelfManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceManaged, Action onSelfManaged, Action<string> otherwise)
    {
        if (this == ServiceManaged) onServiceManaged();
        else if (this == SelfManaged) onSelfManaged();
        else otherwise(Value);
    }
}
