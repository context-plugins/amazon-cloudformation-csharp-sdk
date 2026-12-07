using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The group to which the CausingEntity value belongs. There are five entity groups: ResourceReference entities are Ref intrinsic functions that refer to resources in the template, such as { "Ref" : "MyEC2InstanceResource" }. ParameterReference entities are Ref intrinsic functions that get template parameter values, such as { "Ref" : "MyPasswordParameter" }. ResourceAttribute entities are Fn::GetAtt intrinsic functions that get resource attribute values, such as { "Fn::GetAtt" : [ "MyEC2InstanceResource", "PublicDnsName" ] }. DirectModification entities are changes that are made directly to the t
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeSource>))]
public sealed class ChangeSource : OpenStringEnum<ChangeSource>
{
    private ChangeSource(string value) : base(value)
    {
    }

    public static readonly ChangeSource ResourceReference = new("ResourceReference");

    public static readonly ChangeSource ParameterReference = new("ParameterReference");

    public static readonly ChangeSource ResourceAttribute = new("ResourceAttribute");

    public static readonly ChangeSource DirectModification = new("DirectModification");

    public static readonly ChangeSource Automatic = new("Automatic");

    public static readonly ChangeSource NoModification = new("NoModification");

    public TResult Match<TResult>(Func<TResult> onResourceReference,
        Func<TResult> onParameterReference,
        Func<TResult> onResourceAttribute,
        Func<TResult> onDirectModification,
        Func<TResult> onAutomatic,
        Func<TResult> onNoModification,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceReference => onResourceReference(),
            _ when this == ParameterReference => onParameterReference(),
            _ when this == ResourceAttribute => onResourceAttribute(),
            _ when this == DirectModification => onDirectModification(),
            _ when this == Automatic => onAutomatic(),
            _ when this == NoModification => onNoModification(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceReference,
        Action onParameterReference,
        Action onResourceAttribute,
        Action onDirectModification,
        Action onAutomatic,
        Action onNoModification,
        Action<string> otherwise)
    {
        if (this == ResourceReference) onResourceReference();
        else if (this == ParameterReference) onParameterReference();
        else if (this == ResourceAttribute) onResourceAttribute();
        else if (this == DirectModification) onDirectModification();
        else if (this == Automatic) onAutomatic();
        else if (this == NoModification) onNoModification();
        else otherwise(Value);
    }
}
