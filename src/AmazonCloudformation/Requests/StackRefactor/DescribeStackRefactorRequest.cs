using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.StackRefactor;

/// <summary>
/// The inputs of the DescribeStackRefactor operation.
/// </summary>
public sealed record DescribeStackRefactorRequest
{
    public required ActionDescribeStackRefactorRequest Body { get; init; }
}
