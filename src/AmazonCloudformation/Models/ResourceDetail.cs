using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ResourceDetail
{
    /// <summary>
    /// The type of the resource, such as AWS::DynamoDB::Table. For the list of supported resources, see Resource type support for imports and drift detection In the CloudFormation User Guide
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// The logical id for this resource in the final generated template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogicalResourceId")]
    public string? LogicalResourceId { get; init; }

    /// <summary>
    /// A list of up to 256 key-value pairs that identifies the resource in the generated template. The key is the name of one of the primary identifiers for the resource. (Primary identifiers are specified in the primaryIdentifier list in the resource schema.) The value is the value of that primary identifier. For example, for a AWS::DynamoDB::Table resource, the primary identifiers is TableName so the key-value pair could be "TableName": "MyDDBTable". For more information, see primaryIdentifier in the CloudFormation Command Line Interface (CLI) User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public IReadOnlyDictionary<string, string>? ResourceIdentifier
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Status of the processing of a resource in a generated template. InProgress The resource processing is still in progress. Complete The resource processing is complete. Pending The resource processing is pending. Failed The resource processing has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceStatus")]
    public ResourceStatus? ResourceStatus { get; init; }

    /// <summary>
    /// The reason for the resource detail, providing more information if a failure happened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceStatusReason")]
    public string? ResourceStatusReason { get; init; }

    /// <summary>
    /// The warnings generated for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Warnings")]
    public IReadOnlyList<WarningDetail>? Warnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceType.ValueEquals(other.ResourceType)
            && LogicalResourceId.ValueEquals(other.LogicalResourceId)
            && ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && ResourceStatus.ValueEquals(other.ResourceStatus)
            && ResourceStatusReason.ValueEquals(other.ResourceStatusReason)
            && Warnings.ValueEquals(other.Warnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceType);
        hash.AddValue(LogicalResourceId);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(ResourceStatus);
        hash.AddValue(ResourceStatusReason);
        hash.AddValue(Warnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
