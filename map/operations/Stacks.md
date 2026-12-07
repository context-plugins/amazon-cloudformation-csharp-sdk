<!-- Generated file — do not edit; regenerated with the SDK. -->

# Stacks — operations

Accessor: `client.Stacks` · Source: `src/AmazonCloudformation/Api/Stacks.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStack

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStack(CreateStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateStackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStackRequest` | `src/AmazonCloudformation/Requests/Stacks/CreateStackRequest.cs` |
| `ActionCreateStackRequest` | `src/AmazonCloudformation/Models/ActionCreateStackRequest.cs` |
| `CreateStackError` | `src/AmazonCloudformation/Errors/CreateStackError.cs` |

### DeleteStack

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStack(DeleteStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStackRequest` | `src/AmazonCloudformation/Requests/Stacks/DeleteStackRequest.cs` |
| `ActionDeleteStackRequest` | `src/AmazonCloudformation/Models/ActionDeleteStackRequest.cs` |
| `DeleteStackError` | `src/AmazonCloudformation/Errors/DeleteStackError.cs` |

### DescribeStacks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStacks(DescribeStacksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeStacksRequest` | `src/AmazonCloudformation/Requests/Stacks/DescribeStacksRequest.cs` |
| `ActionDescribeStacksRequest` | `src/AmazonCloudformation/Models/ActionDescribeStacksRequest.cs` |

### ImportStacksToStackSet

- **Auth**: `options.Sigv4`
- **Signature**: `ImportStacksToStackSet(ImportStacksToStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ImportStacksToStackSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportStacksToStackSetRequest` | `src/AmazonCloudformation/Requests/Stacks/ImportStacksToStackSetRequest.cs` |
| `ActionImportStacksToStackSetRequest` | `src/AmazonCloudformation/Models/ActionImportStacksToStackSetRequest.cs` |
| `ImportStacksToStackSetError` | `src/AmazonCloudformation/Errors/ImportStacksToStackSetError.cs` |

### ListStacks

- **Auth**: `options.Sigv4`
- **Signature**: `ListStacks(ListStacksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListStacksRequest` | `src/AmazonCloudformation/Requests/Stacks/ListStacksRequest.cs` |
| `ActionListStacksRequest` | `src/AmazonCloudformation/Models/ActionListStacksRequest.cs` |

### UpdateStack

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStack(UpdateStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateStackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStackRequest` | `src/AmazonCloudformation/Requests/Stacks/UpdateStackRequest.cs` |
| `ActionUpdateStackRequest` | `src/AmazonCloudformation/Models/ActionUpdateStackRequest.cs` |
| `UpdateStackError` | `src/AmazonCloudformation/Errors/UpdateStackError.cs` |

