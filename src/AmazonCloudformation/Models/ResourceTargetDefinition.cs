using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ResourceTargetDefinition
{
    /// <summary>
    /// Indicates which resource attribute is triggering this update, such as a change in the resource attribute's Metadata, Properties, or Tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attribute")]
    public AttributeEnum? Attribute { get; init; }

    /// <summary>
    /// If the Attribute value is Properties, the name of the property. For all other attributes, the value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// If the Attribute value is Properties, indicates whether a change to this property causes the resource to be recreated. The value can be Never, Always, or Conditionally. To determine the conditions for a Conditionally recreation, see the update behavior for that property in the Amazon Web Services resource and property types reference in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiresRecreation")]
    public RequiresRecreation? RequiresRecreation { get; init; }

    /// <summary>
    /// The property path of the property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// The value of the property before the change is executed. Large values can be truncated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BeforeValue")]
    public string? BeforeValue { get; init; }

    /// <summary>
    /// The value of the property after the change is executed. Large values can be truncated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AfterValue")]
    public string? AfterValue { get; init; }

    /// <summary>
    /// Indicates the source of the before value. Valid values: ACTUAL_STATE – The before value represents current actual state. PREVIOUS_DEPLOYMENT_STATE – The before value represents the previous CloudFormation deployment state. Only present for drift-aware change sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BeforeValueFrom")]
    public BeforeValueFrom? BeforeValueFrom { get; init; }

    /// <summary>
    /// Indicates the source of the after value. Valid value: TEMPLATE – The after value comes from the new template. Only present for drift-aware change sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AfterValueFrom")]
    public AfterValueFrom? AfterValueFrom { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Drift")]
    public LiveResourceDrift? Drift { get; init; }

    /// <summary>
    /// The type of change to be made to the property if the change is executed. Add The item will be added. Remove The item will be removed. Modify The item will be modified. SyncWithActual The drift status of this item will be reset but the item will not be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeChangeType")]
    public AttributeChangeType? AttributeChangeType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
