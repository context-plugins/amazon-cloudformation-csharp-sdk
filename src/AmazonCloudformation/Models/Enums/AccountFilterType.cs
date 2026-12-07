using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Refines which accounts will have stack operations performed on them by specifying how to use the Accounts and OrganizationalUnitIds properties together. The following values determine how CloudFormation selects target accounts: INTERSECTION: Performs stack operations only on specific individual accounts within the selected OUs. Only accounts that are both specified in the Accounts property and belong to the specified OUs will be targeted. DIFFERENCE: Performs stack operations on all accounts in the selected OUs except for specific accounts listed in the Accounts property. This enables you to e
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountFilterType>))]
public sealed class AccountFilterType : OpenStringEnum<AccountFilterType>
{
    private AccountFilterType(string value) : base(value)
    {
    }

    public static readonly AccountFilterType None = new("NONE");

    public static readonly AccountFilterType Intersection = new("INTERSECTION");

    public static readonly AccountFilterType Difference = new("DIFFERENCE");

    public static readonly AccountFilterType Union = new("UNION");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onIntersection,
        Func<TResult> onDifference,
        Func<TResult> onUnion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Intersection => onIntersection(),
            _ when this == Difference => onDifference(),
            _ when this == Union => onUnion(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onIntersection,
        Action onDifference,
        Action onUnion,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Intersection) onIntersection();
        else if (this == Difference) onDifference();
        else if (this == Union) onUnion();
        else otherwise(Value);
    }
}
