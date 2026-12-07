using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record StackSetAutoDeploymentTargetSummary
{
    /// <summary>
    /// The organization root ID or organizational unit (OU) IDs where the StackSet is targeted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitId")]
    public string? OrganizationalUnitId { get; init; }

    /// <summary>
    /// The list of Regions targeted for this organization or OU.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Regions")]
    public IReadOnlyList<string>? Regions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StackSetAutoDeploymentTargetSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganizationalUnitId.ValueEquals(other.OrganizationalUnitId)
            && Regions.ValueEquals(other.Regions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganizationalUnitId);
        hash.AddValue(Regions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
