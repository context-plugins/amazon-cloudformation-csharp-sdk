using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the DescribeChangeSetHooks operation.
/// </summary>
public sealed record DescribeChangeSetHooksRequest
{
    public required ActionDescribeChangeSetHooksRequest Body { get; init; }
}
