using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record ActionUpdateStackRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "UpdateStack";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-15";

    /// <summary>
    /// The name or unique stack ID of the stack to update.
    /// </summary>
    [JsonPropertyName("StackName")]
    public required string StackName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Structure that contains the template body with a minimum length of 1 byte and a maximum length of 51,200 bytes. Conditional: You must specify only one of the following parameters: TemplateBody, TemplateURL, or set the UsePreviousTemplate to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateBody")]
    public string? TemplateBody { get; init; }

    /// <summary>
    /// The URL of a file that contains the template body. The URL must point to a template that's located in an Amazon S3 bucket or a Systems Manager document. The location for an Amazon S3 bucket must start with https://. Conditional: You must specify only one of the following parameters: TemplateBody, TemplateURL, or set the UsePreviousTemplate to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateURL")]
    public string? TemplateUrl { get; init; }

    /// <summary>
    /// Reuse the existing template that is associated with the stack that you are updating. When using templates with the AWS::LanguageExtensions transform, provide the template instead of using UsePreviousTemplate to ensure new parameter values and Systems Manager parameter updates are applied correctly. For more information, see AWS::LanguageExtensions transform. Conditional: You must specify only one of the following parameters: TemplateBody, TemplateURL, or set the UsePreviousTemplate to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsePreviousTemplate")]
    public bool? UsePreviousTemplate { get; init; }

    /// <summary>
    /// Structure that contains the temporary overriding stack policy body. You can specify either the StackPolicyDuringUpdateBody or the StackPolicyDuringUpdateURL parameter, but not both. If you want to update protected resources, specify a temporary overriding stack policy during this update. If you don't specify a stack policy, the current policy that is associated with the stack will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackPolicyDuringUpdateBody")]
    public string? StackPolicyDuringUpdateBody { get; init; }

    /// <summary>
    /// Location of a file that contains the temporary overriding stack policy. The URL must point to a policy (max size: 16KB) located in an S3 bucket in the same Region as the stack. The location for an Amazon S3 bucket must start with https://. URLs from S3 static websites are not supported. You can specify either the StackPolicyDuringUpdateBody or the StackPolicyDuringUpdateURL parameter, but not both. If you want to update protected resources, specify a temporary overriding stack policy during this update. If you don't specify a stack policy, the current policy that is associated with the stack w
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackPolicyDuringUpdateURL")]
    public string? StackPolicyDuringUpdateUrl { get; init; }

    /// <summary>
    /// A list of Parameter structures that specify input parameters for the stack. For more information, see the Parameter data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<Parameter>? Parameters { get; init; }

    /// <summary>
    /// In some cases, you must explicitly acknowledge that your stack template contains certain capabilities in order for CloudFormation to update the stack. CAPABILITY_IAM and CAPABILITY_NAMED_IAM Some stack templates might include resources that can affect permissions in your Amazon Web Services account, for example, by creating new IAM users. For those stacks, you must explicitly acknowledge this by specifying one of these capabilities. The following IAM resources require you to specify either the CAPABILITY_IAM or CAPABILITY_NAMED_IAM capability. If you have IAM resources, you can specify either
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capabilities")]
    public IReadOnlyList<Capability>? Capabilities { get; init; }

    /// <summary>
    /// Specifies which resource types you can work with, such as AWS::EC2::Instance or Custom::MyCustomInstance. If the list of resource types doesn't include a resource that you're updating, the stack update fails. By default, CloudFormation grants permissions to all resource types. IAM uses this parameter for CloudFormation-specific condition keys in IAM policies. For more information, see Control CloudFormation access with Identity and Access Management. Only one of the Capabilities and ResourceType parameters can be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypes")]
    public IReadOnlyList<string>? ResourceTypes { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role that CloudFormation assumes to update the stack. CloudFormation uses the role's credentials to make calls on your behalf. CloudFormation always uses this role for all future operations on the stack. Provided that users have permission to operate on the stack, CloudFormation uses this role even if the users don't have permission to pass it. Ensure that the role grants least privilege. If you don't specify a value, CloudFormation uses the role that was previously associated with the stack. If no role is available, CloudFormation uses a temporary sess
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleARN")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RollbackConfiguration")]
    public RollbackConfiguration? RollbackConfiguration { get; init; }

    /// <summary>
    /// Structure that contains a new stack policy body. You can specify either the StackPolicyBody or the StackPolicyURL parameter, but not both. You might update the stack policy, for example, in order to protect a new resource that you created during a stack update. If you don't specify a stack policy, the current policy that is associated with the stack is unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackPolicyBody")]
    public string? StackPolicyBody { get; init; }

    /// <summary>
    /// Location of a file that contains the updated stack policy. The URL must point to a policy (max size: 16KB) located in an S3 bucket in the same Region as the stack. The location for an Amazon S3 bucket must start with https://. URLs from S3 static websites are not supported. You can specify either the StackPolicyBody or the StackPolicyURL parameter, but not both. You might update the stack policy, for example, in order to protect a new resource that you created during a stack update. If you don't specify a stack policy, the current policy that is associated with the stack is unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StackPolicyURL")]
    public string? StackPolicyUrl { get; init; }

    /// <summary>
    /// Amazon Simple Notification Service topic Amazon Resource Names (ARNs) that CloudFormation associates with the stack. Specify an empty list to remove all notification topics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationARNs")]
    public IReadOnlyList<string>? NotificationArNs { get; init; }

    /// <summary>
    /// Key-value pairs to associate with this stack. CloudFormation also propagates these tags to supported resources in the stack. You can specify a maximum number of 50 tags. If you don't specify this parameter, CloudFormation doesn't modify the stack's tags. If you specify an empty value, CloudFormation removes all associated tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Preserve the state of previously provisioned resources when an operation fails. Default: False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableRollback")]
    public bool? DisableRollback { get; init; }

    /// <summary>
    /// A unique identifier for this UpdateStack request. Specify this token if you plan to retry requests so that CloudFormation knows that you're not attempting to update a stack with the same name. You might retry UpdateStack requests to ensure that CloudFormation successfully received them. All events triggered by a given stack operation are assigned the same client request token, which you can use to track operations. For example, if you execute a CreateStack operation with the token token1, then all the StackEvents generated by that operation will have ClientRequestToken set as token1. In the co
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// When set to true, newly created resources are deleted when the operation rolls back. This includes newly created resources marked with a deletion policy of Retain. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetainExceptOnCreate")]
    public bool? RetainExceptOnCreate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentConfig")]
    public DeploymentConfig? DeploymentConfig { get; init; }

    /// <summary>
    /// Set to true to disable pre-deployment validations in changeset or stack operations. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableValidation")]
    public bool? DisableValidation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionUpdateStackRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && StackName.ValueEquals(other.StackName)
            && TemplateBody.ValueEquals(other.TemplateBody)
            && TemplateUrl.ValueEquals(other.TemplateUrl)
            && UsePreviousTemplate.ValueEquals(other.UsePreviousTemplate)
            && StackPolicyDuringUpdateBody.ValueEquals(other.StackPolicyDuringUpdateBody)
            && StackPolicyDuringUpdateUrl.ValueEquals(other.StackPolicyDuringUpdateUrl)
            && Parameters.ValueEquals(other.Parameters)
            && Capabilities.ValueEquals(other.Capabilities)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && RoleArn.ValueEquals(other.RoleArn)
            && RollbackConfiguration.ValueEquals(other.RollbackConfiguration)
            && StackPolicyBody.ValueEquals(other.StackPolicyBody)
            && StackPolicyUrl.ValueEquals(other.StackPolicyUrl)
            && NotificationArNs.ValueEquals(other.NotificationArNs)
            && Tags.ValueEquals(other.Tags)
            && DisableRollback.ValueEquals(other.DisableRollback)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && RetainExceptOnCreate.ValueEquals(other.RetainExceptOnCreate)
            && DeploymentConfig.ValueEquals(other.DeploymentConfig)
            && DisableValidation.ValueEquals(other.DisableValidation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(StackName);
        hash.AddValue(TemplateBody);
        hash.AddValue(TemplateUrl);
        hash.AddValue(UsePreviousTemplate);
        hash.AddValue(StackPolicyDuringUpdateBody);
        hash.AddValue(StackPolicyDuringUpdateUrl);
        hash.AddValue(Parameters);
        hash.AddValue(Capabilities);
        hash.AddValue(ResourceTypes);
        hash.AddValue(RoleArn);
        hash.AddValue(RollbackConfiguration);
        hash.AddValue(StackPolicyBody);
        hash.AddValue(StackPolicyUrl);
        hash.AddValue(NotificationArNs);
        hash.AddValue(Tags);
        hash.AddValue(DisableRollback);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(RetainExceptOnCreate);
        hash.AddValue(DeploymentConfig);
        hash.AddValue(DisableValidation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
