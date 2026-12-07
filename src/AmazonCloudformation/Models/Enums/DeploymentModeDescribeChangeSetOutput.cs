using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The deployment mode specified when the change set was created. Valid value is REVERT_DRIFT. Only present for drift-aware change sets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentModeDescribeChangeSetOutput>))]
public sealed class DeploymentModeDescribeChangeSetOutput : OpenStringEnum<DeploymentModeDescribeChangeSetOutput>
{
    private DeploymentModeDescribeChangeSetOutput(string value) : base(value)
    {
    }

    public static readonly DeploymentModeDescribeChangeSetOutput RevertDrift = new("REVERT_DRIFT");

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
