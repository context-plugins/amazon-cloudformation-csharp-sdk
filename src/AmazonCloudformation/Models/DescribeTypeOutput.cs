using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DescribeTypeOutput
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The kind of extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVariantZxrhxo? Type { get; init; }

    /// <summary>
    /// The name of the extension. If the extension is a public third-party type you have activated with a type name alias, CloudFormation returns the type name alias. For more information, see ActivateType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeName")]
    public string? TypeName { get; init; }

    /// <summary>
    /// The ID of the default version of the extension. The default version is used when the extension version isn't specified. This applies only to private extensions you have registered in your account. For public extensions, both those provided by Amazon Web Services and published by third parties, CloudFormation returns null. For more information, see RegisterType. To set the default version of an extension, use SetTypeDefaultVersion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultVersionId")]
    public string? DefaultVersionId { get; init; }

    /// <summary>
    /// Whether the specified extension version is set as the default version. This applies only to private extensions you have registered in your account, and extensions published by Amazon Web Services. For public third-party extensions, whether they are activated in your account, CloudFormation returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefaultVersion")]
    public bool? IsDefaultVersion { get; init; }

    /// <summary>
    /// The contract test status of the registered extension version. To return the extension test status of a specific extension version, you must specify VersionId. This applies only to registered private extension versions. CloudFormation doesn't return this information for public extensions, whether they are activated in your account. PASSED: The extension has passed all its contract tests. An extension must have a test status of PASSED before it can be published. For more information, see Publishing extensions to make them available for public use in the CloudFormation Command Line Interface (CLI
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeTestsStatus")]
    public TypeTestsStatus? TypeTestsStatus { get; init; }

    /// <summary>
    /// The description of the test status. To return the extension test status of a specific extension version, you must specify VersionId. This applies only to registered private extension versions. CloudFormation doesn't return this information for public extensions, whether they are activated in your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TypeTestsStatusDescription")]
    public string? TypeTestsStatusDescription { get; init; }

    /// <summary>
    /// The description of the extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The schema that defines the extension. For more information, see Resource type schema in the CloudFormation Command Line Interface (CLI) User Guide and the CloudFormation Hooks User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schema")]
    public string? Schema { get; init; }

    /// <summary>
    /// For resource type extensions, the provisioning behavior of the resource type. CloudFormation determines the provisioning type during registration, based on the types of handlers in the schema handler package submitted. Valid values include: FULLY_MUTABLE: The resource type includes an update handler to process updates to the type during stack update operations. IMMUTABLE: The resource type doesn't include an update handler, so the type can't be updated and must instead be replaced during stack update operations. NON_PROVISIONABLE: The resource type doesn't include all the following handlers, a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisioningType")]
    public ProvisioningType? ProvisioningType { get; init; }

    /// <summary>
    /// The deprecation status of the extension version. Valid values include: LIVE: The extension is activated or registered and can be used in CloudFormation operations, dependent on its provisioning behavior and visibility scope. DEPRECATED: The extension has been deactivated or deregistered and can no longer be used in CloudFormation operations. For public third-party extensions, CloudFormation returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeprecatedStatus")]
    public DeprecatedStatusAwsCloudFormationTypeApi? DeprecatedStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoggingConfig")]
    public LoggingConfig? LoggingConfig { get; init; }

    /// <summary>
    /// For extensions that are modules, the public third-party extensions that must be activated in your account in order for the module itself to be activated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredActivatedTypes")]
    public IReadOnlyList<RequiredActivatedType>? RequiredActivatedTypes { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM execution role used to register the extension. This applies only to private extensions you have registered in your account. For more information, see RegisterType. If the registered extension calls any Amazon Web Services APIs, you must create an IAM execution role that includes the necessary permissions to call those Amazon Web Services APIs, and provision that execution role in your account. CloudFormation then assumes that execution role to provide your extension with the appropriate credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The scope at which the extension is visible and usable in CloudFormation operations. Valid values include: PRIVATE: The extension is only visible and usable within the account in which it is registered. CloudFormation marks any extensions you register as PRIVATE. PUBLIC: The extension is publicly visible and usable within any Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Visibility")]
    public Visibility? Visibility { get; init; }

    /// <summary>
    /// The URL of the source code for the extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceUrl")]
    public string? SourceUrl { get; init; }

    /// <summary>
    /// The URL of a page providing detailed documentation for this extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentationUrl")]
    public string? DocumentationUrl { get; init; }

    /// <summary>
    /// When the specified extension version was registered. This applies only to: Private extensions you have registered in your account. For more information, see RegisterType. Public extensions you have activated in your account with auto-update specified. For more information, see ActivateType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdated")]
    public DateTimeOffset? LastUpdated { get; init; }

    /// <summary>
    /// When the specified private extension version was registered or activated in your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeCreated")]
    public DateTimeOffset? TimeCreated { get; init; }

    /// <summary>
    /// A JSON string that represent the current configuration data for the extension in this account and Region. To set the configuration data for an extension, use SetTypeConfiguration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationSchema")]
    public string? ConfigurationSchema { get; init; }

    /// <summary>
    /// The publisher ID of the extension publisher. This applies only to public third-party extensions. For private registered extensions, and extensions provided by Amazon Web Services, CloudFormation returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublisherId")]
    public string? PublisherId { get; init; }

    /// <summary>
    /// For public extensions that have been activated for this account and Region, the type name of the public extension. If you specified a TypeNameAlias when enabling the extension in this account and Region, CloudFormation treats that alias as the extension's type name within the account and Region, not the type name of the public extension. For more information, see Use aliases to refer to extensions in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalTypeName")]
    public string? OriginalTypeName { get; init; }

    /// <summary>
    /// For public extensions that have been activated for this account and Region, the Amazon Resource Name (ARN) of the public extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalTypeArn")]
    public string? OriginalTypeArn { get; init; }

    /// <summary>
    /// The version number of a public third-party extension. This applies only if you specify a public extension you have activated in your account, or specify a public extension without specifying a version. For all other extensions, CloudFormation returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicVersionNumber")]
    public string? PublicVersionNumber { get; init; }

    /// <summary>
    /// The latest version of a public extension that is available for use. This only applies if you specify a public extension, and you don't specify a version. For all other requests, CloudFormation returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestPublicVersion")]
    public string? LatestPublicVersion { get; init; }

    /// <summary>
    /// Whether the extension is activated in the account and Region. This only applies to public third-party extensions. For all other extensions, CloudFormation returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsActivated")]
    public bool? IsActivated { get; init; }

    /// <summary>
    /// Whether CloudFormation automatically updates the extension in this account and Region when a new minor version is published by the extension publisher. Major versions released by the publisher must be manually updated. For more information, see Automatically use new versions of extensions in the CloudFormation User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoUpdate")]
    public bool? AutoUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeTypeOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Type.ValueEquals(other.Type)
            && TypeName.ValueEquals(other.TypeName)
            && DefaultVersionId.ValueEquals(other.DefaultVersionId)
            && IsDefaultVersion.ValueEquals(other.IsDefaultVersion)
            && TypeTestsStatus.ValueEquals(other.TypeTestsStatus)
            && TypeTestsStatusDescription.ValueEquals(other.TypeTestsStatusDescription)
            && Description.ValueEquals(other.Description)
            && Schema.ValueEquals(other.Schema)
            && ProvisioningType.ValueEquals(other.ProvisioningType)
            && DeprecatedStatus.ValueEquals(other.DeprecatedStatus)
            && LoggingConfig.ValueEquals(other.LoggingConfig)
            && RequiredActivatedTypes.ValueEquals(other.RequiredActivatedTypes)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && Visibility.ValueEquals(other.Visibility)
            && SourceUrl.ValueEquals(other.SourceUrl)
            && DocumentationUrl.ValueEquals(other.DocumentationUrl)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && TimeCreated.ValueEquals(other.TimeCreated)
            && ConfigurationSchema.ValueEquals(other.ConfigurationSchema)
            && PublisherId.ValueEquals(other.PublisherId)
            && OriginalTypeName.ValueEquals(other.OriginalTypeName)
            && OriginalTypeArn.ValueEquals(other.OriginalTypeArn)
            && PublicVersionNumber.ValueEquals(other.PublicVersionNumber)
            && LatestPublicVersion.ValueEquals(other.LatestPublicVersion)
            && IsActivated.ValueEquals(other.IsActivated)
            && AutoUpdate.ValueEquals(other.AutoUpdate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Type);
        hash.AddValue(TypeName);
        hash.AddValue(DefaultVersionId);
        hash.AddValue(IsDefaultVersion);
        hash.AddValue(TypeTestsStatus);
        hash.AddValue(TypeTestsStatusDescription);
        hash.AddValue(Description);
        hash.AddValue(Schema);
        hash.AddValue(ProvisioningType);
        hash.AddValue(DeprecatedStatus);
        hash.AddValue(LoggingConfig);
        hash.AddValue(RequiredActivatedTypes);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(Visibility);
        hash.AddValue(SourceUrl);
        hash.AddValue(DocumentationUrl);
        hash.AddValue(LastUpdated);
        hash.AddValue(TimeCreated);
        hash.AddValue(ConfigurationSchema);
        hash.AddValue(PublisherId);
        hash.AddValue(OriginalTypeName);
        hash.AddValue(OriginalTypeArn);
        hash.AddValue(PublicVersionNumber);
        hash.AddValue(LatestPublicVersion);
        hash.AddValue(IsActivated);
        hash.AddValue(AutoUpdate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
