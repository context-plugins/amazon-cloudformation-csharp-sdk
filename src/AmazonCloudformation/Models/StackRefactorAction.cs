using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record StackRefactorAction
{
    /// <summary>
    /// The action that CloudFormation takes on the stack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Action")]
    public ActionStackRefactorAction? Action { get; init; }

    /// <summary>
    /// The type that will be evaluated in the StackRefactorAction. The following are potential Entity types: Stack Resource
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entity")]
    public Entity? Entity { get; init; }

    /// <summary>
    /// The name or unique identifier associated with the physical instance of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhysicalResourceId")]
    public string? PhysicalResourceId { get; init; }

    /// <summary>
    /// A key-value pair that identifies the target resource. The key is an identifier property (for example, BucketName for AWS::S3::Bucket resources) and the value is the actual property value (for example, MyS3Bucket).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

    /// <summary>
    /// A description to help you identify the refactor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The detection type is one of the following: Auto: CloudFormation figured out the mapping on its own. Manual: The customer provided the mapping in the ResourceMapping parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Detection")]
    public Detection? Detection { get; init; }

    /// <summary>
    /// The description of the detection type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectionReason")]
    public string? DetectionReason { get; init; }

    /// <summary>
    /// Assigns one or more tags to specified resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagResources")]
    public IReadOnlyList<Tag>? TagResources { get; init; }

    /// <summary>
    /// Removes one or more tags to specified resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UntagResources")]
    public IReadOnlyList<string>? UntagResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceMapping")]
    public ResourceMapping? ResourceMapping { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackRefactorAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Entity.ValueEquals(other.Entity)
            && PhysicalResourceId.ValueEquals(other.PhysicalResourceId)
            && ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && Description.ValueEquals(other.Description)
            && Detection.ValueEquals(other.Detection)
            && DetectionReason.ValueEquals(other.DetectionReason)
            && TagResources.ValueEquals(other.TagResources)
            && UntagResources.ValueEquals(other.UntagResources)
            && ResourceMapping.ValueEquals(other.ResourceMapping)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Entity);
        hash.AddValue(PhysicalResourceId);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(Description);
        hash.AddValue(Detection);
        hash.AddValue(DetectionReason);
        hash.AddValue(TagResources);
        hash.AddValue(UntagResources);
        hash.AddValue(ResourceMapping);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
