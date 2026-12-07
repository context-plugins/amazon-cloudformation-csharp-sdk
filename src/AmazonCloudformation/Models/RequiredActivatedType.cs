using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;

namespace AmazonCloudformation.Models;

public record RequiredActivatedType
{
    /// <summary>
    /// An alias assigned to the public extension, in this account and Region. If you specify an alias for the extension, CloudFormation treats the alias as the extension type name within this account and Region. You must use the alias to refer to the extension in your templates, API calls, and CloudFormation console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeNameAlias")]
    public string? TypeNameAlias { get; init; }

    /// <summary>
    /// The type name of the public extension. If you specified a TypeNameAlias when enabling the extension in this account and Region, CloudFormation treats that alias as the extension's type name within the account and Region, not the type name of the public extension. For more information, see Use aliases to refer to extensions in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalTypeName")]
    public string? OriginalTypeName { get; init; }

    /// <summary>
    /// The publisher ID of the extension publisher.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublisherId")]
    public string? PublisherId { get; init; }

    /// <summary>
    /// A list of the major versions of the extension type that the macro supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedMajorVersions")]
    public IReadOnlyList<int>? SupportedMajorVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequiredActivatedType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TypeNameAlias.ValueEquals(other.TypeNameAlias)
            && OriginalTypeName.ValueEquals(other.OriginalTypeName)
            && PublisherId.ValueEquals(other.PublisherId)
            && SupportedMajorVersions.ValueEquals(other.SupportedMajorVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TypeNameAlias);
        hash.AddValue(OriginalTypeName);
        hash.AddValue(PublisherId);
        hash.AddValue(SupportedMajorVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
