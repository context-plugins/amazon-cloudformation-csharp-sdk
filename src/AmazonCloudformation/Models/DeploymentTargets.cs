using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Extensions;
using AmazonCloudformation.Core.Models;
using AmazonCloudformation.Models.Enums;

namespace AmazonCloudformation.Models;

public record DeploymentTargets
{
    /// <summary>
    /// The Amazon Web Services account IDs where you want to perform stack operations. How these accounts are used depends on the AccountFilterType property. If you have many account numbers, you can provide those accounts using the AccountsUrl property instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Accounts")]
    public IReadOnlyList<string>? Accounts { get; init; }

    /// <summary>
    /// The Amazon S3 URL path to a file that contains a list of Amazon Web Services account IDs. The file format must be either .csv or .txt, and the data can be comma-separated or new-line-separated. There is currently a 10MB limit for the data (approximately 800,000 accounts). This property serves the same purpose as Accounts but allows you to specify a large number of accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountsUrl")]
    public string? AccountsUrl { get; init; }

    /// <summary>
    /// The organization root ID or organizational unit (OU) IDs where you want to perform stack operations. CloudFormation will perform operations on accounts within these OUs and their child OUs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitIds")]
    public IReadOnlyList<string>? OrganizationalUnitIds { get; init; }

    /// <summary>
    /// Refines which accounts will have stack operations performed on them by specifying how to use the Accounts and OrganizationalUnitIds properties together. The following values determine how CloudFormation selects target accounts: INTERSECTION: Performs stack operations only on specific individual accounts within the selected OUs. Only accounts that are both specified in the Accounts property and belong to the specified OUs will be targeted. DIFFERENCE: Performs stack operations on all accounts in the selected OUs except for specific accounts listed in the Accounts property. This enables you to e
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountFilterType")]
    public AccountFilterType? AccountFilterType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeploymentTargets? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Accounts.ValueEquals(other.Accounts)
            && AccountsUrl.ValueEquals(other.AccountsUrl)
            && OrganizationalUnitIds.ValueEquals(other.OrganizationalUnitIds)
            && AccountFilterType.ValueEquals(other.AccountFilterType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Accounts);
        hash.AddValue(AccountsUrl);
        hash.AddValue(OrganizationalUnitIds);
        hash.AddValue(AccountFilterType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
