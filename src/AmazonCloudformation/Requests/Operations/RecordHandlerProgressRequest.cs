using AmazonCloudformation.Models;

namespace AmazonCloudformation.Requests.Operations;

/// <summary>
/// The inputs of the RecordHandlerProgress operation.
/// </summary>
public sealed record RecordHandlerProgressRequest
{
    public required ActionRecordHandlerProgressRequest Body { get; init; }
}
