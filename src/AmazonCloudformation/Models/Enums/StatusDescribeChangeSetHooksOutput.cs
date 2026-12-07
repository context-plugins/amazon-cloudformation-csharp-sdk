using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// Provides the status of the change set Hook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDescribeChangeSetHooksOutput>))]
public sealed class StatusDescribeChangeSetHooksOutput : OpenStringEnum<StatusDescribeChangeSetHooksOutput>
{
    private StatusDescribeChangeSetHooksOutput(string value) : base(value)
    {
    }

    public static readonly StatusDescribeChangeSetHooksOutput Planning = new("PLANNING");

    public static readonly StatusDescribeChangeSetHooksOutput Planned = new("PLANNED");

    public static readonly StatusDescribeChangeSetHooksOutput Unavailable = new("UNAVAILABLE");

    public TResult Match<TResult>(Func<TResult> onPlanning,
        Func<TResult> onPlanned,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Planning => onPlanning(),
            _ when this == Planned => onPlanned(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlanning, Action onPlanned, Action onUnavailable, Action<string> otherwise)
    {
        if (this == Planning) onPlanning();
        else if (this == Planned) onPlanned();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
