using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ActionUpdateStackInstancesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "UpdateStackInstances";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or unique ID of the StackSet associated with the stack instances.
    /// </summary>
    [JsonPropertyName("StackSetName")]
    public required string StackSetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// [Self-managed permissions] The account IDs of one or more Amazon Web Services accounts in which you want to update parameter values for stack instances. The overridden parameter values will be applied to all stack instances in the specified accounts and Amazon Web Services Regions. You can specify Accounts or DeploymentTargets, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Accounts")]
    public IReadOnlyList<string>? Accounts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentTargets")]
    public DeploymentTargets? DeploymentTargets { get; init; }

    /// <summary>
    /// The names of one or more Amazon Web Services Regions in which you want to update parameter values for stack instances. The overridden parameter values will be applied to all stack instances in the specified accounts and Amazon Web Services Regions.
    /// </summary>
    [JsonPropertyName("Regions")]
    public required IReadOnlyList<string> Regions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of input parameters whose values you want to update for the specified stack instances. Any overridden parameter values will be applied to all stack instances in the specified accounts and Amazon Web Services Regions. When specifying parameters and their values, be aware of how CloudFormation sets parameter values during stack instance update operations: To override the current value for a parameter, include the parameter and specify its value. To leave an overridden parameter set to its present value, include the parameter and specify UsePreviousValue as true. (You can't specify both a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterOverrides")]
    public IReadOnlyList<Parameter>? ParameterOverrides { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationPreferences")]
    public StackSetOperationPreferences? OperationPreferences { get; init; }

    /// <summary>
    /// The unique identifier for this StackSet operation. The operation ID also functions as an idempotency token, to ensure that CloudFormation performs the StackSet operation only once, even if you retry the request multiple times. You might retry StackSet operation requests to ensure that CloudFormation successfully received them. If you don't specify an operation ID, the SDK generates one automatically.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationId")]
    public string? OperationId { get; init; }

    /// <summary>
    /// [Service-managed permissions] Specifies whether you are acting as an account administrator in the organization's management account or as a delegated administrator in a member account. By default, SELF is specified. Use SELF for StackSets with self-managed permissions. If you are signed in to the management account, specify SELF. If you are signed in to a delegated administrator account, specify DELEGATED_ADMIN. Your Amazon Web Services account must be registered as a delegated administrator in the management account. For more information, see Register a delegated administrator in the CloudFor
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CallAs")]
    public CallAsVariantLzhhnh? CallAs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionUpdateStackInstancesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && StackSetName.ValueEquals(other.StackSetName)
            && Accounts.ValueEquals(other.Accounts)
            && DeploymentTargets.ValueEquals(other.DeploymentTargets)
            && Regions.ValueEquals(other.Regions)
            && ParameterOverrides.ValueEquals(other.ParameterOverrides)
            && OperationPreferences.ValueEquals(other.OperationPreferences)
            && OperationId.ValueEquals(other.OperationId)
            && CallAs.ValueEquals(other.CallAs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(StackSetName);
        hash.AddValue(Accounts);
        hash.AddValue(DeploymentTargets);
        hash.AddValue(Regions);
        hash.AddValue(ParameterOverrides);
        hash.AddValue(OperationPreferences);
        hash.AddValue(OperationId);
        hash.AddValue(CallAs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
