using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ValidateTemplateOutput
{
    /// <summary>
    /// A list of TemplateParameter structures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<TemplateParameter>? Parameters { get; init; }

    /// <summary>
    /// The description found within the template.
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
    /// A list of the transforms that are declared in the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeclaredTransforms")]
    public IReadOnlyList<string>? DeclaredTransforms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidateTemplateOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parameters.ValueEquals(other.Parameters)
            && Description.ValueEquals(other.Description)
            && Capabilities.ValueEquals(other.Capabilities)
            && CapabilitiesReason.ValueEquals(other.CapabilitiesReason)
            && DeclaredTransforms.ValueEquals(other.DeclaredTransforms)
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
        hash.AddValue(DeclaredTransforms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
