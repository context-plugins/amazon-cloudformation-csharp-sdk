using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Determines how CloudFormation handles configuration drift during deployment. REVERT_DRIFT – Creates a drift-aware change set that brings actual resource states in line with template definitions. Provides a three-way comparison between actual state, previous deployment state, and desired state. For more information, see Using drift-aware change sets in the CloudFormation User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentMode>))]
public sealed class DeploymentMode : OpenStringEnum<DeploymentMode>
{
    private DeploymentMode(string value) : base(value)
    {
    }

    public static readonly DeploymentMode RevertDrift = new("REVERT_DRIFT");

    public TResult Match<TResult>(Func<TResult> onRevertDrift, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RevertDrift => onRevertDrift(),
            _ => otherwise(Value)
        };

    public void Match(Action onRevertDrift, Action<string> otherwise)
    {
        if (this == RevertDrift) onRevertDrift();
        else otherwise(Value);
    }
}
