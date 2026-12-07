# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloudformationClient](src/AmazonCloudformation/AmazonCloudformationClient.cs)

## Changesets

> Source: [Changesets](src/AmazonCloudformation/Api/Changesets.cs)

<details>
<summary><code>Task CreateChangeSet(CreateChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a list of changes that will be applied to a stack so that you can review the changes before executing them. You can create a change set for a stack that doesn't exist or an existing stack. If you create a change set for a stack that doesn't exist, the change set shows all of the resources that CloudFormation will create. If you create a change set for an existing stack, CloudFormation compares the stack's information with the information that you submit in the change set and lists the differences. Use change sets to understand which resources CloudFormation will create or change, and how it will change resources in an existing stack, before you create or update a stack. To create a change set for a stack that doesn't exist, for the ChangeSetType parameter, specify CREATE. To create a change set for an existing stack, specify UPDATE for the ChangeSetType parameter. To create a change set for an import operation, specify IMPORT for the ChangeSetType parameter. After the CreateChangeSet call successfully completes, CloudFormation starts creating the change set. To check the status of the change set or to review it, use the DescribeChangeSet action. When you are satisfied with

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Changesets.CreateChangeSet(new CreateChangeSetRequest
    {
        Body = new ActionCreateChangeSetRequest
        {
            StackName = "some example string",
            ChangeSetName = "some example string",
        },
    });
}
catch (ApiException<CreateChangeSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateChangeSetRequest](src/AmazonCloudformation/Requests/Changesets/CreateChangeSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[CreateChangeSetError](src/AmazonCloudformation/Errors/CreateChangeSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteChangeSet(DeleteChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified change set. Deleting change sets ensures that no one executes the wrong change set. If the call successfully completes, CloudFormation successfully deleted the change set. If IncludeNestedStacks specifies True during the creation of the nested change set, then DeleteChangeSet will delete all change sets that belong to the stacks hierarchy and will also delete all change sets for nested stacks with the status of REVIEW_IN_PROGRESS.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Changesets.DeleteChangeSet(new DeleteChangeSetRequest
    {
        Body = new ActionDeleteChangeSetRequest { ChangeSetName = "some example string" },
    });
}
catch (ApiException<DeleteChangeSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteChangeSetRequest](src/AmazonCloudformation/Requests/Changesets/DeleteChangeSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeleteChangeSetError](src/AmazonCloudformation/Errors/DeleteChangeSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeChangeSet(DescribeChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the inputs for the change set and a list of changes that CloudFormation will make if you execute the change set. For more information, see Update CloudFormation stacks using change sets in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Changesets.DescribeChangeSet(new DescribeChangeSetRequest
    {
        Body = new ActionDescribeChangeSetRequest { ChangeSetName = "some example string" },
    });
}
catch (ApiException<DescribeChangeSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeChangeSetRequest](src/AmazonCloudformation/Requests/Changesets/DescribeChangeSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeChangeSetError](src/AmazonCloudformation/Errors/DescribeChangeSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExecuteChangeSet(ExecuteChangeSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a stack using the input information that was provided when the specified change set was created. After the call successfully completes, CloudFormation starts updating the stack. Use the DescribeStacks action to view the status of the update. When you execute a change set, CloudFormation deletes all other change sets associated with the stack because they aren't valid for the updated stack. If a stack policy is associated with the stack, CloudFormation enforces the policy during the update. You can't specify a temporary stack policy that overrides the current policy. To create a change set for the entire stack hierarchy, IncludeNestedStacks must have been set to True.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Changesets.ExecuteChangeSet(new ExecuteChangeSetRequest
    {
        Body = new ActionExecuteChangeSetRequest { ChangeSetName = "some example string" },
    });
}
catch (ApiException<ExecuteChangeSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteChangeSetRequest](src/AmazonCloudformation/Requests/Changesets/ExecuteChangeSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ExecuteChangeSetError](src/AmazonCloudformation/Errors/ExecuteChangeSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListChangeSets(ListChangeSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the ID and status of each active change set for a stack. For example, CloudFormation lists change sets that are in the CREATE_IN_PROGRESS or CREATE_PENDING state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Changesets.ListChangeSets(new ListChangeSetsRequest
    {
        Body = new ActionListChangeSetsRequest { StackName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListChangeSetsRequest](src/AmazonCloudformation/Requests/Changesets/ListChangeSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GeneratedTemplate

> Source: [GeneratedTemplate](src/AmazonCloudformation/Api/GeneratedTemplate.cs)

<details>
<summary><code>Task CreateGeneratedTemplate(CreateGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a template from existing resources that are not already managed with CloudFormation. You can check the status of the template generation using the DescribeGeneratedTemplate API action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GeneratedTemplate.CreateGeneratedTemplate(new CreateGeneratedTemplateRequest
    {
        Body = new ActionCreateGeneratedTemplateRequest { GeneratedTemplateName = "some example string" },
    });
}
catch (ApiException<CreateGeneratedTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGeneratedTemplateRequest](src/AmazonCloudformation/Requests/GeneratedTemplate/CreateGeneratedTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[CreateGeneratedTemplateError](src/AmazonCloudformation/Errors/CreateGeneratedTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGeneratedTemplate(DeleteGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deleted a generated template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GeneratedTemplate.DeleteGeneratedTemplate(new DeleteGeneratedTemplateRequest
    {
        Body = new ActionDeleteGeneratedTemplateRequest { GeneratedTemplateName = "some example string" },
    });
}
catch (ApiException<DeleteGeneratedTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGeneratedTemplateRequest](src/AmazonCloudformation/Requests/GeneratedTemplate/DeleteGeneratedTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeleteGeneratedTemplateError](src/AmazonCloudformation/Errors/DeleteGeneratedTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGeneratedTemplate(DescribeGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a generated template. The output includes details about the progress of the creation of a generated template started by a CreateGeneratedTemplate API action or the update of a generated template started with an UpdateGeneratedTemplate API action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GeneratedTemplate.DescribeGeneratedTemplate(new DescribeGeneratedTemplateRequest
    {
        Body = new ActionDescribeGeneratedTemplateRequest { GeneratedTemplateName = "some example string" },
    });
}
catch (ApiException<DescribeGeneratedTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGeneratedTemplateRequest](src/AmazonCloudformation/Requests/GeneratedTemplate/DescribeGeneratedTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeGeneratedTemplateError](src/AmazonCloudformation/Errors/DescribeGeneratedTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGeneratedTemplate(GetGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a generated template. If the template is in an InProgress or Pending status then the template returned will be the template when the template was last in a Complete status. If the template has not yet been in a Complete status then an empty template will be returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GeneratedTemplate.GetGeneratedTemplate(new GetGeneratedTemplateRequest
    {
        Body = new ActionGetGeneratedTemplateRequest { GeneratedTemplateName = "some example string" },
    });
}
catch (ApiException<GetGeneratedTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGeneratedTemplateRequest](src/AmazonCloudformation/Requests/GeneratedTemplate/GetGeneratedTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[GetGeneratedTemplateError](src/AmazonCloudformation/Errors/GetGeneratedTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGeneratedTemplates(ListGeneratedTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your generated templates in this Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GeneratedTemplate.ListGeneratedTemplates(new ListGeneratedTemplatesRequest
    {
        Body = new ActionListGeneratedTemplatesRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGeneratedTemplatesRequest](src/AmazonCloudformation/Requests/GeneratedTemplate/ListGeneratedTemplatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGeneratedTemplate(UpdateGeneratedTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a generated template. This can be used to change the name, add and remove resources, refresh resources, and change the DeletionPolicy and UpdateReplacePolicy settings. You can check the status of the update to the generated template using the DescribeGeneratedTemplate API action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GeneratedTemplate.UpdateGeneratedTemplate(new UpdateGeneratedTemplateRequest
    {
        Body = new ActionUpdateGeneratedTemplateRequest { GeneratedTemplateName = "some example string" },
    });
}
catch (ApiException<UpdateGeneratedTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGeneratedTemplateRequest](src/AmazonCloudformation/Requests/GeneratedTemplate/UpdateGeneratedTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[UpdateGeneratedTemplateError](src/AmazonCloudformation/Errors/UpdateGeneratedTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloudformation/Api/Operations.cs)

<details>
<summary><code>Task ActivateOrganizationsAccess(ActivateOrganizationsAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activate trusted access with Organizations. With trusted access between StackSets and Organizations activated, the management account has permissions to create and manage StackSets for your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ActivateOrganizationsAccess(new ActivateOrganizationsAccessRequest
    {
        Body = new ActionActivateOrganizationsAccessRequest(),
    });
}
catch (ApiException<ActivateOrganizationsAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivateOrganizationsAccessRequest](src/AmazonCloudformation/Requests/Operations/ActivateOrganizationsAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ActivateOrganizationsAccessError](src/AmazonCloudformation/Errors/ActivateOrganizationsAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ActivateType(ActivateTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates a public third-party extension, such as a resource or module, to make it available for use in stack templates in your current account and Region. It can also create CloudFormation Hooks, which allow you to evaluate resource configurations before CloudFormation provisions them. Hooks integrate with both CloudFormation and Cloud Control API operations. After you activate an extension, you can use SetTypeConfiguration to set specific properties for the extension. To see which extensions have been activated, use ListTypes. To see configuration details for an extension, use DescribeType. For more information, see Activate a third-party public extension in your account in the CloudFormation User Guide. For information about creating Hooks, see the CloudFormation Hooks User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ActivateType(new ActivateTypeRequest { Body = new ActionActivateTypeRequest() });
}
catch (ApiException<ActivateTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivateTypeRequest](src/AmazonCloudformation/Requests/Operations/ActivateTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ActivateTypeError](src/AmazonCloudformation/Errors/ActivateTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchDescribeTypeConfigurations(BatchDescribeTypeConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns configuration data for the specified CloudFormation extensions, from the CloudFormation registry in your current account and Region. For more information, see Edit configuration data for extensions in your account in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.BatchDescribeTypeConfigurations(new BatchDescribeTypeConfigurationsRequest
    {
        Body = new ActionBatchDescribeTypeConfigurationsRequest
        {
            TypeConfigurationIdentifiers = [new TypeConfigurationIdentifier()],
        },
    });
}
catch (ApiException<BatchDescribeTypeConfigurationsApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDescribeTypeConfigurationsRequest](src/AmazonCloudformation/Requests/Operations/BatchDescribeTypeConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[BatchDescribeTypeConfigurationsApiError](src/AmazonCloudformation/Errors/BatchDescribeTypeConfigurationsApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CancelUpdateStack(CancelUpdateStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an update on the specified stack. If the call completes successfully, the stack rolls back the update and reverts to the previous stack configuration. You can cancel only stacks that are in the UPDATE_IN_PROGRESS state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CancelUpdateStack(new CancelUpdateStackRequest
    {
        Body = new ActionCancelUpdateStackRequest { StackName = "some example string" },
    });
}
catch (ApiException<CancelUpdateStackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelUpdateStackRequest](src/AmazonCloudformation/Requests/Operations/CancelUpdateStackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[CancelUpdateStackError](src/AmazonCloudformation/Errors/CancelUpdateStackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ContinueUpdateRollback(ContinueUpdateRollbackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Continues rolling back a stack from UPDATE_ROLLBACK_FAILED to UPDATE_ROLLBACK_COMPLETE state. Depending on the cause of the failure, you can manually fix the error and continue the rollback. By continuing the rollback, you can return your stack to a working state (the UPDATE_ROLLBACK_COMPLETE state) and then try to update the stack again. A stack enters the UPDATE_ROLLBACK_FAILED state when CloudFormation can't roll back all changes after a failed stack update. For example, this might occur when a stack attempts to roll back to an old database that was deleted outside of CloudFormation. Because CloudFormation doesn't know the instance was deleted, it assumes the instance still exists and attempts to roll back to it, causing the update rollback to fail. For more information, see Continue rolling back an update in the CloudFormation User Guide. For information for troubleshooting a failed update rollback, see Update rollback failed. ForceRollback and ResourcesToSkip are mutually exclusive. For details, see ContinueUpdateRollbackInput$ForceRollback.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ContinueUpdateRollback(new ContinueUpdateRollbackRequest
    {
        Body = new ActionContinueUpdateRollbackRequest { StackName = "some example string" },
    });
}
catch (ApiException<ContinueUpdateRollbackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContinueUpdateRollbackRequest](src/AmazonCloudformation/Requests/Operations/ContinueUpdateRollbackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ContinueUpdateRollbackError](src/AmazonCloudformation/Errors/ContinueUpdateRollbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeactivateOrganizationsAccess(DeactivateOrganizationsAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates trusted access with Organizations. If trusted access is deactivated, the management account does not have permissions to create and manage service-managed StackSets for your organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeactivateOrganizationsAccess(new DeactivateOrganizationsAccessRequest
    {
        Body = new ActionDeactivateOrganizationsAccessRequest(),
    });
}
catch (ApiException<DeactivateOrganizationsAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivateOrganizationsAccessRequest](src/AmazonCloudformation/Requests/Operations/DeactivateOrganizationsAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeactivateOrganizationsAccessError](src/AmazonCloudformation/Errors/DeactivateOrganizationsAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeactivateType(DeactivateTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates a public third-party extension, such as a resource or module, or a CloudFormation Hook when you no longer use it. Deactivating an extension deletes the configuration details that are associated with it. To temporarily disable a CloudFormation Hook instead, you can use SetTypeConfiguration. Once deactivated, an extension can't be used in any CloudFormation operation. This includes stack update operations where the stack template includes the extension, even if no updates are being made to the extension. In addition, deactivated extensions aren't automatically updated if a new version of the extension is released. To see which extensions are currently activated, use ListTypes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeactivateType(new DeactivateTypeRequest { Body = new ActionDeactivateTypeRequest() });
}
catch (ApiException<DeactivateTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivateTypeRequest](src/AmazonCloudformation/Requests/Operations/DeactivateTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeactivateTypeError](src/AmazonCloudformation/Errors/DeactivateTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccountLimits(DescribeAccountLimitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves your account's CloudFormation limits, such as the maximum number of stacks that you can create in your account. For more information about account limits, see Understand CloudFormation quotas in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAccountLimits(new DescribeAccountLimitsRequest
    {
        Body = new ActionDescribeAccountLimitsRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountLimitsRequest](src/AmazonCloudformation/Requests/Operations/DescribeAccountLimitsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeChangeSetHooks(DescribeChangeSetHooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Hook-related information for the change set and a list of changes that CloudFormation makes when you run the change set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeChangeSetHooks(new DescribeChangeSetHooksRequest
    {
        Body = new ActionDescribeChangeSetHooksRequest { ChangeSetName = "some example string" },
    });
}
catch (ApiException<DescribeChangeSetHooksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeChangeSetHooksRequest](src/AmazonCloudformation/Requests/Operations/DescribeChangeSetHooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeChangeSetHooksError](src/AmazonCloudformation/Errors/DescribeChangeSetHooksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns CloudFormation events based on flexible query criteria. Groups events by operation ID, enabling you to focus on individual stack operations during deployment. An operation is any action performed on a stack, including stack lifecycle actions (Create, Update, Delete, Rollback), change set creation, nested stack creation, and automatic rollbacks triggered by failures. Each operation has a unique identifier (Operation ID) and represents a discrete change attempt on the stack. Returns different types of events including: Progress events - Status updates during stack operation execution. Validation errors - Failures from CloudFormation Early Validations. Provisioning errors - Resource creation and update failures. Hook invocation errors - Failures from CloudFormation Hook during stack operations. One of ChangeSetName, OperationId or StackName must be specified as input.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEvents(new DescribeEventsRequest { Body = new ActionDescribeEventsRequest() });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventsRequest](src/AmazonCloudformation/Requests/Operations/DescribeEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeOrganizationsAccess(DescribeOrganizationsAccessRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the account's OrganizationAccess status. This API can be called either by the management account or the delegated administrator by using the CallAs parameter. This API can also be called without the CallAs parameter by the management account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeOrganizationsAccess(new DescribeOrganizationsAccessRequest
    {
        Body = new ActionDescribeOrganizationsAccessRequest(),
    });
}
catch (ApiException<DescribeOrganizationsAccessError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeOrganizationsAccessRequest](src/AmazonCloudformation/Requests/Operations/DescribeOrganizationsAccessRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeOrganizationsAccessError](src/AmazonCloudformation/Errors/DescribeOrganizationsAccessError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePublisher(DescribePublisherRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a CloudFormation extension publisher. If you don't supply a PublisherId, and you have registered as an extension publisher, DescribePublisher returns information about your own publisher account. For more information about registering as a publisher, see: RegisterPublisher Publishing extensions to make them available for public use in the CloudFormation Command Line Interface (CLI) User Guide

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribePublisher(new DescribePublisherRequest
    {
        Body = new ActionDescribePublisherRequest(),
    });
}
catch (ApiException<DescribePublisherError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePublisherRequest](src/AmazonCloudformation/Requests/Operations/DescribePublisherRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribePublisherError](src/AmazonCloudformation/Errors/DescribePublisherError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStackDriftDetectionStatus(DescribeStackDriftDetectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a stack drift detection operation. A stack drift detection operation detects whether a stack's actual configuration differs, or has drifted, from its expected configuration, as defined in the stack template and any values specified as template parameters. A stack is considered to have drifted if one or more of its resources have drifted. For more information about stack and resource drift, see Detect unmanaged configuration changes to stacks and resources with drift detection. Use DetectStackDrift to initiate a stack drift detection operation. DetectStackDrift returns a StackDriftDetectionId you can use to monitor the progress of the operation using DescribeStackDriftDetectionStatus. Once the drift detection operation has completed, use DescribeStackResourceDrifts to return drift information about the stack and its resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeStackDriftDetectionStatus(new DescribeStackDriftDetectionStatusRequest
    {
        Body = new ActionDescribeStackDriftDetectionStatusRequest { StackDriftDetectionId = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackDriftDetectionStatusRequest](src/AmazonCloudformation/Requests/Operations/DescribeStackDriftDetectionStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStackEvents(DescribeStackEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all stack related events for a specified stack in reverse chronological order. For more information about a stack's event history, see Understand CloudFormation stack creation events in the CloudFormation User Guide. You can list events for stacks that have failed to create or have been deleted by specifying the unique stack identifier (stack ID).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeStackEvents(new DescribeStackEventsRequest
    {
        Body = new ActionDescribeStackEventsRequest { StackName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackEventsRequest](src/AmazonCloudformation/Requests/Operations/DescribeStackEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStackResource(DescribeStackResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a description of the specified resource in the specified stack. For deleted stacks, DescribeStackResource returns resource information for up to 90 days after the stack has been deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeStackResource(new DescribeStackResourceRequest
    {
        Body = new ActionDescribeStackResourceRequest
        {
            StackName = "some example string",
            LogicalResourceId = "some example string",
        },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackResourceRequest](src/AmazonCloudformation/Requests/Operations/DescribeStackResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStackResourceDrifts(DescribeStackResourceDriftsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns drift information for the resources that have been checked for drift in the specified stack. This includes actual and expected configuration values for resources where CloudFormation detects configuration drift. For a given stack, there will be one StackResourceDrift for each stack resource that has been checked for drift. Resources that haven't yet been checked for drift aren't included. Resources that don't currently support drift detection aren't checked, and so not included. For a list of resources that support drift detection, see Resource type support for imports and drift detection. Use DetectStackResourceDrift to detect drift on individual resources, or DetectStackDrift to detect drift on all supported resources for a given stack.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeStackResourceDrifts(new DescribeStackResourceDriftsRequest
    {
        Body = new ActionDescribeStackResourceDriftsRequest { StackName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackResourceDriftsRequest](src/AmazonCloudformation/Requests/Operations/DescribeStackResourceDriftsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTypeRegistration(DescribeTypeRegistrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an extension's registration, including its current status and type and version identifiers. When you initiate a registration request using RegisterType, you can then use DescribeTypeRegistration to monitor the progress of that registration request. Once the registration request has completed, use DescribeType to return detailed information about an extension.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeTypeRegistration(new DescribeTypeRegistrationRequest
    {
        Body = new ActionDescribeTypeRegistrationRequest { RegistrationToken = "some example string" },
    });
}
catch (ApiException<DescribeTypeRegistrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTypeRegistrationRequest](src/AmazonCloudformation/Requests/Operations/DescribeTypeRegistrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeTypeRegistrationError](src/AmazonCloudformation/Errors/DescribeTypeRegistrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetectStackDrift(DetectStackDriftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detects whether a stack's actual configuration differs, or has drifted, from its expected configuration, as defined in the stack template and any values specified as template parameters. For each resource in the stack that supports drift detection, CloudFormation compares the actual configuration of the resource with its expected template configuration. Only resource properties explicitly defined in the stack template are checked for drift. A stack is considered to have drifted if one or more of its resources differ from their expected template configurations. For more information, see Detect unmanaged configuration changes to stacks and resources with drift detection. Use DetectStackDrift to detect drift on all supported resources for a given stack, or DetectStackResourceDrift to detect drift on individual resources. For a list of stack resources that currently support drift detection, see Resource type support for imports and drift detection. DetectStackDrift can take up to several minutes, depending on the number of resources contained within the stack. Use DescribeStackDriftDetectionStatus to monitor the progress of a detect stack drift operation. Once the drift detection opera

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DetectStackDrift(new DetectStackDriftRequest
    {
        Body = new ActionDetectStackDriftRequest { StackName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetectStackDriftRequest](src/AmazonCloudformation/Requests/Operations/DetectStackDriftRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetectStackResourceDrift(DetectStackResourceDriftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about whether a resource's actual configuration differs, or has drifted, from its expected configuration, as defined in the stack template and any values specified as template parameters. This information includes actual and expected property values for resources in which CloudFormation detects drift. Only resource properties explicitly defined in the stack template are checked for drift. For more information about stack and resource drift, see Detect unmanaged configuration changes to stacks and resources with drift detection. Use DetectStackResourceDrift to detect drift on individual resources, or DetectStackDrift to detect drift on all resources in a given stack that support drift detection. Resources that don't currently support drift detection can't be checked. For a list of resources that support drift detection, see Resource type support for imports and drift detection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DetectStackResourceDrift(new DetectStackResourceDriftRequest
    {
        Body = new ActionDetectStackResourceDriftRequest
        {
            StackName = "some example string",
            LogicalResourceId = "some example string",
        },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetectStackResourceDriftRequest](src/AmazonCloudformation/Requests/Operations/DetectStackResourceDriftRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DetectStackSetDrift(DetectStackSetDriftRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Detect drift on a StackSet. When CloudFormation performs drift detection on a StackSet, it performs drift detection on the stack associated with each stack instance in the StackSet. For more information, see Performing drift detection on CloudFormation StackSets. DetectStackSetDrift returns the OperationId of the StackSet drift detection operation. Use this operation id with DescribeStackSetOperation to monitor the progress of the drift detection operation. The drift detection operation may take some time, depending on the number of stack instances included in the StackSet, in addition to the number of resources included in each stack. Once the operation has completed, use the following actions to return drift information: Use DescribeStackSet to return detailed information about the stack set, including detailed information about the last completed drift operation performed on the StackSet. (Information about drift operations that are in progress isn't included.) Use ListStackInstances to return a list of stack instances belonging to the StackSet, including the drift status and last drift time checked of each instance. Use DescribeStackInstance to return detailed information about

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DetectStackSetDrift(new DetectStackSetDriftRequest
    {
        Body = new ActionDetectStackSetDriftRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<DetectStackSetDriftError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DetectStackSetDriftRequest](src/AmazonCloudformation/Requests/Operations/DetectStackSetDriftRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DetectStackSetDriftError](src/AmazonCloudformation/Errors/DetectStackSetDriftError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EstimateTemplateCost(EstimateTemplateCostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the estimated monthly cost of a template. The return value is an Amazon Web Services Simple Monthly Calculator URL with a query string that describes the resources required to run the template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EstimateTemplateCost(new EstimateTemplateCostRequest
    {
        Body = new ActionEstimateTemplateCostRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EstimateTemplateCostRequest](src/AmazonCloudformation/Requests/Operations/EstimateTemplateCostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetHookResult(GetHookResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information and remediation guidance for a Hook invocation result. If the Hook uses a KMS key to encrypt annotations, callers of the GetHookResult operation must have kms:Decrypt permissions. For more information, see KMS key policy and permissions for encrypting CloudFormation Hooks results at rest in the CloudFormation Hooks User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetHookResult(new GetHookResultRequest { Body = new ActionGetHookResultRequest() });
}
catch (ApiException<GetHookResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHookResultRequest](src/AmazonCloudformation/Requests/Operations/GetHookResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[GetHookResultError](src/AmazonCloudformation/Errors/GetHookResultError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetStackPolicy(GetStackPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stack policy for a specified stack. If a stack doesn't have a policy, a null value is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetStackPolicy(new GetStackPolicyRequest
    {
        Body = new ActionGetStackPolicyRequest { StackName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStackPolicyRequest](src/AmazonCloudformation/Requests/Operations/GetStackPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTemplateSummary(GetTemplateSummaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a new or existing template. The GetTemplateSummary action is useful for viewing parameter information, such as default parameter values and parameter types, before you create or update a stack or StackSet. You can use the GetTemplateSummary action when you submit a template, or you can get template information for a StackSet, or a running or deleted stack. For deleted stacks, GetTemplateSummary returns the template information for up to 90 days after the stack has been deleted. If the template doesn't exist, a ValidationError is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetTemplateSummary(new GetTemplateSummaryRequest
    {
        Body = new ActionGetTemplateSummaryRequest(),
    });
}
catch (ApiException<GetTemplateSummaryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemplateSummaryRequest](src/AmazonCloudformation/Requests/Operations/GetTemplateSummaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[GetTemplateSummaryError](src/AmazonCloudformation/Errors/GetTemplateSummaryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListExports(ListExportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all exported output values in the account and Region in which you call this action. Use this action to see the exported output values that you can import into other stacks. To import values, use the Fn::ImportValue function. For more information, see Get exported outputs from a deployed CloudFormation stack.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListExports(new ListExportsRequest { Body = new ActionListExportsRequest() });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListExportsRequest](src/AmazonCloudformation/Requests/Operations/ListExportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListHookResults(ListHookResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summaries of invoked Hooks. For more information, see View invocation summaries for CloudFormation Hooks in the CloudFormation Hooks User Guide. This operation supports the following parameter combinations: No parameters: Returns all Hook invocation summaries. TypeArn only: Returns summaries for a specific Hook. TypeArn and Status: Returns summaries for a specific Hook filtered by status. TargetId and TargetType: Returns summaries for a specific Hook invocation target.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListHookResults(new ListHookResultsRequest { Body = new ActionListHookResultsRequest() });
}
catch (ApiException<ListHookResultsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHookResultsRequest](src/AmazonCloudformation/Requests/Operations/ListHookResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListHookResultsError](src/AmazonCloudformation/Errors/ListHookResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListImports(ListImportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all stacks that are importing an exported output value. To modify or remove an exported output value, first use this action to see which stacks are using it. To see the exported output values in your account, see ListExports. For more information about importing an exported output value, see the Fn::ImportValue function.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListImports(new ListImportsRequest
    {
        Body = new ActionListImportsRequest { ExportName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportsRequest](src/AmazonCloudformation/Requests/Operations/ListImportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResourceScanRelatedResources(ListResourceScanRelatedResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the related resources for a list of resources from a resource scan. The response indicates whether each returned resource is already managed by CloudFormation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListResourceScanRelatedResources(new ListResourceScanRelatedResourcesRequest
    {
        Body = new ActionListResourceScanRelatedResourcesRequest
        {
            ResourceScanId = "some example string",
            Resources = [
                new ScannedResourceIdentifier
                {
                    ResourceType = "some example string",
                    ResourceIdentifier = new Dictionary<string, string> { ["key"] = "some example string" },
                },
            ],
        },
    });
}
catch (ApiException<ListResourceScanRelatedResourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceScanRelatedResourcesRequest](src/AmazonCloudformation/Requests/Operations/ListResourceScanRelatedResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListResourceScanRelatedResourcesError](src/AmazonCloudformation/Errors/ListResourceScanRelatedResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResourceScanResources(ListResourceScanResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the resources from a resource scan. The results can be filtered by resource identifier, resource type prefix, tag key, and tag value. Only resources that match all specified filters are returned. The response indicates whether each returned resource is already managed by CloudFormation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListResourceScanResources(new ListResourceScanResourcesRequest
    {
        Body = new ActionListResourceScanResourcesRequest { ResourceScanId = "some example string" },
    });
}
catch (ApiException<ListResourceScanResourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceScanResourcesRequest](src/AmazonCloudformation/Requests/Operations/ListResourceScanResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListResourceScanResourcesError](src/AmazonCloudformation/Errors/ListResourceScanResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackInstanceResourceDrifts(ListStackInstanceResourceDriftsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns drift information for resources in a stack instance. ListStackInstanceResourceDrifts returns drift information for the most recent drift detection operation. If an operation is in progress, it may only return partial results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListStackInstanceResourceDrifts(new ListStackInstanceResourceDriftsRequest
    {
        Body = new ActionListStackInstanceResourceDriftsRequest
        {
            StackSetName = "some example string",
            StackInstanceAccount = "some example string",
            StackInstanceRegion = "some example string",
            OperationId = "some example string",
        },
    });
}
catch (ApiException<ListStackInstanceResourceDriftsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackInstanceResourceDriftsRequest](src/AmazonCloudformation/Requests/Operations/ListStackInstanceResourceDriftsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListStackInstanceResourceDriftsError](src/AmazonCloudformation/Errors/ListStackInstanceResourceDriftsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackRefactorActions(ListStackRefactorActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the stack refactor actions that will be taken after calling the ExecuteStackRefactor action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListStackRefactorActions(new ListStackRefactorActionsRequest
    {
        Body = new ActionListStackRefactorActionsRequest { StackRefactorId = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackRefactorActionsRequest](src/AmazonCloudformation/Requests/Operations/ListStackRefactorActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackSetAutoDeploymentTargets(ListStackSetAutoDeploymentTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about deployment targets for a StackSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListStackSetAutoDeploymentTargets(new ListStackSetAutoDeploymentTargetsRequest
    {
        Body = new ActionListStackSetAutoDeploymentTargetsRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<ListStackSetAutoDeploymentTargetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackSetAutoDeploymentTargetsRequest](src/AmazonCloudformation/Requests/Operations/ListStackSetAutoDeploymentTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListStackSetAutoDeploymentTargetsError](src/AmazonCloudformation/Errors/ListStackSetAutoDeploymentTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackSetOperationResults(ListStackSetOperationResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about the results of a StackSet operation. This API provides eventually consistent reads meaning it may take some time but will eventually return the most up-to-date data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListStackSetOperationResults(new ListStackSetOperationResultsRequest
    {
        Body = new ActionListStackSetOperationResultsRequest
        {
            StackSetName = "some example string",
            OperationId = "some example string",
        },
    });
}
catch (ApiException<ListStackSetOperationResultsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackSetOperationResultsRequest](src/AmazonCloudformation/Requests/Operations/ListStackSetOperationResultsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListStackSetOperationResultsError](src/AmazonCloudformation/Errors/ListStackSetOperationResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTypeRegistrations(ListTypeRegistrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of registration tokens for the specified extension(s).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTypeRegistrations(new ListTypeRegistrationsRequest
    {
        Body = new ActionListTypeRegistrationsRequest(),
    });
}
catch (ApiException<ListTypeRegistrationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTypeRegistrationsRequest](src/AmazonCloudformation/Requests/Operations/ListTypeRegistrationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListTypeRegistrationsError](src/AmazonCloudformation/Errors/ListTypeRegistrationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTypeVersions(ListTypeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about the versions of an extension.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTypeVersions(new ListTypeVersionsRequest
    {
        Body = new ActionListTypeVersionsRequest(),
    });
}
catch (ApiException<ListTypeVersionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTypeVersionsRequest](src/AmazonCloudformation/Requests/Operations/ListTypeVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListTypeVersionsError](src/AmazonCloudformation/Errors/ListTypeVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PublishType(PublishTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes the specified extension to the CloudFormation registry as a public extension in this Region. Public extensions are available for use by all CloudFormation users. For more information about publishing extensions, see Publishing extensions to make them available for public use in the CloudFormation Command Line Interface (CLI) User Guide. To publish an extension, you must be registered as a publisher with CloudFormation. For more information, see RegisterPublisher.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PublishType(new PublishTypeRequest { Body = new ActionPublishTypeRequest() });
}
catch (ApiException<PublishTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PublishTypeRequest](src/AmazonCloudformation/Requests/Operations/PublishTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[PublishTypeError](src/AmazonCloudformation/Errors/PublishTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RecordHandlerProgress(RecordHandlerProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reports progress of a resource handler to CloudFormation. Reserved for use by the CloudFormation CLI. Don't use this API in your code.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RecordHandlerProgress(new RecordHandlerProgressRequest
    {
        Body = new ActionRecordHandlerProgressRequest
        {
            BearerToken = "some example string",
            OperationStatus = OperationStatusPending.Pending,
        },
    });
}
catch (ApiException<RecordHandlerProgressError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RecordHandlerProgressRequest](src/AmazonCloudformation/Requests/Operations/RecordHandlerProgressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RecordHandlerProgressError](src/AmazonCloudformation/Errors/RecordHandlerProgressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterPublisher(RegisterPublisherRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers your account as a publisher of public extensions in the CloudFormation registry. Public extensions are available for use by all CloudFormation users. This publisher ID applies to your account in all Amazon Web Services Regions. For information about requirements for registering as a public extension publisher, see Prerequisite: Registering your account to publish CloudFormation extensions in the CloudFormation Command Line Interface (CLI) User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RegisterPublisher(new RegisterPublisherRequest
    {
        Body = new ActionRegisterPublisherRequest(),
    });
}
catch (ApiException<RegisterPublisherError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterPublisherRequest](src/AmazonCloudformation/Requests/Operations/RegisterPublisherRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RegisterPublisherError](src/AmazonCloudformation/Errors/RegisterPublisherError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RollbackStack(RollbackStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

When specifying RollbackStack, you preserve the state of previously provisioned resources when an operation fails. You can check the status of the stack through the DescribeStacks operation. Rolls back the specified stack to the last known stable state from CREATE_FAILED or UPDATE_FAILED stack statuses. This operation will delete a stack if it doesn't contain a last known stable state. A last known stable state includes any status in a *_COMPLETE. This includes the following stack statuses. CREATE_COMPLETE UPDATE_COMPLETE UPDATE_ROLLBACK_COMPLETE IMPORT_COMPLETE IMPORT_ROLLBACK_COMPLETE

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RollbackStack(new RollbackStackRequest
    {
        Body = new ActionRollbackStackRequest { StackName = "some example string" },
    });
}
catch (ApiException<RollbackStackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RollbackStackRequest](src/AmazonCloudformation/Requests/Operations/RollbackStackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RollbackStackError](src/AmazonCloudformation/Errors/RollbackStackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetStackPolicy(SetStackPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets a stack policy for a specified stack.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetStackPolicy(new SetStackPolicyRequest
    {
        Body = new ActionSetStackPolicyRequest { StackName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetStackPolicyRequest](src/AmazonCloudformation/Requests/Operations/SetStackPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetTypeConfiguration(SetTypeConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specifies the configuration data for a CloudFormation extension, such as a resource or Hook, in the given account and Region. For more information, see Edit configuration data for extensions in your account in the CloudFormation User Guide. To view the current configuration data for an extension, refer to the ConfigurationSchema element of DescribeType. It's strongly recommended that you use dynamic references to restrict sensitive configuration definitions, such as third-party credentials. For more information, see Specify values stored in other services using dynamic references in the CloudFormation User Guide. For more information about setting the configuration data for resource types, see Defining the account-level configuration of an extension in the CloudFormation Command Line Interface (CLI) User Guide. For more information about setting the configuration data for Hooks, see the CloudFormation Hooks User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetTypeConfiguration(new SetTypeConfigurationRequest
    {
        Body = new ActionSetTypeConfigurationRequest { Configuration = "some example string" },
    });
}
catch (ApiException<SetTypeConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetTypeConfigurationRequest](src/AmazonCloudformation/Requests/Operations/SetTypeConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[SetTypeConfigurationError](src/AmazonCloudformation/Errors/SetTypeConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetTypeDefaultVersion(SetTypeDefaultVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specify the default version of an extension. The default version of an extension will be used in CloudFormation operations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetTypeDefaultVersion(new SetTypeDefaultVersionRequest
    {
        Body = new ActionSetTypeDefaultVersionRequest(),
    });
}
catch (ApiException<SetTypeDefaultVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetTypeDefaultVersionRequest](src/AmazonCloudformation/Requests/Operations/SetTypeDefaultVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[SetTypeDefaultVersionError](src/AmazonCloudformation/Errors/SetTypeDefaultVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SignalResource(SignalResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a signal to the specified resource with a success or failure status. You can use the SignalResource operation in conjunction with a creation policy or update policy. CloudFormation doesn't proceed with a stack creation or update until resources receive the required number of signals or the timeout period is exceeded. The SignalResource operation is useful in cases where you want to send signals from anywhere other than an Amazon EC2 instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SignalResource(new SignalResourceRequest
    {
        Body = new ActionSignalResourceRequest
        {
            StackName = "some example string",
            LogicalResourceId = "some example string",
            UniqueId = "some example string",
            Status = StatusSuccess.Success,
        },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SignalResourceRequest](src/AmazonCloudformation/Requests/Operations/SignalResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTerminationProtection(UpdateTerminationProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates termination protection for the specified stack. If a user attempts to delete a stack with termination protection enabled, the operation fails and the stack remains unchanged. For more information, see Protect a CloudFormation stack from being deleted in the CloudFormation User Guide. For nested stacks, termination protection is set on the root stack and can't be changed directly on the nested stack.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateTerminationProtection(new UpdateTerminationProtectionRequest
    {
        Body = new ActionUpdateTerminationProtectionRequest
        {
            EnableTerminationProtection = true,
            StackName = "some example string",
        },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTerminationProtectionRequest](src/AmazonCloudformation/Requests/Operations/UpdateTerminationProtectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourceScan

> Source: [ResourceScan](src/AmazonCloudformation/Api/ResourceScan.cs)

<details>
<summary><code>Task DescribeResourceScan(DescribeResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes details of a resource scan.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceScan.DescribeResourceScan(new DescribeResourceScanRequest
    {
        Body = new ActionDescribeResourceScanRequest { ResourceScanId = "some example string" },
    });
}
catch (ApiException<DescribeResourceScanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeResourceScanRequest](src/AmazonCloudformation/Requests/ResourceScan/DescribeResourceScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeResourceScanError](src/AmazonCloudformation/Errors/DescribeResourceScanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResourceScans(ListResourceScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the resource scans from newest to oldest. By default it will return up to 10 resource scans.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceScan.ListResourceScans(new ListResourceScansRequest
    {
        Body = new ActionListResourceScansRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceScansRequest](src/AmazonCloudformation/Requests/ResourceScan/ListResourceScansRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartResourceScan(StartResourceScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a scan of the resources in this account in this Region. You can the status of a scan using the ListResourceScans API action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceScan.StartResourceScan(new StartResourceScanRequest
    {
        Body = new ActionStartResourceScanRequest(),
    });
}
catch (ApiException<StartResourceScanError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartResourceScanRequest](src/AmazonCloudformation/Requests/ResourceScan/StartResourceScanRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[StartResourceScanError](src/AmazonCloudformation/Errors/StartResourceScanError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Resources

> Source: [Resources](src/AmazonCloudformation/Api/Resources.cs)

<details>
<summary><code>Task DescribeStackResources(DescribeStackResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Amazon Web Services resource descriptions for running and deleted stacks. If StackName is specified, all the associated resources that are part of the stack are returned. If PhysicalResourceId is specified, the associated resources of the stack that the resource belongs to are returned. Only the first 100 resources will be returned. If your stack has more resources than this, you should use ListStackResources instead. For deleted stacks, DescribeStackResources returns resource information for up to 90 days after the stack has been deleted. You must specify either StackName or PhysicalResourceId, but not both. In addition, you can specify LogicalResourceId to filter the returned result. For more information about resources, the LogicalResourceId and PhysicalResourceId, see the CloudFormation User Guide. A ValidationError is returned if you specify both StackName and PhysicalResourceId in the same request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.DescribeStackResources(new DescribeStackResourcesRequest
    {
        Body = new ActionDescribeStackResourcesRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackResourcesRequest](src/AmazonCloudformation/Requests/Resources/DescribeStackResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackResources(ListStackResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns descriptions of all resources of the specified stack. For deleted stacks, ListStackResources returns resource information for up to 90 days after the stack has been deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.ListStackResources(new ListStackResourcesRequest
    {
        Body = new ActionListStackResourcesRequest { StackName = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackResourcesRequest](src/AmazonCloudformation/Requests/Resources/ListStackResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StackInstanceApi

> Source: [StackInstanceApi](src/AmazonCloudformation/Api/StackInstanceApi.cs)

<details>
<summary><code>Task CreateStackInstances(CreateStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates stack instances for the specified accounts, within the specified Amazon Web Services Regions. A stack instance refers to a stack in a specific account and Region. You must specify at least one value for either Accounts or DeploymentTargets, and you must specify at least one value for Regions. The maximum number of organizational unit (OUs) supported by a CreateStackInstances operation is 50. If you need more than 50, consider the following options: Batch processing: If you don't want to expose your OU hierarchy, split up the operations into multiple calls with less than 50 OUs each. Parent OU strategy: If you don't mind exposing the OU hierarchy, target a parent OU that contains all desired child OUs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackInstanceApi.CreateStackInstances(new CreateStackInstancesRequest
    {
        Body = new ActionCreateStackInstancesRequest
        {
            StackSetName = "some example string",
            Regions = ["some example string"],
        },
    });
}
catch (ApiException<CreateStackInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStackInstancesRequest](src/AmazonCloudformation/Requests/StackInstanceApi/CreateStackInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[CreateStackInstancesError](src/AmazonCloudformation/Errors/CreateStackInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStackInstances(DeleteStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes stack instances for the specified accounts, in the specified Amazon Web Services Regions. The maximum number of organizational unit (OUs) supported by a DeleteStackInstances operation is 50. If you need more than 50, consider the following options: Batch processing: If you don't want to expose your OU hierarchy, split up the operations into multiple calls with less than 50 OUs each. Parent OU strategy: If you don't mind exposing the OU hierarchy, target a parent OU that contains all desired child OUs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackInstanceApi.DeleteStackInstances(new DeleteStackInstancesRequest
    {
        Body = new ActionDeleteStackInstancesRequest
        {
            StackSetName = "some example string",
            Regions = ["some example string"],
            RetainStacks = true,
        },
    });
}
catch (ApiException<DeleteStackInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStackInstancesRequest](src/AmazonCloudformation/Requests/StackInstanceApi/DeleteStackInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeleteStackInstancesError](src/AmazonCloudformation/Errors/DeleteStackInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStackInstance(DescribeStackInstanceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stack instance that's associated with the specified StackSet, Amazon Web Services account, and Amazon Web Services Region. For a list of stack instances that are associated with a specific StackSet, use ListStackInstances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackInstanceApi.DescribeStackInstance(new DescribeStackInstanceRequest
    {
        Body = new ActionDescribeStackInstanceRequest
        {
            StackSetName = "some example string",
            StackInstanceAccount = "some example string",
            StackInstanceRegion = "some example string",
        },
    });
}
catch (ApiException<DescribeStackInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackInstanceRequest](src/AmazonCloudformation/Requests/StackInstanceApi/DescribeStackInstanceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeStackInstanceError](src/AmazonCloudformation/Errors/DescribeStackInstanceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackInstances(ListStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about stack instances that are associated with the specified StackSet. You can filter for stack instances that are associated with a specific Amazon Web Services account name or Region, or that have a specific status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackInstanceApi.ListStackInstances(new ListStackInstancesRequest
    {
        Body = new ActionListStackInstancesRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<ListStackInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackInstancesRequest](src/AmazonCloudformation/Requests/StackInstanceApi/ListStackInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListStackInstancesError](src/AmazonCloudformation/Errors/ListStackInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateStackInstances(UpdateStackInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the parameter values for stack instances for the specified accounts, within the specified Amazon Web Services Regions. A stack instance refers to a stack in a specific account and Region. You can only update stack instances in Amazon Web Services Regions and accounts where they already exist; to create additional stack instances, use CreateStackInstances. During StackSet updates, any parameters overridden for a stack instance aren't updated, but retain their overridden value. You can only update the parameter values that are specified in the StackSet. To add or delete a parameter itself, use UpdateStackSet to update the StackSet template. If you add a parameter to a template, before you can override the parameter value specified in the StackSet you must first use UpdateStackSet to update all stack instances with the updated template and parameter value specified in the StackSet. Once a stack instance has been updated with the new parameter, you can then override the parameter value using UpdateStackInstances. The maximum number of organizational unit (OUs) supported by a UpdateStackInstances operation is 50. If you need more than 50, consider the following options: Batch pr

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackInstanceApi.UpdateStackInstances(new UpdateStackInstancesRequest
    {
        Body = new ActionUpdateStackInstancesRequest
        {
            StackSetName = "some example string",
            Regions = ["some example string"],
        },
    });
}
catch (ApiException<UpdateStackInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStackInstancesRequest](src/AmazonCloudformation/Requests/StackInstanceApi/UpdateStackInstancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[UpdateStackInstancesError](src/AmazonCloudformation/Errors/UpdateStackInstancesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StackRefactor

> Source: [StackRefactor](src/AmazonCloudformation/Api/StackRefactor.cs)

<details>
<summary><code>Task CreateStackRefactor(CreateStackRefactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a refactor across multiple stacks, with the list of stacks and resources that are affected.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackRefactor.CreateStackRefactor(new CreateStackRefactorRequest
    {
        Body = new ActionCreateStackRefactorRequest { StackDefinitions = [new StackDefinition()] },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStackRefactorRequest](src/AmazonCloudformation/Requests/StackRefactor/CreateStackRefactorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStackRefactor(DescribeStackRefactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the stack refactor status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackRefactor.DescribeStackRefactor(new DescribeStackRefactorRequest
    {
        Body = new ActionDescribeStackRefactorRequest { StackRefactorId = "some example string" },
    });
}
catch (ApiException<DescribeStackRefactorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackRefactorRequest](src/AmazonCloudformation/Requests/StackRefactor/DescribeStackRefactorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeStackRefactorError](src/AmazonCloudformation/Errors/DescribeStackRefactorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExecuteStackRefactor(ExecuteStackRefactorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Executes the stack refactor operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackRefactor.ExecuteStackRefactor(new ExecuteStackRefactorRequest
    {
        Body = new ActionExecuteStackRefactorRequest { StackRefactorId = "some example string" },
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteStackRefactorRequest](src/AmazonCloudformation/Requests/StackRefactor/ExecuteStackRefactorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackRefactors(ListStackRefactorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all account stack refactor operations and their statuses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackRefactor.ListStackRefactors(new ListStackRefactorsRequest
    {
        Body = new ActionListStackRefactorsRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackRefactorsRequest](src/AmazonCloudformation/Requests/StackRefactor/ListStackRefactorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StackSetApi

> Source: [StackSetApi](src/AmazonCloudformation/Api/StackSetApi.cs)

<details>
<summary><code>Task CreateStackSet(CreateStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a StackSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetApi.CreateStackSet(new CreateStackSetRequest
    {
        Body = new ActionCreateStackSetRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<CreateStackSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStackSetRequest](src/AmazonCloudformation/Requests/StackSetApi/CreateStackSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[CreateStackSetError](src/AmazonCloudformation/Errors/CreateStackSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStackSet(DeleteStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a StackSet. Before you can delete a StackSet, all its member stack instances must be deleted. For more information about how to complete this, see DeleteStackInstances.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetApi.DeleteStackSet(new DeleteStackSetRequest
    {
        Body = new ActionDeleteStackSetRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<DeleteStackSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStackSetRequest](src/AmazonCloudformation/Requests/StackSetApi/DeleteStackSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeleteStackSetError](src/AmazonCloudformation/Errors/DeleteStackSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStackSet(DescribeStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the description of the specified StackSet. This API provides strongly consistent reads meaning it will always return the most up-to-date data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetApi.DescribeStackSet(new DescribeStackSetRequest
    {
        Body = new ActionDescribeStackSetRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<DescribeStackSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackSetRequest](src/AmazonCloudformation/Requests/StackSetApi/DescribeStackSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeStackSetError](src/AmazonCloudformation/Errors/DescribeStackSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackSets(ListStackSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about StackSets that are associated with the user. This API provides strongly consistent reads meaning it will always return the most up-to-date data. [Self-managed permissions] If you set the CallAs parameter to SELF while signed in to your Amazon Web Services account, ListStackSets returns all self-managed StackSets in your Amazon Web Services account. [Service-managed permissions] If you set the CallAs parameter to SELF while signed in to the organization's management account, ListStackSets returns all StackSets in the management account. [Service-managed permissions] If you set the CallAs parameter to DELEGATED_ADMIN while signed in to your member account, ListStackSets returns all StackSets with service-managed permissions in the management account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetApi.ListStackSets(new ListStackSetsRequest { Body = new ActionListStackSetsRequest() });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackSetsRequest](src/AmazonCloudformation/Requests/StackSetApi/ListStackSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateStackSet(UpdateStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the StackSet and associated stack instances in the specified accounts and Amazon Web Services Regions. Even if the StackSet operation created by updating the StackSet fails (completely or partially, below or above a specified failure tolerance), the StackSet is updated with your changes. Subsequent CreateStackInstances calls on the specified StackSet use the updated StackSet. The maximum number of organizational unit (OUs) supported by a UpdateStackSet operation is 50. If you need more than 50, consider the following options: Batch processing: If you don't want to expose your OU hierarchy, split up the operations into multiple calls with less than 50 OUs each. Parent OU strategy: If you don't mind exposing the OU hierarchy, target a parent OU that contains all desired child OUs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetApi.UpdateStackSet(new UpdateStackSetRequest
    {
        Body = new ActionUpdateStackSetRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<UpdateStackSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStackSetRequest](src/AmazonCloudformation/Requests/StackSetApi/UpdateStackSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[UpdateStackSetError](src/AmazonCloudformation/Errors/UpdateStackSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## StackSetOperationApi

> Source: [StackSetOperationApi](src/AmazonCloudformation/Api/StackSetOperationApi.cs)

<details>
<summary><code>Task DescribeStackSetOperation(DescribeStackSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the description of the specified StackSet operation. This API provides strongly consistent reads meaning it will always return the most up-to-date data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetOperationApi.DescribeStackSetOperation(new DescribeStackSetOperationRequest
    {
        Body = new ActionDescribeStackSetOperationRequest
        {
            StackSetName = "some example string",
            OperationId = "some example string",
        },
    });
}
catch (ApiException<DescribeStackSetOperationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStackSetOperationRequest](src/AmazonCloudformation/Requests/StackSetOperationApi/DescribeStackSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeStackSetOperationError](src/AmazonCloudformation/Errors/DescribeStackSetOperationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStackSetOperations(ListStackSetOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about operations performed on a StackSet. This API provides eventually consistent reads meaning it may take some time but will eventually return the most up-to-date data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetOperationApi.ListStackSetOperations(new ListStackSetOperationsRequest
    {
        Body = new ActionListStackSetOperationsRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<ListStackSetOperationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStackSetOperationsRequest](src/AmazonCloudformation/Requests/StackSetOperationApi/ListStackSetOperationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListStackSetOperationsError](src/AmazonCloudformation/Errors/ListStackSetOperationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopStackSetOperation(StopStackSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an in-progress operation on a StackSet and its associated stack instances. StackSets will cancel all the unstarted stack instance deployments and wait for those are in-progress to complete.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.StackSetOperationApi.StopStackSetOperation(new StopStackSetOperationRequest
    {
        Body = new ActionStopStackSetOperationRequest
        {
            StackSetName = "some example string",
            OperationId = "some example string",
        },
    });
}
catch (ApiException<StopStackSetOperationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopStackSetOperationRequest](src/AmazonCloudformation/Requests/StackSetOperationApi/StopStackSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[StopStackSetOperationError](src/AmazonCloudformation/Errors/StopStackSetOperationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Stacks

> Source: [Stacks](src/AmazonCloudformation/Api/Stacks.cs)

<details>
<summary><code>Task CreateStack(CreateStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a stack as specified in the template. After the call completes successfully, the stack creation starts. You can check the status of the stack through the DescribeStacks operation. For more information about creating a stack and monitoring stack progress, see Managing Amazon Web Services resources as a single unit with CloudFormation stacks in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Stacks.CreateStack(new CreateStackRequest
    {
        Body = new ActionCreateStackRequest { StackName = "some example string" },
    });
}
catch (ApiException<CreateStackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateStackRequest](src/AmazonCloudformation/Requests/Stacks/CreateStackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[CreateStackError](src/AmazonCloudformation/Errors/CreateStackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteStack(DeleteStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified stack. Once the call completes successfully, stack deletion starts. Deleted stacks don't show up in the DescribeStacks operation if the deletion has been completed successfully. For more information about deleting a stack, see Delete a stack from the CloudFormation console in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Stacks.DeleteStack(new DeleteStackRequest
    {
        Body = new ActionDeleteStackRequest { StackName = "some example string" },
    });
}
catch (ApiException<DeleteStackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteStackRequest](src/AmazonCloudformation/Requests/Stacks/DeleteStackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeleteStackError](src/AmazonCloudformation/Errors/DeleteStackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeStacks(DescribeStacksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the description for the specified stack; if no stack name was specified, then it returns the description for all the stacks created. For more information about a stack's event history, see Understand CloudFormation stack creation events in the CloudFormation User Guide. If the stack doesn't exist, a ValidationError is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Stacks.DescribeStacks(new DescribeStacksRequest { Body = new ActionDescribeStacksRequest() });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeStacksRequest](src/AmazonCloudformation/Requests/Stacks/DescribeStacksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ImportStacksToStackSet(ImportStacksToStackSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Import existing stacks into a new StackSets. Use the stack import operation to import up to 10 stacks into a new StackSet in the same account as the source stack or in a different administrator account and Region, by specifying the stack ID of the stack you intend to import.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Stacks.ImportStacksToStackSet(new ImportStacksToStackSetRequest
    {
        Body = new ActionImportStacksToStackSetRequest { StackSetName = "some example string" },
    });
}
catch (ApiException<ImportStacksToStackSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportStacksToStackSetRequest](src/AmazonCloudformation/Requests/Stacks/ImportStacksToStackSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ImportStacksToStackSetError](src/AmazonCloudformation/Errors/ImportStacksToStackSetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStacks(ListStacksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the summary information for stacks whose status matches the specified StackStatusFilter. Summary information for stacks that have been deleted is kept for 90 days after the stack is deleted. If no StackStatusFilter is specified, summary information for all stacks is returned (including existing stacks and stacks that have been deleted).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Stacks.ListStacks(new ListStacksRequest { Body = new ActionListStacksRequest() });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStacksRequest](src/AmazonCloudformation/Requests/Stacks/ListStacksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateStack(UpdateStackRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a stack as specified in the template. After the call completes successfully, the stack update starts. You can check the status of the stack through the DescribeStacks action. To get a copy of the template for an existing stack, you can use the GetTemplate action. For more information about updating a stack and monitoring the progress of the update, see Managing Amazon Web Services resources as a single unit with CloudFormation stacks in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Stacks.UpdateStack(new UpdateStackRequest
    {
        Body = new ActionUpdateStackRequest { StackName = "some example string" },
    });
}
catch (ApiException<UpdateStackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateStackRequest](src/AmazonCloudformation/Requests/Stacks/UpdateStackRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[UpdateStackError](src/AmazonCloudformation/Errors/UpdateStackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Templates

> Source: [Templates](src/AmazonCloudformation/Api/Templates.cs)

<details>
<summary><code>Task GetTemplate(GetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the template body for a specified stack. You can get the template for running or deleted stacks. For deleted stacks, GetTemplate returns the template for up to 90 days after the stack has been deleted. If the template doesn't exist, a ValidationError is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Templates.GetTemplate(new GetTemplateRequest { Body = new ActionGetTemplateRequest() });
}
catch (ApiException<GetTemplateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemplateRequest](src/AmazonCloudformation/Requests/Templates/GetTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[GetTemplateError](src/AmazonCloudformation/Errors/GetTemplateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTemplateSummary2(GetTemplateSummary2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a new or existing template. The GetTemplateSummary action is useful for viewing parameter information, such as default parameter values and parameter types, before you create or update a stack or StackSet. You can use the GetTemplateSummary action when you submit a template, or you can get template information for a StackSet, or a running or deleted stack. For deleted stacks, GetTemplateSummary returns the template information for up to 90 days after the stack has been deleted. If the template doesn't exist, a ValidationError is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Templates.GetTemplateSummary2(new GetTemplateSummary2Request
    {
        Body = new ActionGetTemplateSummaryRequest(),
    });
}
catch (ApiException<GetTemplateSummary2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTemplateSummary2Request](src/AmazonCloudformation/Requests/Templates/GetTemplateSummary2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[GetTemplateSummary2Error](src/AmazonCloudformation/Errors/GetTemplateSummary2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ValidateTemplate(ValidateTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Validates a specified template. CloudFormation first checks if the template is valid JSON. If it isn't, CloudFormation checks if the template is valid YAML. If both these checks fail, CloudFormation returns a template validation error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Templates.ValidateTemplate(new ValidateTemplateRequest { Body = new ActionValidateTemplateRequest() });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidateTemplateRequest](src/AmazonCloudformation/Requests/Templates/ValidateTemplateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudformation/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TypeApi

> Source: [TypeApi](src/AmazonCloudformation/Api/TypeApi.cs)

<details>
<summary><code>Task DeregisterType(DeregisterTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Marks an extension or extension version as DEPRECATED in the CloudFormation registry, removing it from active use. Deprecated extensions or extension versions cannot be used in CloudFormation operations. To deregister an entire extension, you must individually deregister all active versions of that extension. If an extension has only a single active version, deregistering that version results in the extension itself being deregistered and marked as deprecated in the registry. You can't deregister the default version of an extension if there are other active version of that extension. If you do deregister the default version of an extension, the extension type itself is deregistered as well and marked as deprecated. To view the deprecation status of an extension or extension version, use DescribeType. For more information, see Remove third-party private extensions from your account in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.DeregisterType(new DeregisterTypeRequest { Body = new ActionDeregisterTypeRequest() });
}
catch (ApiException<DeregisterTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterTypeRequest](src/AmazonCloudformation/Requests/TypeApi/DeregisterTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DeregisterTypeError](src/AmazonCloudformation/Errors/DeregisterTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeType(DescribeTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about an extension from the CloudFormation registry in your current account and Region. If you specify a VersionId, DescribeType returns information about that specific extension version. Otherwise, it returns information about the default extension version. For more information, see Edit configuration data for extensions in your account in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.DescribeType(new DescribeTypeRequest { Body = new ActionDescribeTypeRequest() });
}
catch (ApiException<DescribeTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTypeRequest](src/AmazonCloudformation/Requests/TypeApi/DescribeTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[DescribeTypeError](src/AmazonCloudformation/Errors/DescribeTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTypes(ListTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns summary information about all extensions, including your private resource types, modules, and Hooks as well as all public extensions from Amazon Web Services and third-party publishers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.ListTypes(new ListTypesRequest { Body = new ActionListTypesRequest() });
}
catch (ApiException<ListTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTypesRequest](src/AmazonCloudformation/Requests/TypeApi/ListTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[ListTypesError](src/AmazonCloudformation/Errors/ListTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterType(RegisterTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers an extension with the CloudFormation service. Registering an extension makes it available for use in CloudFormation templates in your Amazon Web Services account, and includes: Validating the extension schema. Determining which handlers, if any, have been specified for the extension. Making the extension available for use in your account. For more information about how to develop extensions and ready them for registration, see Creating resource types using the CloudFormation CLI in the CloudFormation Command Line Interface (CLI) User Guide. You can have a maximum of 50 resource extension versions registered at a time. This maximum is per account and per Region. Use DeregisterType to deregister specific extension versions if necessary. Once you have initiated a registration request using RegisterType, you can use DescribeTypeRegistration to monitor the progress of the registration request. Once you have registered a private extension in your account and Region, use SetTypeConfiguration to specify configuration properties for the extension. For more information, see Edit configuration data for extensions in your account in the CloudFormation User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.RegisterType(new RegisterTypeRequest
    {
        Body = new ActionRegisterTypeRequest
        {
            TypeName = "some example string",
            SchemaHandlerPackage = "some example string",
        },
    });
}
catch (ApiException<RegisterTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterTypeRequest](src/AmazonCloudformation/Requests/TypeApi/RegisterTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[RegisterTypeError](src/AmazonCloudformation/Errors/RegisterTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestType(TestTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests a registered extension to make sure it meets all necessary requirements for being published in the CloudFormation registry. For resource types, this includes passing all contracts tests defined for the type. For modules, this includes determining if the module's model meets all necessary requirements. For more information, see Testing your public extension before publishing in the CloudFormation Command Line Interface (CLI) User Guide. If you don't specify a version, CloudFormation uses the default version of the extension in your account and Region for testing. To perform testing, CloudFormation assumes the execution role specified when the type was registered. For more information, see RegisterType. Once you've initiated testing on an extension using TestType, you can pass the returned TypeVersionArn into DescribeType to monitor the current test status and test status description for the extension. An extension must have a test status of PASSED before it can be published. For more information, see Publishing extensions to make them available for public use in the CloudFormation Command Line Interface (CLI) User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.TestType(new TestTypeRequest { Body = new ActionTestTypeRequest() });
}
catch (ApiException<TestTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestTypeRequest](src/AmazonCloudformation/Requests/TypeApi/TestTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudformation/Core/Exceptions/ApiException.cs)&lt;[TestTypeError](src/AmazonCloudformation/Errors/TestTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

