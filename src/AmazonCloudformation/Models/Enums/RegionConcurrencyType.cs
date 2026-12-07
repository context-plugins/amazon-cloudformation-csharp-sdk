using System;
using System.Text.Json.Serialization;
using AmazonCloudformation.Core.Enum;

namespace AmazonCloudformation.Models.Enums;

/// <summary>
/// The concurrency type of deploying StackSets operations in Regions, could be in parallel or one Region at a time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RegionConcurrencyType>))]
public sealed class RegionConcurrencyType : OpenStringEnum<RegionConcurrencyType>
{
    private RegionConcurrencyType(string value) : base(value)
    {
    }

    public static readonly RegionConcurrencyType Sequential = new("SEQUENTIAL");

    public static readonly RegionConcurrencyType Parallel = new("PARALLEL");

    public TResult Match<TResult>(Func<TResult> onSequential,
        Func<TResult> onParallel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sequential => onSequential(),
            _ when this == Parallel => onParallel(),
            _ => otherwise(Value)
        };

    public void Match(Action onSequential, Action onParallel, Action<string> otherwise)
    {
        if (this == Sequential) onSequential();
        else if (this == Parallel) onParallel();
        else otherwise(Value);
    }
}
