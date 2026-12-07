using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Reason why drift was ignored for the attribute, can have 3 possible values: WRITE_ONLY_PROPERTY – Property is not included in read response for the resource’s live state. MANAGED_BY_AWS – Property is managed by an Amazon Web Services service and is expected to be dynamically modified. SENSITIVE_PROPERTY – Property has a sensitive value, such as an Amazon Web Services Secrets Manager value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason ManagedByAws = new("MANAGED_BY_AWS");

    public static readonly Reason WriteOnlyProperty = new("WRITE_ONLY_PROPERTY");

    public static readonly Reason SensitiveProperty = new("SENSITIVE_PROPERTY");

    public TResult Match<TResult>(Func<TResult> onManagedByAws,
        Func<TResult> onWriteOnlyProperty,
        Func<TResult> onSensitiveProperty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ManagedByAws => onManagedByAws(),
            _ when this == WriteOnlyProperty => onWriteOnlyProperty(),
            _ when this == SensitiveProperty => onSensitiveProperty(),
            _ => otherwise(Value)
        };

    public void Match(Action onManagedByAws,
        Action onWriteOnlyProperty,
        Action onSensitiveProperty,
        Action<string> otherwise)
    {
        if (this == ManagedByAws) onManagedByAws();
        else if (this == WriteOnlyProperty) onWriteOnlyProperty();
        else if (this == SensitiveProperty) onSensitiveProperty();
        else otherwise(Value);
    }
}
