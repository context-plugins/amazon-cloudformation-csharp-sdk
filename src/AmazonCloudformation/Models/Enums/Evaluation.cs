using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Indicates whether CloudFormation can determine the target value, and whether the target value will change before you execute a change set. For Static evaluations, CloudFormation can determine that the target value will change, and its value. For example, if you directly modify the InstanceType property of an EC2 instance, CloudFormation knows that this property value will change, and its value, so this is a Static evaluation. For Dynamic evaluations, can't determine the target value because it depends on the result of an intrinsic function, such as a Ref or Fn::GetAtt intrinsic function, when
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Evaluation>))]
public sealed class Evaluation : OpenStringEnum<Evaluation>
{
    private Evaluation(string value) : base(value)
    {
    }

    public static readonly Evaluation Static = new("Static");

    public static readonly Evaluation Dynamic = new("Dynamic");

    public TResult Match<TResult>(Func<TResult> onStatic, Func<TResult> onDynamic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ when this == Dynamic => onDynamic(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action onDynamic, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else if (this == Dynamic) onDynamic();
        else otherwise(Value);
    }
}
