<!-- Generated file — do not edit; regenerated with the SDK. -->

# Changesets — operations

Accessor: `client.Changesets` · Source: `src/AmazonCloudformation/Api/Changesets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateChangeSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateChangeSet(CreateChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateChangeSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateChangeSetRequest` | `src/AmazonCloudformation/Requests/Changesets/CreateChangeSetRequest.cs` |
| `ActionCreateChangeSetRequest` | `src/AmazonCloudformation/Models/ActionCreateChangeSetRequest.cs` |
| `CreateChangeSetError` | `src/AmazonCloudformation/Errors/CreateChangeSetError.cs` |

### DeleteChangeSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteChangeSet(DeleteChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteChangeSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteChangeSetRequest` | `src/AmazonCloudformation/Requests/Changesets/DeleteChangeSetRequest.cs` |
| `ActionDeleteChangeSetRequest` | `src/AmazonCloudformation/Models/ActionDeleteChangeSetRequest.cs` |
| `DeleteChangeSetError` | `src/AmazonCloudformation/Errors/DeleteChangeSetError.cs` |

### DescribeChangeSet

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeChangeSet(DescribeChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeChangeSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeChangeSetRequest` | `src/AmazonCloudformation/Requests/Changesets/DescribeChangeSetRequest.cs` |
| `ActionDescribeChangeSetRequest` | `src/AmazonCloudformation/Models/ActionDescribeChangeSetRequest.cs` |
| `DescribeChangeSetError` | `src/AmazonCloudformation/Errors/DescribeChangeSetError.cs` |

### ExecuteChangeSet

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteChangeSet(ExecuteChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExecuteChangeSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteChangeSetRequest` | `src/AmazonCloudformation/Requests/Changesets/ExecuteChangeSetRequest.cs` |
| `ActionExecuteChangeSetRequest` | `src/AmazonCloudformation/Models/ActionExecuteChangeSetRequest.cs` |
| `ExecuteChangeSetError` | `src/AmazonCloudformation/Errors/ExecuteChangeSetError.cs` |

### ListChangeSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListChangeSets(ListChangeSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListChangeSetsRequest` | `src/AmazonCloudformation/Requests/Changesets/ListChangeSetsRequest.cs` |
| `ActionListChangeSetsRequest` | `src/AmazonCloudformation/Models/ActionListChangeSetsRequest.cs` |

