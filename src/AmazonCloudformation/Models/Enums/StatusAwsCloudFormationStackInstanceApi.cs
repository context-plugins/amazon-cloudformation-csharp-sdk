using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The status of the stack instance, in terms of its synchronization with its associated stack set. INOPERABLE: A DeleteStackInstances operation has failed and left the stack in an unstable state. Stacks in this state are excluded from further UpdateStackSet operations. You might need to perform a DeleteStackInstances operation, with RetainStacks set to true, to delete the stack instance, and then delete the stack manually. INOPERABLE can be returned here when the cause is a failed import. If it's due to a failed import, the operation can be retried once the failures are fixed. To see if this is
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCloudFormationStackInstanceApi>))]
public sealed class StatusAwsCloudFormationStackInstanceApi : OpenStringEnum<StatusAwsCloudFormationStackInstanceApi>
{
    private StatusAwsCloudFormationStackInstanceApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCloudFormationStackInstanceApi Current = new("CURRENT");

    public static readonly StatusAwsCloudFormationStackInstanceApi Outdated = new("OUTDATED");

    public static readonly StatusAwsCloudFormationStackInstanceApi Inoperable = new("INOPERABLE");

    public TResult Match<TResult>(Func<TResult> onCurrent,
        Func<TResult> onOutdated,
        Func<TResult> onInoperable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Current => onCurrent(),
            _ when this == Outdated => onOutdated(),
            _ when this == Inoperable => onInoperable(),
            _ => otherwise(Value)
        };

    public void Match(Action onCurrent, Action onOutdated, Action onInoperable, Action<string> otherwise)
    {
        if (this == Current) onCurrent();
        else if (this == Outdated) onOutdated();
        else if (this == Inoperable) onInoperable();
        else otherwise(Value);
    }
}
