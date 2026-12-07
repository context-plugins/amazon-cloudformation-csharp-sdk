<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourceScan — operations

Accessor: `client.ResourceScan` · Source: `src/AmazonCloudformation/Api/ResourceScan.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeResourceScan

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeResourceScan(DescribeResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeResourceScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeResourceScanRequest` | `src/AmazonCloudformation/Requests/ResourceScan/DescribeResourceScanRequest.cs` |
| `ActionDescribeResourceScanRequest` | `src/AmazonCloudformation/Models/ActionDescribeResourceScanRequest.cs` |
| `DescribeResourceScanError` | `src/AmazonCloudformation/Errors/DescribeResourceScanError.cs` |

### ListResourceScans

- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceScans(ListResourceScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListResourceScansRequest` | `src/AmazonCloudformation/Requests/ResourceScan/ListResourceScansRequest.cs` |
| `ActionListResourceScansRequest` | `src/AmazonCloudformation/Models/ActionListResourceScansRequest.cs` |

### StartResourceScan

- **Auth**: `options.Sigv4`
- **Signature**: `StartResourceScan(StartResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartResourceScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartResourceScanRequest` | `src/AmazonCloudformation/Requests/ResourceScan/StartResourceScanRequest.cs` |
| `ActionStartResourceScanRequest` | `src/AmazonCloudformation/Models/ActionStartResourceScanRequest.cs` |
| `StartResourceScanError` | `src/AmazonCloudformation/Errors/StartResourceScanError.cs` |

