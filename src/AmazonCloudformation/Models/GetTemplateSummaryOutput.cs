using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record GetTemplateSummaryOutput
{
    /// <summary>
    /// A list of parameter declarations that describe various properties for each parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<ParameterDeclaration>? Parameters { get; init; }

    /// <summary>
    /// The value that's defined in the Description property of the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The capabilities found within the template. If your template contains IAM resources, you must specify the CAPABILITY_IAM or CAPABILITY_NAMED_IAM value for this parameter when you use the CreateStack or UpdateStack actions with your template; otherwise, those actions return an InsufficientCapabilities error. For more information, see Acknowledging IAM resources in CloudFormation templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capabilities")]
    public IReadOnlyList<Capability>? Capabilities { get; init; }

    /// <summary>
    /// The list of resources that generated the values in the Capabilities response element.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapabilitiesReason")]
    public string? CapabilitiesReason { get; init; }

    /// <summary>
    /// A list of all the template resource types that are defined in the template, such as AWS::EC2::Instance, AWS::Dynamo::Table, and Custom::MyCustomInstance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<string>? ResourceTypes { get; init; }

    /// <summary>
    /// The Amazon Web Services template format version, which identifies the capabilities of the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    /// <summary>
    /// The value that's defined for the Metadata property of the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata")]
    public string? Metadata { get; init; }

    /// <summary>
    /// A list of the transforms that are declared in the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeclaredTransforms")]
    public IReadOnlyList<string>? DeclaredTransforms { get; init; }

    /// <summary>
    /// A list of resource identifier summaries that describe the target resources of an import operation and the properties you can provide during the import to identify the target resources. For example, BucketName is a possible identifier property for an AWS::S3::Bucket resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifierSummaries")]
    public IReadOnlyList<ResourceIdentifierSummary>? ResourceIdentifierSummaries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Warnings")]
    public Warnings? Warnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetTemplateSummaryOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parameters.ValueEquals(other.Parameters)
            && Description.ValueEquals(other.Description)
            && Capabilities.ValueEquals(other.Capabilities)
            && CapabilitiesReason.ValueEquals(other.CapabilitiesReason)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && Version.ValueEquals(other.Version)
            && Metadata.ValueEquals(other.Metadata)
            && DeclaredTransforms.ValueEquals(other.DeclaredTransforms)
            && ResourceIdentifierSummaries.ValueEquals(other.ResourceIdentifierSummaries)
            && Warnings.ValueEquals(other.Warnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parameters);
        hash.AddValue(Description);
        hash.AddValue(Capabilities);
        hash.AddValue(CapabilitiesReason);
        hash.AddValue(ResourceTypes);
        hash.AddValue(Version);
        hash.AddValue(Metadata);
        hash.AddValue(DeclaredTransforms);
        hash.AddValue(ResourceIdentifierSummaries);
        hash.AddValue(Warnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
