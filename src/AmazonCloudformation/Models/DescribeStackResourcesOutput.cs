using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record DescribeStackResourcesOutput
{
    /// <summary>
    /// A list of StackResource structures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackResources")]
    public IReadOnlyList<StackResource>? StackResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeStackResourcesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StackResources.ValueEquals(other.StackResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StackResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
