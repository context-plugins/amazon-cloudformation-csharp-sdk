using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionUpdateGeneratedTemplateRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "UpdateGeneratedTemplate";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or Amazon Resource Name (ARN) of a generated template.
    /// </summary>
    [JsonPropertyName("GeneratedTemplateName")]
    public required string GeneratedTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional new name to assign to the generated template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewGeneratedTemplateName")]
    public string? NewGeneratedTemplateName { get; init; }

    /// <summary>
    /// An optional list of resources to be added to the generated template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddResources")]
    public IReadOnlyList<ResourceDefinition>? AddResources { get; init; }

    /// <summary>
    /// A list of logical ids for resources to remove from the generated template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveResources")]
    public IReadOnlyList<string>? RemoveResources { get; init; }

    /// <summary>
    /// If true, update the resource properties in the generated template with their current live state. This feature is useful when the resource properties in your generated a template does not reflect the live state of the resource properties. This happens when a user update the resource properties after generating a template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshAllResources")]
    public bool? RefreshAllResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateConfiguration")]
    public TemplateConfiguration? TemplateConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionUpdateGeneratedTemplateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && GeneratedTemplateName.ValueEquals(other.GeneratedTemplateName)
            && NewGeneratedTemplateName.ValueEquals(other.NewGeneratedTemplateName)
            && AddResources.ValueEquals(other.AddResources)
            && RemoveResources.ValueEquals(other.RemoveResources)
            && RefreshAllResources.ValueEquals(other.RefreshAllResources)
            && TemplateConfiguration.ValueEquals(other.TemplateConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(GeneratedTemplateName);
        hash.AddValue(NewGeneratedTemplateName);
        hash.AddValue(AddResources);
        hash.AddValue(RemoveResources);
        hash.AddValue(RefreshAllResources);
        hash.AddValue(TemplateConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
