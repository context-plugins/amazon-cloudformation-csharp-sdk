<!-- Generated file — do not edit; regenerated with the SDK. -->

# StackRefactor — operations

Accessor: `client.StackRefactor` · Source: `src/AmazonCloudformation/Api/StackRefactor.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStackRefactor

- **Auth**: `options.Sigv4`
- **Signature**: `CreateStackRefactor(CreateStackRefactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateStackRefactorRequest` | `src/AmazonCloudformation/Requests/StackRefactor/CreateStackRefactorRequest.cs` |
| `ActionCreateStackRefactorRequest` | `src/AmazonCloudformation/Models/ActionCreateStackRefactorRequest.cs` |

### DescribeStackRefactor

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackRefactor(DescribeStackRefactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeStackRefactorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStackRefactorRequest` | `src/AmazonCloudformation/Requests/StackRefactor/DescribeStackRefactorRequest.cs` |
| `ActionDescribeStackRefactorRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackRefactorRequest.cs` |
| `DescribeStackRefactorError` | `src/AmazonCloudformation/Errors/DescribeStackRefactorError.cs` |

### ExecuteStackRefactor

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteStackRefactor(ExecuteStackRefactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ExecuteStackRefactorRequest` | `src/AmazonCloudformation/Requests/StackRefactor/ExecuteStackRefactorRequest.cs` |
| `ActionExecuteStackRefactorRequest` | `src/AmazonCloudformation/Models/ActionExecuteStackRefactorRequest.cs` |

### ListStackRefactors

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackRefactors(ListStackRefactorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListStackRefactorsRequest` | `src/AmazonCloudformation/Requests/StackRefactor/ListStackRefactorsRequest.cs` |
| `ActionListStackRefactorsRequest` | `src/AmazonCloudformation/Models/ActionListStackRefactorsRequest.cs` |

