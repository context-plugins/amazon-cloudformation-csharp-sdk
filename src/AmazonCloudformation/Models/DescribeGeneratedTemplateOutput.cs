using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DescribeGeneratedTemplateOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the generated template. The format is arn:${Partition}:cloudformation:${Region}:${Account}:generatedtemplate/${Id}. For example, arn:aws:cloudformation:us-east-1:123456789012:generatedtemplate/2e8465c1-9a80-43ea-a3a3-4f2d692fe6dc .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeneratedTemplateId")]
    public string? GeneratedTemplateId { get; init; }

    /// <summary>
    /// The name of the generated template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GeneratedTemplateName")]
    public string? GeneratedTemplateName { get; init; }

    /// <summary>
    /// A list of objects describing the details of the resources in the template generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<ResourceDetail>? Resources { get; init; }

    /// <summary>
    /// The status of the template generation. Supported values are: CreatePending - the creation of the template is pending. CreateInProgress - the creation of the template is in progress. DeletePending - the deletion of the template is pending. DeleteInProgress - the deletion of the template is in progress. UpdatePending - the update of the template is pending. UpdateInProgress - the update of the template is in progress. Failed - the template operation failed. Complete - the template operation is complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsCloudFormationGeneratedTemplateApi? Status { get; init; }

    /// <summary>
    /// The reason for the current template generation status. This will provide more details if a failure happened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The time the generated template was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The time the generated template was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTime")]
    public DateTimeOffset? LastUpdatedTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Progress")]
    public TemplateProgress? Progress { get; init; }

    /// <summary>
    /// The stack ARN of the base stack if a base stack was provided when generating the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackId")]
    public string? StackId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateConfiguration")]
    public TemplateConfiguration? TemplateConfiguration { get; init; }

    /// <summary>
    /// The number of warnings generated for this template. The warnings are found in the details of each of the resources in the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalWarnings")]
    public int? TotalWarnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeGeneratedTemplateOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GeneratedTemplateId.ValueEquals(other.GeneratedTemplateId)
            && GeneratedTemplateName.ValueEquals(other.GeneratedTemplateName)
            && Resources.ValueEquals(other.Resources)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && Progress.ValueEquals(other.Progress)
            && StackId.ValueEquals(other.StackId)
            && TemplateConfiguration.ValueEquals(other.TemplateConfiguration)
            && TotalWarnings.ValueEquals(other.TotalWarnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GeneratedTemplateId);
        hash.AddValue(GeneratedTemplateName);
        hash.AddValue(Resources);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(CreationTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(Progress);
        hash.AddValue(StackId);
        hash.AddValue(TemplateConfiguration);
        hash.AddValue(TotalWarnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
