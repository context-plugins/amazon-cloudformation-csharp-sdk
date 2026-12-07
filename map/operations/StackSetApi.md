<!-- Generated file — do not edit; regenerated with the SDK. -->

# StackSetApi — operations

Accessor: `client.StackSetApi` · Source: `src/AmazonCloudformation/Api/StackSetApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStackSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStackSet(CreateStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateStackSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStackSetRequest` | `src/AmazonCloudformation/Requests/StackSetApi/CreateStackSetRequest.cs` |
| `ActionCreateStackSetRequest` | `src/AmazonCloudformation/Models/ActionCreateStackSetRequest.cs` |
| `CreateStackSetError` | `src/AmazonCloudformation/Errors/CreateStackSetError.cs` |

### DeleteStackSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStackSet(DeleteStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStackSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStackSetRequest` | `src/AmazonCloudformation/Requests/StackSetApi/DeleteStackSetRequest.cs` |
| `ActionDeleteStackSetRequest` | `src/AmazonCloudformation/Models/ActionDeleteStackSetRequest.cs` |
| `DeleteStackSetError` | `src/AmazonCloudformation/Errors/DeleteStackSetError.cs` |

### DescribeStackSet

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackSet(DescribeStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeStackSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStackSetRequest` | `src/AmazonCloudformation/Requests/StackSetApi/DescribeStackSetRequest.cs` |
| `ActionDescribeStackSetRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackSetRequest.cs` |
| `DescribeStackSetError` | `src/AmazonCloudformation/Errors/DescribeStackSetError.cs` |

### ListStackSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackSets(ListStackSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListStackSetsRequest` | `src/AmazonCloudformation/Requests/StackSetApi/ListStackSetsRequest.cs` |
| `ActionListStackSetsRequest` | `src/AmazonCloudformation/Models/ActionListStackSetsRequest.cs` |

### UpdateStackSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStackSet(UpdateStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateStackSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStackSetRequest` | `src/AmazonCloudformation/Requests/StackSetApi/UpdateStackSetRequest.cs` |
| `ActionUpdateStackSetRequest` | `src/AmazonCloudformation/Models/ActionUpdateStackSetRequest.cs` |
| `UpdateStackSetError` | `src/AmazonCloudformation/Errors/UpdateStackSetError.cs` |

