<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloudformation/Api/Operations.cs` · 44 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateOrganizationsAccess

- **Auth**: `options.Sigv4`
- **Signature**: `ActivateOrganizationsAccess(ActivateOrganizationsAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ActivateOrganizationsAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateOrganizationsAccessRequest` | `src/AmazonCloudformation/Requests/Operations/ActivateOrganizationsAccessRequest.cs` |
| `ActionActivateOrganizationsAccessRequest` | `src/AmazonCloudformation/Models/ActionActivateOrganizationsAccessRequest.cs` |
| `ActivateOrganizationsAccessError` | `src/AmazonCloudformation/Errors/ActivateOrganizationsAccessError.cs` |

### ActivateType

- **Auth**: `options.Sigv4`
- **Signature**: `ActivateType(ActivateTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ActivateTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateTypeRequest` | `src/AmazonCloudformation/Requests/Operations/ActivateTypeRequest.cs` |
| `ActionActivateTypeRequest` | `src/AmazonCloudformation/Models/ActionActivateTypeRequest.cs` |
| `ActivateTypeError` | `src/AmazonCloudformation/Errors/ActivateTypeError.cs` |

### BatchDescribeTypeConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDescribeTypeConfigurations(BatchDescribeTypeConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchDescribeTypeConfigurationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDescribeTypeConfigurationsRequest` | `src/AmazonCloudformation/Requests/Operations/BatchDescribeTypeConfigurationsRequest.cs` |
| `ActionBatchDescribeTypeConfigurationsRequest` | `src/AmazonCloudformation/Models/ActionBatchDescribeTypeConfigurationsRequest.cs` |
| `BatchDescribeTypeConfigurationsApiError` | `src/AmazonCloudformation/Errors/BatchDescribeTypeConfigurationsApiError.cs` |

### CancelUpdateStack

- **Auth**: `options.Sigv4`
- **Signature**: `CancelUpdateStack(CancelUpdateStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelUpdateStackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelUpdateStackRequest` | `src/AmazonCloudformation/Requests/Operations/CancelUpdateStackRequest.cs` |
| `ActionCancelUpdateStackRequest` | `src/AmazonCloudformation/Models/ActionCancelUpdateStackRequest.cs` |
| `CancelUpdateStackError` | `src/AmazonCloudformation/Errors/CancelUpdateStackError.cs` |

### ContinueUpdateRollback

- **Auth**: `options.Sigv4`
- **Signature**: `ContinueUpdateRollback(ContinueUpdateRollbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ContinueUpdateRollbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContinueUpdateRollbackRequest` | `src/AmazonCloudformation/Requests/Operations/ContinueUpdateRollbackRequest.cs` |
| `ActionContinueUpdateRollbackRequest` | `src/AmazonCloudformation/Models/ActionContinueUpdateRollbackRequest.cs` |
| `ContinueUpdateRollbackError` | `src/AmazonCloudformation/Errors/ContinueUpdateRollbackError.cs` |

### DeactivateOrganizationsAccess

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivateOrganizationsAccess(DeactivateOrganizationsAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeactivateOrganizationsAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateOrganizationsAccessRequest` | `src/AmazonCloudformation/Requests/Operations/DeactivateOrganizationsAccessRequest.cs` |
| `ActionDeactivateOrganizationsAccessRequest` | `src/AmazonCloudformation/Models/ActionDeactivateOrganizationsAccessRequest.cs` |
| `DeactivateOrganizationsAccessError` | `src/AmazonCloudformation/Errors/DeactivateOrganizationsAccessError.cs` |

### DeactivateType

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivateType(DeactivateTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeactivateTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateTypeRequest` | `src/AmazonCloudformation/Requests/Operations/DeactivateTypeRequest.cs` |
| `ActionDeactivateTypeRequest` | `src/AmazonCloudformation/Models/ActionDeactivateTypeRequest.cs` |
| `DeactivateTypeError` | `src/AmazonCloudformation/Errors/DeactivateTypeError.cs` |

### DescribeAccountLimits

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountLimits(DescribeAccountLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeAccountLimitsRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeAccountLimitsRequest.cs` |
| `ActionDescribeAccountLimitsRequest` | `src/AmazonCloudformation/Models/ActionDescribeAccountLimitsRequest.cs` |

### DescribeChangeSetHooks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeChangeSetHooks(DescribeChangeSetHooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeChangeSetHooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeChangeSetHooksRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeChangeSetHooksRequest.cs` |
| `ActionDescribeChangeSetHooksRequest` | `src/AmazonCloudformation/Models/ActionDescribeChangeSetHooksRequest.cs` |
| `DescribeChangeSetHooksError` | `src/AmazonCloudformation/Errors/DescribeChangeSetHooksError.cs` |

### DescribeEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEventsRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeEventsRequest.cs` |
| `ActionDescribeEventsRequest` | `src/AmazonCloudformation/Models/ActionDescribeEventsRequest.cs` |

### DescribeOrganizationsAccess

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationsAccess(DescribeOrganizationsAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeOrganizationsAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationsAccessRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeOrganizationsAccessRequest.cs` |
| `ActionDescribeOrganizationsAccessRequest` | `src/AmazonCloudformation/Models/ActionDescribeOrganizationsAccessRequest.cs` |
| `DescribeOrganizationsAccessError` | `src/AmazonCloudformation/Errors/DescribeOrganizationsAccessError.cs` |

### DescribePublisher

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePublisher(DescribePublisherRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePublisherError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePublisherRequest` | `src/AmazonCloudformation/Requests/Operations/DescribePublisherRequest.cs` |
| `ActionDescribePublisherRequest` | `src/AmazonCloudformation/Models/ActionDescribePublisherRequest.cs` |
| `DescribePublisherError` | `src/AmazonCloudformation/Errors/DescribePublisherError.cs` |

### DescribeStackDriftDetectionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackDriftDetectionStatus(DescribeStackDriftDetectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeStackDriftDetectionStatusRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeStackDriftDetectionStatusRequest.cs` |
| `ActionDescribeStackDriftDetectionStatusRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackDriftDetectionStatusRequest.cs` |

### DescribeStackEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackEvents(DescribeStackEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeStackEventsRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeStackEventsRequest.cs` |
| `ActionDescribeStackEventsRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackEventsRequest.cs` |

### DescribeStackResource

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackResource(DescribeStackResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeStackResourceRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeStackResourceRequest.cs` |
| `ActionDescribeStackResourceRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackResourceRequest.cs` |

### DescribeStackResourceDrifts

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStackResourceDrifts(DescribeStackResourceDriftsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeStackResourceDriftsRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeStackResourceDriftsRequest.cs` |
| `ActionDescribeStackResourceDriftsRequest` | `src/AmazonCloudformation/Models/ActionDescribeStackResourceDriftsRequest.cs` |

### DescribeTypeRegistration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTypeRegistration(DescribeTypeRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTypeRegistrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTypeRegistrationRequest` | `src/AmazonCloudformation/Requests/Operations/DescribeTypeRegistrationRequest.cs` |
| `ActionDescribeTypeRegistrationRequest` | `src/AmazonCloudformation/Models/ActionDescribeTypeRegistrationRequest.cs` |
| `DescribeTypeRegistrationError` | `src/AmazonCloudformation/Errors/DescribeTypeRegistrationError.cs` |

### DetectStackDrift

- **Auth**: `options.Sigv4`
- **Signature**: `DetectStackDrift(DetectStackDriftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DetectStackDriftRequest` | `src/AmazonCloudformation/Requests/Operations/DetectStackDriftRequest.cs` |
| `ActionDetectStackDriftRequest` | `src/AmazonCloudformation/Models/ActionDetectStackDriftRequest.cs` |

### DetectStackResourceDrift

- **Auth**: `options.Sigv4`
- **Signature**: `DetectStackResourceDrift(DetectStackResourceDriftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DetectStackResourceDriftRequest` | `src/AmazonCloudformation/Requests/Operations/DetectStackResourceDriftRequest.cs` |
| `ActionDetectStackResourceDriftRequest` | `src/AmazonCloudformation/Models/ActionDetectStackResourceDriftRequest.cs` |

### DetectStackSetDrift

- **Auth**: `options.Sigv4`
- **Signature**: `DetectStackSetDrift(DetectStackSetDriftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DetectStackSetDriftError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetectStackSetDriftRequest` | `src/AmazonCloudformation/Requests/Operations/DetectStackSetDriftRequest.cs` |
| `ActionDetectStackSetDriftRequest` | `src/AmazonCloudformation/Models/ActionDetectStackSetDriftRequest.cs` |
| `DetectStackSetDriftError` | `src/AmazonCloudformation/Errors/DetectStackSetDriftError.cs` |

### EstimateTemplateCost

- **Auth**: `options.Sigv4`
- **Signature**: `EstimateTemplateCost(EstimateTemplateCostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EstimateTemplateCostRequest` | `src/AmazonCloudformation/Requests/Operations/EstimateTemplateCostRequest.cs` |
| `ActionEstimateTemplateCostRequest` | `src/AmazonCloudformation/Models/ActionEstimateTemplateCostRequest.cs` |

### GetHookResult

- **Auth**: `options.Sigv4`
- **Signature**: `GetHookResult(GetHookResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetHookResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHookResultRequest` | `src/AmazonCloudformation/Requests/Operations/GetHookResultRequest.cs` |
| `ActionGetHookResultRequest` | `src/AmazonCloudformation/Models/ActionGetHookResultRequest.cs` |
| `GetHookResultError` | `src/AmazonCloudformation/Errors/GetHookResultError.cs` |

### GetStackPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetStackPolicy(GetStackPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetStackPolicyRequest` | `src/AmazonCloudformation/Requests/Operations/GetStackPolicyRequest.cs` |
| `ActionGetStackPolicyRequest` | `src/AmazonCloudformation/Models/ActionGetStackPolicyRequest.cs` |

### GetTemplateSummary

- **Auth**: `options.Sigv4`
- **Signature**: `GetTemplateSummary(GetTemplateSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTemplateSummaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTemplateSummaryRequest` | `src/AmazonCloudformation/Requests/Operations/GetTemplateSummaryRequest.cs` |
| `ActionGetTemplateSummaryRequest` | `src/AmazonCloudformation/Models/ActionGetTemplateSummaryRequest.cs` |
| `GetTemplateSummaryError` | `src/AmazonCloudformation/Errors/GetTemplateSummaryError.cs` |

### ListExports

- **Auth**: `options.Sigv4`
- **Signature**: `ListExports(ListExportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListExportsRequest` | `src/AmazonCloudformation/Requests/Operations/ListExportsRequest.cs` |
| `ActionListExportsRequest` | `src/AmazonCloudformation/Models/ActionListExportsRequest.cs` |

### ListHookResults

- **Auth**: `options.Sigv4`
- **Signature**: `ListHookResults(ListHookResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListHookResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHookResultsRequest` | `src/AmazonCloudformation/Requests/Operations/ListHookResultsRequest.cs` |
| `ActionListHookResultsRequest` | `src/AmazonCloudformation/Models/ActionListHookResultsRequest.cs` |
| `ListHookResultsError` | `src/AmazonCloudformation/Errors/ListHookResultsError.cs` |

### ListImports

- **Auth**: `options.Sigv4`
- **Signature**: `ListImports(ListImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListImportsRequest` | `src/AmazonCloudformation/Requests/Operations/ListImportsRequest.cs` |
| `ActionListImportsRequest` | `src/AmazonCloudformation/Models/ActionListImportsRequest.cs` |

### ListResourceScanRelatedResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceScanRelatedResources(ListResourceScanRelatedResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListResourceScanRelatedResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResourceScanRelatedResourcesRequest` | `src/AmazonCloudformation/Requests/Operations/ListResourceScanRelatedResourcesRequest.cs` |
| `ActionListResourceScanRelatedResourcesRequest` | `src/AmazonCloudformation/Models/ActionListResourceScanRelatedResourcesRequest.cs` |
| `ListResourceScanRelatedResourcesError` | `src/AmazonCloudformation/Errors/ListResourceScanRelatedResourcesError.cs` |

### ListResourceScanResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceScanResources(ListResourceScanResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListResourceScanResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResourceScanResourcesRequest` | `src/AmazonCloudformation/Requests/Operations/ListResourceScanResourcesRequest.cs` |
| `ActionListResourceScanResourcesRequest` | `src/AmazonCloudformation/Models/ActionListResourceScanResourcesRequest.cs` |
| `ListResourceScanResourcesError` | `src/AmazonCloudformation/Errors/ListResourceScanResourcesError.cs` |

### ListStackInstanceResourceDrifts

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackInstanceResourceDrifts(ListStackInstanceResourceDriftsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStackInstanceResourceDriftsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStackInstanceResourceDriftsRequest` | `src/AmazonCloudformation/Requests/Operations/ListStackInstanceResourceDriftsRequest.cs` |
| `ActionListStackInstanceResourceDriftsRequest` | `src/AmazonCloudformation/Models/ActionListStackInstanceResourceDriftsRequest.cs` |
| `ListStackInstanceResourceDriftsError` | `src/AmazonCloudformation/Errors/ListStackInstanceResourceDriftsError.cs` |

### ListStackRefactorActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackRefactorActions(ListStackRefactorActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListStackRefactorActionsRequest` | `src/AmazonCloudformation/Requests/Operations/ListStackRefactorActionsRequest.cs` |
| `ActionListStackRefactorActionsRequest` | `src/AmazonCloudformation/Models/ActionListStackRefactorActionsRequest.cs` |

### ListStackSetAutoDeploymentTargets

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackSetAutoDeploymentTargets(ListStackSetAutoDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStackSetAutoDeploymentTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStackSetAutoDeploymentTargetsRequest` | `src/AmazonCloudformation/Requests/Operations/ListStackSetAutoDeploymentTargetsRequest.cs` |
| `ActionListStackSetAutoDeploymentTargetsRequest` | `src/AmazonCloudformation/Models/ActionListStackSetAutoDeploymentTargetsRequest.cs` |
| `ListStackSetAutoDeploymentTargetsError` | `src/AmazonCloudformation/Errors/ListStackSetAutoDeploymentTargetsError.cs` |

### ListStackSetOperationResults

- **Auth**: `options.Sigv4`
- **Signature**: `ListStackSetOperationResults(ListStackSetOperationResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStackSetOperationResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStackSetOperationResultsRequest` | `src/AmazonCloudformation/Requests/Operations/ListStackSetOperationResultsRequest.cs` |
| `ActionListStackSetOperationResultsRequest` | `src/AmazonCloudformation/Models/ActionListStackSetOperationResultsRequest.cs` |
| `ListStackSetOperationResultsError` | `src/AmazonCloudformation/Errors/ListStackSetOperationResultsError.cs` |

### ListTypeRegistrations

- **Auth**: `options.Sigv4`
- **Signature**: `ListTypeRegistrations(ListTypeRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTypeRegistrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTypeRegistrationsRequest` | `src/AmazonCloudformation/Requests/Operations/ListTypeRegistrationsRequest.cs` |
| `ActionListTypeRegistrationsRequest` | `src/AmazonCloudformation/Models/ActionListTypeRegistrationsRequest.cs` |
| `ListTypeRegistrationsError` | `src/AmazonCloudformation/Errors/ListTypeRegistrationsError.cs` |

### ListTypeVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListTypeVersions(ListTypeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTypeVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTypeVersionsRequest` | `src/AmazonCloudformation/Requests/Operations/ListTypeVersionsRequest.cs` |
| `ActionListTypeVersionsRequest` | `src/AmazonCloudformation/Models/ActionListTypeVersionsRequest.cs` |
| `ListTypeVersionsError` | `src/AmazonCloudformation/Errors/ListTypeVersionsError.cs` |

### PublishType

- **Auth**: `options.Sigv4`
- **Signature**: `PublishType(PublishTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PublishTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PublishTypeRequest` | `src/AmazonCloudformation/Requests/Operations/PublishTypeRequest.cs` |
| `ActionPublishTypeRequest` | `src/AmazonCloudformation/Models/ActionPublishTypeRequest.cs` |
| `PublishTypeError` | `src/AmazonCloudformation/Errors/PublishTypeError.cs` |

### RecordHandlerProgress

- **Auth**: `options.Sigv4`
- **Signature**: `RecordHandlerProgress(RecordHandlerProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RecordHandlerProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RecordHandlerProgressRequest` | `src/AmazonCloudformation/Requests/Operations/RecordHandlerProgressRequest.cs` |
| `ActionRecordHandlerProgressRequest` | `src/AmazonCloudformation/Models/ActionRecordHandlerProgressRequest.cs` |
| `RecordHandlerProgressError` | `src/AmazonCloudformation/Errors/RecordHandlerProgressError.cs` |

### RegisterPublisher

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterPublisher(RegisterPublisherRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterPublisherError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterPublisherRequest` | `src/AmazonCloudformation/Requests/Operations/RegisterPublisherRequest.cs` |
| `ActionRegisterPublisherRequest` | `src/AmazonCloudformation/Models/ActionRegisterPublisherRequest.cs` |
| `RegisterPublisherError` | `src/AmazonCloudformation/Errors/RegisterPublisherError.cs` |

### RollbackStack

- **Auth**: `options.Sigv4`
- **Signature**: `RollbackStack(RollbackStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RollbackStackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RollbackStackRequest` | `src/AmazonCloudformation/Requests/Operations/RollbackStackRequest.cs` |
| `ActionRollbackStackRequest` | `src/AmazonCloudformation/Models/ActionRollbackStackRequest.cs` |
| `RollbackStackError` | `src/AmazonCloudformation/Errors/RollbackStackError.cs` |

### SetStackPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `SetStackPolicy(SetStackPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SetStackPolicyRequest` | `src/AmazonCloudformation/Requests/Operations/SetStackPolicyRequest.cs` |
| `ActionSetStackPolicyRequest` | `src/AmazonCloudformation/Models/ActionSetStackPolicyRequest.cs` |

### SetTypeConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `SetTypeConfiguration(SetTypeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetTypeConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetTypeConfigurationRequest` | `src/AmazonCloudformation/Requests/Operations/SetTypeConfigurationRequest.cs` |
| `ActionSetTypeConfigurationRequest` | `src/AmazonCloudformation/Models/ActionSetTypeConfigurationRequest.cs` |
| `SetTypeConfigurationError` | `src/AmazonCloudformation/Errors/SetTypeConfigurationError.cs` |

### SetTypeDefaultVersion

- **Auth**: `options.Sigv4`
- **Signature**: `SetTypeDefaultVersion(SetTypeDefaultVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetTypeDefaultVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetTypeDefaultVersionRequest` | `src/AmazonCloudformation/Requests/Operations/SetTypeDefaultVersionRequest.cs` |
| `ActionSetTypeDefaultVersionRequest` | `src/AmazonCloudformation/Models/ActionSetTypeDefaultVersionRequest.cs` |
| `SetTypeDefaultVersionError` | `src/AmazonCloudformation/Errors/SetTypeDefaultVersionError.cs` |

### SignalResource

- **Auth**: `options.Sigv4`
- **Signature**: `SignalResource(SignalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SignalResourceRequest` | `src/AmazonCloudformation/Requests/Operations/SignalResourceRequest.cs` |
| `ActionSignalResourceRequest` | `src/AmazonCloudformation/Models/ActionSignalResourceRequest.cs` |

### UpdateTerminationProtection

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTerminationProtection(UpdateTerminationProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateTerminationProtectionRequest` | `src/AmazonCloudformation/Requests/Operations/UpdateTerminationProtectionRequest.cs` |
| `ActionUpdateTerminationProtectionRequest` | `src/AmazonCloudformation/Models/ActionUpdateTerminationProtectionRequest.cs` |

