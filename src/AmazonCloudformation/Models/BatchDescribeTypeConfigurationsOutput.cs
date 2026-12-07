using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record BatchDescribeTypeConfigurationsOutput
{
    /// <summary>
    /// A list of information concerning any errors generated during the setting of the specified configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Errors")]
    public IReadOnlyList<BatchDescribeTypeConfigurationsError>? Errors { get; init; }

    /// <summary>
    /// A list of any of the specified extension configurations that CloudFormation could not process for any reason.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedTypeConfigurations")]
    public IReadOnlyList<TypeConfigurationIdentifier>? UnprocessedTypeConfigurations { get; init; }

    /// <summary>
    /// A list of any of the specified extension configurations from the CloudFormation registry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeConfigurations")]
    public IReadOnlyList<TypeConfigurationDetails>? TypeConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDescribeTypeConfigurationsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Errors.ValueEquals(other.Errors)
            && UnprocessedTypeConfigurations.ValueEquals(other.UnprocessedTypeConfigurations)
            && TypeConfigurations.ValueEquals(other.TypeConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Errors);
        hash.AddValue(UnprocessedTypeConfigurations);
        hash.AddValue(TypeConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
