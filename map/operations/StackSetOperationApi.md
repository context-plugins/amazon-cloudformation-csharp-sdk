<!-- Generated file — do not edit; regenerated with the SDK. -->

# StackSetOperationApi — operations

Accessor: `client.StackSetOperationApi` · Source: `src/AmazonCloudformation/Api/StackSetOperationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeStackSetOperation

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackSetOperation(DescribeStackSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeStackSetOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStackSetOperationRequest` | `src/AmazonCloudformation/Requests/StackSetOperationApi/DescribeStackSetOperationRequest.cs` |
| `ActionDescribeStackSetOperationRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackSetOperationRequest.cs` |
| `DescribeStackSetOperationError` | `src/AmazonCloudformation/Errors/DescribeStackSetOperationError.cs` |

### ListStackSetOperations

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackSetOperations(ListStackSetOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStackSetOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStackSetOperationsRequest` | `src/AmazonCloudformation/Requests/StackSetOperationApi/ListStackSetOperationsRequest.cs` |
| `ActionListStackSetOperationsRequest` | `src/AmazonCloudformation/Models/ActionListStackSetOperationsRequest.cs` |
| `ListStackSetOperationsError` | `src/AmazonCloudformation/Errors/ListStackSetOperationsError.cs` |

### StopStackSetOperation

- **Auth**: `options.Sigv4`
- **Signature**: `StopStackSetOperation(StopStackSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopStackSetOperationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopStackSetOperationRequest` | `src/AmazonCloudformation/Requests/StackSetOperationApi/StopStackSetOperationRequest.cs` |
| `ActionStopStackSetOperationRequest` | `src/AmazonCloudformation/Models/ActionStopStackSetOperationRequest.cs` |
| `StopStackSetOperationError` | `src/AmazonCloudformation/Errors/StopStackSetOperationError.cs` |

