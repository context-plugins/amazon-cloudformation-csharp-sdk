using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackSet
{
    /// <summary>
    /// The name that's associated with the StackSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackSetName")]
    public string? StackSetName { get; init; }

    /// <summary>
    /// The ID of the StackSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackSetId")]
    public string? StackSetId { get; init; }

    /// <summary>
    /// A description of the StackSet that you specify when the StackSet is created or updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The status of the StackSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsCloudFormationStackSetApi? Status { get; init; }

    /// <summary>
    /// The structure that contains the body of the template that was used to create or update the StackSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateBody")]
    public string? TemplateBody { get; init; }

    /// <summary>
    /// A list of input parameters for a StackSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<Parameter>? Parameters { get; init; }

    /// <summary>
    /// The capabilities that are allowed in the StackSet. Some StackSet templates might include resources that can affect permissions in your Amazon Web Services account—for example, by creating new Identity and Access Management (IAM) users. For more information, see Acknowledging IAM resources in CloudFormation templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capabilities")]
    public IReadOnlyList<Capability>? Capabilities { get; init; }

    /// <summary>
    /// A list of tags that specify information about the StackSet. A maximum number of 50 tags can be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the StackSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackSetARN")]
    public string? StackSetArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used to create or update the stack set. Use customized administrator roles to control which users or groups can manage specific StackSets within the same administrator account. For more information, see Prerequisites for using CloudFormation StackSets in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdministrationRoleARN")]
    public string? AdministrationRoleArn { get; init; }

    /// <summary>
    /// The name of the IAM execution role used to create or update the StackSet. Use customized execution roles to control which stack resources users and groups can include in their StackSets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleName")]
    public string? ExecutionRoleName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackSetDriftDetectionDetails")]
    public StackSetDriftDetectionDetails? StackSetDriftDetectionDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoDeployment")]
    public AutoDeployment? AutoDeployment { get; init; }

    /// <summary>
    /// Describes how the IAM roles required for StackSet operations are created. With self-managed permissions, you must create the administrator and execution roles required to deploy to target accounts. For more information, see Grant self-managed permissions. With service-managed permissions, StackSets automatically creates the IAM roles required to deploy to accounts managed by Organizations. For more information, see Activate trusted access for StackSets with Organizations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionModel")]
    public PermissionModelVariantItcvzh? PermissionModel { get; init; }

    /// <summary>
    /// [Service-managed permissions] The organization root ID or organizational unit (OU) IDs that you specified for DeploymentTargets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitIds")]
    public IReadOnlyList<string>? OrganizationalUnitIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedExecution")]
    public ManagedExecution? ManagedExecution { get; init; }

    /// <summary>
    /// Returns a list of all Amazon Web Services Regions the given StackSet has stack instances deployed in. The Amazon Web Services Regions list output is in no particular order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Regions")]
    public IReadOnlyList<string>? Regions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StackSetName.ValueEquals(other.StackSetName)
            && StackSetId.ValueEquals(other.StackSetId)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && TemplateBody.ValueEquals(other.TemplateBody)
            && Parameters.ValueEquals(other.Parameters)
            && Capabilities.ValueEquals(other.Capabilities)
            && Tags.ValueEquals(other.Tags)
            && StackSetArn.ValueEquals(other.StackSetArn)
            && AdministrationRoleArn.ValueEquals(other.AdministrationRoleArn)
            && ExecutionRoleName.ValueEquals(other.ExecutionRoleName)
            && StackSetDriftDetectionDetails.ValueEquals(other.StackSetDriftDetectionDetails)
            && AutoDeployment.ValueEquals(other.AutoDeployment)
            && PermissionModel.ValueEquals(other.PermissionModel)
            && OrganizationalUnitIds.ValueEquals(other.OrganizationalUnitIds)
            && ManagedExecution.ValueEquals(other.ManagedExecution)
            && Regions.ValueEquals(other.Regions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StackSetName);
        hash.AddValue(StackSetId);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(TemplateBody);
        hash.AddValue(Parameters);
        hash.AddValue(Capabilities);
        hash.AddValue(Tags);
        hash.AddValue(StackSetArn);
        hash.AddValue(AdministrationRoleArn);
        hash.AddValue(ExecutionRoleName);
        hash.AddValue(StackSetDriftDetectionDetails);
        hash.AddValue(AutoDeployment);
        hash.AddValue(PermissionModel);
        hash.AddValue(OrganizationalUnitIds);
        hash.AddValue(ManagedExecution);
        hash.AddValue(Regions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
