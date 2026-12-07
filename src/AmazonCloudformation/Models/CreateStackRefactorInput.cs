using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record CreateStackRefactorInput
{
    /// <summary>
    /// A description to help you identify the stack refactor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Determines if a new stack is created with the refactor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableStackCreation")]
    public bool? EnableStackCreation { get; init; }

    /// <summary>
    /// The mappings for the stack resource Source and stack resource Destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceMappings")]
    public IReadOnlyList<ResourceMappingAwsCloudFormationStackRefactorApi>? ResourceMappings { get; init; }

    /// <summary>
    /// The stacks being refactored.
    /// </summary>
    [JsonPropertyName("StackDefinitions")]
    public required IReadOnlyList<StackDefinition> StackDefinitions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateStackRefactorInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && EnableStackCreation.ValueEquals(other.EnableStackCreation)
            && ResourceMappings.ValueEquals(other.ResourceMappings)
            && StackDefinitions.ValueEquals(other.StackDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(EnableStackCreation);
        hash.AddValue(ResourceMappings);
        hash.AddValue(StackDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
