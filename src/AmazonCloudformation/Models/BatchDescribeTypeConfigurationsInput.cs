using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record BatchDescribeTypeConfigurationsInput
{
    /// <summary>
    /// The list of identifiers for the desired extension configurations.
    /// </summary>
    [JsonPropertyName("TypeConfigurationIdentifiers")]
    public required IReadOnlyList<TypeConfigurationIdentifier> TypeConfigurationIdentifiers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDescribeTypeConfigurationsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TypeConfigurationIdentifiers.ValueEquals(other.TypeConfigurationIdentifiers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TypeConfigurationIdentifiers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
