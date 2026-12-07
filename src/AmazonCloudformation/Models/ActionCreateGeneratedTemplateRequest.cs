using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record ActionCreateGeneratedTemplateRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateGeneratedTemplate";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// An optional list of resources to be included in the generated template. If no resources are specified,the template will be created without any resources. Resources can be added to the template using the UpdateGeneratedTemplate API action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<ResourceDefinition>? Resources { get; init; }

    /// <summary>
    /// The name assigned to the generated template.
    /// </summary>
    [JsonPropertyName("GeneratedTemplateName")]
    public required string GeneratedTemplateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional name or ARN of a stack to use as the base stack for the generated template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackName")]
    public string? StackName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateConfiguration")]
    public TemplateConfiguration? TemplateConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateGeneratedTemplateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && Resources.ValueEquals(other.Resources)
            && GeneratedTemplateName.ValueEquals(other.GeneratedTemplateName)
            && StackName.ValueEquals(other.StackName)
            && TemplateConfiguration.ValueEquals(other.TemplateConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(Resources);
        hash.AddValue(GeneratedTemplateName);
        hash.AddValue(StackName);
        hash.AddValue(TemplateConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
