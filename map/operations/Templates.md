<!-- Generated file — do not edit; regenerated with the SDK. -->

# Templates — operations

Accessor: `client.Templates` · Source: `src/AmazonCloudformation/Api/Templates.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetTemplate(GetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemplateRequest` | `src/AmazonCloudformation/Requests/Templates/GetTemplateRequest.cs` |
| `ActionGetTemplateRequest` | `src/AmazonCloudformation/Models/ActionGetTemplateRequest.cs` |
| `GetTemplateError` | `src/AmazonCloudformation/Errors/GetTemplateError.cs` |

### GetTemplateSummary2

- **Auth**: `options.Sigv4`
- **Signature**: `GetTemplateSummary2(GetTemplateSummary2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTemplateSummary2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemplateSummary2Request` | `src/AmazonCloudformation/Requests/Templates/GetTemplateSummary2Request.cs` |
| `ActionGetTemplateSummaryRequest` | `src/AmazonCloudformation/Models/ActionGetTemplateSummaryRequest.cs` |
| `GetTemplateSummary2Error` | `src/AmazonCloudformation/Errors/GetTemplateSummary2Error.cs` |

### ValidateTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `ValidateTemplate(ValidateTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ValidateTemplateRequest` | `src/AmazonCloudformation/Requests/Templates/ValidateTemplateRequest.cs` |
| `ActionValidateTemplateRequest` | `src/AmazonCloudformation/Models/ActionValidateTemplateRequest.cs` |

