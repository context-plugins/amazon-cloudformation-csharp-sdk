<!-- Generated file — do not edit; regenerated with the SDK. -->

# StackInstanceApi — operations

Accessor: `client.StackInstanceApi` · Source: `src/AmazonCloudformation/Api/StackInstanceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStackInstances

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStackInstances(CreateStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateStackInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStackInstancesRequest` | `src/AmazonCloudformation/Requests/StackInstanceApi/CreateStackInstancesRequest.cs` |
| `ActionCreateStackInstancesRequest` | `src/AmazonCloudformation/Models/ActionCreateStackInstancesRequest.cs` |
| `CreateStackInstancesError` | `src/AmazonCloudformation/Errors/CreateStackInstancesError.cs` |

### DeleteStackInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStackInstances(DeleteStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStackInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStackInstancesRequest` | `src/AmazonCloudformation/Requests/StackInstanceApi/DeleteStackInstancesRequest.cs` |
| `ActionDeleteStackInstancesRequest` | `src/AmazonCloudformation/Models/ActionDeleteStackInstancesRequest.cs` |
| `DeleteStackInstancesError` | `src/AmazonCloudformation/Errors/DeleteStackInstancesError.cs` |

### DescribeStackInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackInstance(DescribeStackInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeStackInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStackInstanceRequest` | `src/AmazonCloudformation/Requests/StackInstanceApi/DescribeStackInstanceRequest.cs` |
| `ActionDescribeStackInstanceRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackInstanceRequest.cs` |
| `DescribeStackInstanceError` | `src/AmazonCloudformation/Errors/DescribeStackInstanceError.cs` |

### ListStackInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackInstances(ListStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStackInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStackInstancesRequest` | `src/AmazonCloudformation/Requests/StackInstanceApi/ListStackInstancesRequest.cs` |
| `ActionListStackInstancesRequest` | `src/AmazonCloudformation/Models/ActionListStackInstancesRequest.cs` |
| `ListStackInstancesError` | `src/AmazonCloudformation/Errors/ListStackInstancesError.cs` |

### UpdateStackInstances

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStackInstances(UpdateStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateStackInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStackInstancesRequest` | `src/AmazonCloudformation/Requests/StackInstanceApi/UpdateStackInstancesRequest.cs` |
| `ActionUpdateStackInstancesRequest` | `src/AmazonCloudformation/Models/ActionUpdateStackInstancesRequest.cs` |
| `UpdateStackInstancesError` | `src/AmazonCloudformation/Errors/UpdateStackInstancesError.cs` |

