using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// For resource types, the provisioning behavior of the resource type. CloudFormation determines the provisioning type during registration, based on the types of handlers in the schema handler package submitted. Valid values include: FULLY_MUTABLE: The resource type includes an update handler to process updates to the type during stack update operations. IMMUTABLE: The resource type doesn't include an update handler, so the type can't be updated and must instead be replaced during stack update operations. NON_PROVISIONABLE: The resource type doesn't include create, read, and delete handlers, and
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProvisioningTypeVariantKjntbb>))]
public sealed class ProvisioningTypeVariantKjntbb : OpenStringEnum<ProvisioningTypeVariantKjntbb>
{
    private ProvisioningTypeVariantKjntbb(string value) : base(value)
    {
    }

    public static readonly ProvisioningTypeVariantKjntbb NonProvisionable = new("NON_PROVISIONABLE");

    public static readonly ProvisioningTypeVariantKjntbb Immutable = new("IMMUTABLE");

    public static readonly ProvisioningTypeVariantKjntbb FullyMutable = new("FULLY_MUTABLE");

    public TResult Match<TResult>(Func<TResult> onNonProvisionable,
        Func<TResult> onImmutable,
        Func<TResult> onFullyMutable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NonProvisionable => onNonProvisionable(),
            _ when this == Immutable => onImmutable(),
            _ when this == FullyMutable => onFullyMutable(),
            _ => otherwise(Value)
        };

    public void Match(Action onNonProvisionable, Action onImmutable, Action onFullyMutable, Action<string> otherwise)
    {
        if (this == NonProvisionable) onNonProvisionable();
        else if (this == Immutable) onImmutable();
        else if (this == FullyMutable) onFullyMutable();
        else otherwise(Value);
    }
}
