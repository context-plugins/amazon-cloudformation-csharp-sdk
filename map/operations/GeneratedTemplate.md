<!-- Generated file — do not edit; regenerated with the SDK. -->

# GeneratedTemplate — operations

Accessor: `client.GeneratedTemplate` · Source: `src/AmazonCloudformation/Api/GeneratedTemplate.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGeneratedTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGeneratedTemplate(CreateGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGeneratedTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGeneratedTemplateRequest` | `src/AmazonCloudformation/Requests/GeneratedTemplate/CreateGeneratedTemplateRequest.cs` |
| `ActionCreateGeneratedTemplateRequest` | `src/AmazonCloudformation/Models/ActionCreateGeneratedTemplateRequest.cs` |
| `CreateGeneratedTemplateError` | `src/AmazonCloudformation/Errors/CreateGeneratedTemplateError.cs` |

### DeleteGeneratedTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGeneratedTemplate(DeleteGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteGeneratedTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGeneratedTemplateRequest` | `src/AmazonCloudformation/Requests/GeneratedTemplate/DeleteGeneratedTemplateRequest.cs` |
| `ActionDeleteGeneratedTemplateRequest` | `src/AmazonCloudformation/Models/ActionDeleteGeneratedTemplateRequest.cs` |
| `DeleteGeneratedTemplateError` | `src/AmazonCloudformation/Errors/DeleteGeneratedTemplateError.cs` |

### DescribeGeneratedTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGeneratedTemplate(DescribeGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeGeneratedTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGeneratedTemplateRequest` | `src/AmazonCloudformation/Requests/GeneratedTemplate/DescribeGeneratedTemplateRequest.cs` |
| `ActionDescribeGeneratedTemplateRequest` | `src/AmazonCloudformation/Models/ActionDescribeGeneratedTemplateRequest.cs` |
| `DescribeGeneratedTemplateError` | `src/AmazonCloudformation/Errors/DescribeGeneratedTemplateError.cs` |

### GetGeneratedTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetGeneratedTemplate(GetGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetGeneratedTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGeneratedTemplateRequest` | `src/AmazonCloudformation/Requests/GeneratedTemplate/GetGeneratedTemplateRequest.cs` |
| `ActionGetGeneratedTemplateRequest` | `src/AmazonCloudformation/Models/ActionGetGeneratedTemplateRequest.cs` |
| `GetGeneratedTemplateError` | `src/AmazonCloudformation/Errors/GetGeneratedTemplateError.cs` |

### ListGeneratedTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListGeneratedTemplates(ListGeneratedTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListGeneratedTemplatesRequest` | `src/AmazonCloudformation/Requests/GeneratedTemplate/ListGeneratedTemplatesRequest.cs` |
| `ActionListGeneratedTemplatesRequest` | `src/AmazonCloudformation/Models/ActionListGeneratedTemplatesRequest.cs` |

### UpdateGeneratedTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGeneratedTemplate(UpdateGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGeneratedTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGeneratedTemplateRequest` | `src/AmazonCloudformation/Requests/GeneratedTemplate/UpdateGeneratedTemplateRequest.cs` |
| `ActionUpdateGeneratedTemplateRequest` | `src/AmazonCloudformation/Models/ActionUpdateGeneratedTemplateRequest.cs` |
| `UpdateGeneratedTemplateError` | `src/AmazonCloudformation/Errors/UpdateGeneratedTemplateError.cs` |

