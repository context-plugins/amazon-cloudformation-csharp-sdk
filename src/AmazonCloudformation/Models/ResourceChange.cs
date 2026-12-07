using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ResourceChange
{
    /// <summary>
    /// The action that will be taken on the physical resource when the change set is executed. Delete The resource will be deleted. Retain The resource will be retained. Snapshot The resource will have a snapshot taken. ReplaceAndDelete The resource will be replaced and then deleted. ReplaceAndRetain The resource will be replaced and then retained. ReplaceAndSnapshot The resource will be replaced and then have a snapshot taken.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyAction")]
    public PolicyAction? PolicyAction { get; init; }

    /// <summary>
    /// The action that CloudFormation takes on the resource, such as Add (adds a new resource), Modify (changes a resource), Remove (deletes a resource), Import (imports a resource), Dynamic (exact action for the resource can't be determined), or SyncWithActual (resource will not be changed, only CloudFormation metadata will change).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionEnum? Action { get; init; }

    /// <summary>
    /// The resource's logical ID, which is defined in the stack's template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogicalResourceId")]
    public string? LogicalResourceId { get; init; }

    /// <summary>
    /// The resource's physical ID (resource name). Resources that you are adding don't have physical IDs because they haven't been created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhysicalResourceId")]
    public string? PhysicalResourceId { get; init; }

    /// <summary>
    /// The type of CloudFormation resource, such as AWS::S3::Bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// For the Modify action, indicates whether CloudFormation will replace the resource by creating a new one and deleting the old one. This value depends on the value of the RequiresRecreation property in the ResourceTargetDefinition structure. For example, if the RequiresRecreation field is Always and the Evaluation field is Static, Replacement is True. If the RequiresRecreation field is Always and the Evaluation field is Dynamic, Replacement is Conditional. If you have multiple changes with different RequiresRecreation values, the Replacement value depends on the change with the most impact. A Re
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Replacement")]
    public Replacement? Replacement { get; init; }

    /// <summary>
    /// For the Modify action, indicates which resource attribute is triggering this update, such as a change in the resource attribute's Metadata, Properties, or Tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public IReadOnlyList<Scope>? Scope { get; init; }

    /// <summary>
    /// The drift status of the resource. Valid values: IN_SYNC – The resource matches its template definition. MODIFIED – Resource properties were modified outside CloudFormation. DELETED – The resource was deleted outside CloudFormation. NOT_CHECKED – CloudFormation doesn’t currently return this value. UNKNOWN – Drift status could not be determined. UNSUPPORTED – Resource type does not support actual state comparison. Only present for drift-aware change sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDriftStatus")]
    public ResourceDriftStatus? ResourceDriftStatus { get; init; }

    /// <summary>
    /// List of resource attributes for which drift was ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDriftIgnoredAttributes")]
    public IReadOnlyList<ResourceDriftIgnoredAttribute>? ResourceDriftIgnoredAttributes { get; init; }

    /// <summary>
    /// For the Modify action, a list of ResourceChangeDetail structures that describes the changes that CloudFormation will make to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Details")]
    public IReadOnlyList<ResourceChangeDetail>? Details { get; init; }

    /// <summary>
    /// The change set ID of the nested change set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeSetId")]
    public string? ChangeSetId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModuleInfo")]
    public ModuleInfo? ModuleInfo { get; init; }

    /// <summary>
    /// An encoded JSON string that contains the context of the resource before the change is executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BeforeContext")]
    public string? BeforeContext { get; init; }

    /// <summary>
    /// An encoded JSON string that contains the context of the resource after the change is executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AfterContext")]
    public string? AfterContext { get; init; }

    /// <summary>
    /// Information about the resource's state from the previous CloudFormation deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousDeploymentContext")]
    public string? PreviousDeploymentContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceChange? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyAction.ValueEquals(other.PolicyAction)
            && Action.ValueEquals(other.Action)
            && LogicalResourceId.ValueEquals(other.LogicalResourceId)
            && PhysicalResourceId.ValueEquals(other.PhysicalResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && Replacement.ValueEquals(other.Replacement)
            && Scope.ValueEquals(other.Scope)
            && ResourceDriftStatus.ValueEquals(other.ResourceDriftStatus)
            && ResourceDriftIgnoredAttributes.ValueEquals(other.ResourceDriftIgnoredAttributes)
            && Details.ValueEquals(other.Details)
            && ChangeSetId.ValueEquals(other.ChangeSetId)
            && ModuleInfo.ValueEquals(other.ModuleInfo)
            && BeforeContext.ValueEquals(other.BeforeContext)
            && AfterContext.ValueEquals(other.AfterContext)
            && PreviousDeploymentContext.ValueEquals(other.PreviousDeploymentContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyAction);
        hash.AddValue(Action);
        hash.AddValue(LogicalResourceId);
        hash.AddValue(PhysicalResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(Replacement);
        hash.AddValue(Scope);
        hash.AddValue(ResourceDriftStatus);
        hash.AddValue(ResourceDriftIgnoredAttributes);
        hash.AddValue(Details);
        hash.AddValue(ChangeSetId);
        hash.AddValue(ModuleInfo);
        hash.AddValue(BeforeContext);
        hash.AddValue(AfterContext);
        hash.AddValue(PreviousDeploymentContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
