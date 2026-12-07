using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Indicates the source of the before value. Valid values: ACTUAL_STATE – The before value represents current actual state. PREVIOUS_DEPLOYMENT_STATE – The before value represents the previous CloudFormation deployment state. Only present for drift-aware change sets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BeforeValueFrom>))]
public sealed class BeforeValueFrom : OpenStringEnum<BeforeValueFrom>
{
    private BeforeValueFrom(string value) : base(value)
    {
    }

    public static readonly BeforeValueFrom PreviousDeploymentState = new("PREVIOUS_DEPLOYMENT_STATE");

    public static readonly BeforeValueFrom ActualState = new("ACTUAL_STATE");

    public TResult Match<TResult>(Func<TResult> onPreviousDeploymentState,
        Func<TResult> onActualState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreviousDeploymentState => onPreviousDeploymentState(),
            _ when this == ActualState => onActualState(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreviousDeploymentState, Action onActualState, Action<string> otherwise)
    {
        if (this == PreviousDeploymentState) onPreviousDeploymentState();
        else if (this == ActualState) onActualState();
        else otherwise(Value);
    }
}
