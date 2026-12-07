<!-- Generated file — do not edit; regenerated with the SDK. -->

# Resources — operations

Accessor: `client.Resources` · Source: `src/AmazonCloudformation/Api/Resources.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeStackResources

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackResources(DescribeStackResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeStackResourcesRequest` | `src/AmazonCloudformation/Requests/Resources/DescribeStackResourcesRequest.cs` |
| `ActionDescribeStackResourcesRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackResourcesRequest.cs` |

### ListStackResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackResources(ListStackResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListStackResourcesRequest` | `src/AmazonCloudformation/Requests/Resources/ListStackResourcesRequest.cs` |
| `ActionListStackResourcesRequest` | `src/AmazonCloudformation/Models/ActionListStackResourcesRequest.cs` |

