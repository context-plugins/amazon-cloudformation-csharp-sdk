<!-- Generated file — do not edit; regenerated with the SDK. -->

# TypeApi — operations

Accessor: `client.TypeApi` · Source: `src/AmazonCloudformation/Api/TypeApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterType

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterType(DeregisterTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterTypeRequest` | `src/AmazonCloudformation/Requests/TypeApi/DeregisterTypeRequest.cs` |
| `ActionDeregisterTypeRequest` | `src/AmazonCloudformation/Models/ActionDeregisterTypeRequest.cs` |
| `DeregisterTypeError` | `src/AmazonCloudformation/Errors/DeregisterTypeError.cs` |

### DescribeType

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeType(DescribeTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTypeRequest` | `src/AmazonCloudformation/Requests/TypeApi/DescribeTypeRequest.cs` |
| `ActionDescribeTypeRequest` | `src/AmazonCloudformation/Models/ActionDescribeTypeRequest.cs` |
| `DescribeTypeError` | `src/AmazonCloudformation/Errors/DescribeTypeError.cs` |

### ListTypes

- **Auth**: `options.Sigv4`
- **Signature**: `ListTypes(ListTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTypesRequest` | `src/AmazonCloudformation/Requests/TypeApi/ListTypesRequest.cs` |
| `ActionListTypesRequest` | `src/AmazonCloudformation/Models/ActionListTypesRequest.cs` |
| `ListTypesError` | `src/AmazonCloudformation/Errors/ListTypesError.cs` |

### RegisterType

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterType(RegisterTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterTypeRequest` | `src/AmazonCloudformation/Requests/TypeApi/RegisterTypeRequest.cs` |
| `ActionRegisterTypeRequest` | `src/AmazonCloudformation/Models/ActionRegisterTypeRequest.cs` |
| `RegisterTypeError` | `src/AmazonCloudformation/Errors/RegisterTypeError.cs` |

### TestType

- **Auth**: `options.Sigv4`
- **Signature**: `TestType(TestTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TestTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestTypeRequest` | `src/AmazonCloudformation/Requests/TypeApi/TestTypeRequest.cs` |
| `ActionTestTypeRequest` | `src/AmazonCloudformation/Models/ActionTestTypeRequest.cs` |
| `TestTypeError` | `src/AmazonCloudformation/Errors/TestTypeError.cs` |

