using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record PropertyDifference
{
    /// <summary>
    /// The fully-qualified path to the resource property.
    /// </summary>
    [JsonPropertyName("PropertyPath")]
    public required string PropertyPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The expected property value of the resource property, as defined in the stack template and any values specified as template parameters.
    /// </summary>
    [JsonPropertyName("ExpectedValue")]
    public required string ExpectedValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The actual property value of the resource property.
    /// </summary>
    [JsonPropertyName("ActualValue")]
    public required string ActualValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of property difference. ADD: A value has been added to a resource property that's an array or list data type. REMOVE: The property has been removed from the current resource configuration. NOT_EQUAL: The current property value differs from its expected value (as defined in the stack template and any values specified as template parameters).
    /// </summary>
    [JsonPropertyName("DifferenceType")]
    public required DifferenceType DifferenceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
