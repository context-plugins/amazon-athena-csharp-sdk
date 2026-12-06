<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonAthena/Api/Operations.cs` · 18 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePresignedNotebookUrl

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePresignedNotebookUrl(CreatePresignedNotebookUrlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePresignedNotebookUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePresignedNotebookUrlOperationRequest` | `src/AmazonAthena/Requests/Operations/CreatePresignedNotebookUrlOperationRequest.cs` |
| `XAmzTargetCreatePresignedNotebookUrl` | `src/AmazonAthena/Models/Enums/XAmzTargetCreatePresignedNotebookUrl.cs` |
| `CreatePresignedNotebookUrlError` | `src/AmazonAthena/Errors/CreatePresignedNotebookUrlError.cs` |

### GetCalculationExecutionCode

- **Auth**: `options.Sigv4`
- **Signature**: `GetCalculationExecutionCode(GetCalculationExecutionCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCalculationExecutionCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCalculationExecutionCodeOperationRequest` | `src/AmazonAthena/Requests/Operations/GetCalculationExecutionCodeOperationRequest.cs` |
| `XAmzTargetGetCalculationExecutionCode` | `src/AmazonAthena/Models/Enums/XAmzTargetGetCalculationExecutionCode.cs` |
| `GetCalculationExecutionCodeError` | `src/AmazonAthena/Errors/GetCalculationExecutionCodeError.cs` |

### GetCalculationExecutionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetCalculationExecutionStatus(GetCalculationExecutionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCalculationExecutionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCalculationExecutionStatusOperationRequest` | `src/AmazonAthena/Requests/Operations/GetCalculationExecutionStatusOperationRequest.cs` |
| `XAmzTargetGetCalculationExecutionStatus` | `src/AmazonAthena/Models/Enums/XAmzTargetGetCalculationExecutionStatus.cs` |
| `GetCalculationExecutionStatusError` | `src/AmazonAthena/Errors/GetCalculationExecutionStatusError.cs` |

### GetCapacityAssignmentConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetCapacityAssignmentConfiguration(GetCapacityAssignmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCapacityAssignmentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCapacityAssignmentConfigurationRequest` | `src/AmazonAthena/Requests/Operations/GetCapacityAssignmentConfigurationRequest.cs` |
| `XAmzTargetGetCapacityAssignmentConfiguration` | `src/AmazonAthena/Models/Enums/XAmzTargetGetCapacityAssignmentConfiguration.cs` |
| `GetCapacityAssignmentConfigurationError` | `src/AmazonAthena/Errors/GetCapacityAssignmentConfigurationError.cs` |

### GetQueryResults

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryResults(GetQueryResultsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetQueryResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryResultsRequest` | `src/AmazonAthena/Requests/Operations/GetQueryResultsRequest.cs` |
| `XAmzTargetGetQueryResults` | `src/AmazonAthena/Models/Enums/XAmzTargetGetQueryResults.cs` |
| `GetQueryResultsError` | `src/AmazonAthena/Errors/GetQueryResultsError.cs` |

### GetQueryRuntimeStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryRuntimeStatistics(GetQueryRuntimeStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetQueryRuntimeStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryRuntimeStatisticsRequest` | `src/AmazonAthena/Requests/Operations/GetQueryRuntimeStatisticsRequest.cs` |
| `XAmzTargetGetQueryRuntimeStatistics` | `src/AmazonAthena/Models/Enums/XAmzTargetGetQueryRuntimeStatistics.cs` |
| `GetQueryRuntimeStatisticsError` | `src/AmazonAthena/Errors/GetQueryRuntimeStatisticsError.cs` |

### GetResourceDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceDashboard(GetResourceDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetResourceDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceDashboardOperationRequest` | `src/AmazonAthena/Requests/Operations/GetResourceDashboardOperationRequest.cs` |
| `XAmzTargetGetResourceDashboard` | `src/AmazonAthena/Models/Enums/XAmzTargetGetResourceDashboard.cs` |
| `GetResourceDashboardError` | `src/AmazonAthena/Errors/GetResourceDashboardError.cs` |

### GetSessionEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionEndpoint(GetSessionEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetSessionEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionEndpointOperationRequest` | `src/AmazonAthena/Requests/Operations/GetSessionEndpointOperationRequest.cs` |
| `XAmzTargetGetSessionEndpoint` | `src/AmazonAthena/Models/Enums/XAmzTargetGetSessionEndpoint.cs` |
| `GetSessionEndpointError` | `src/AmazonAthena/Errors/GetSessionEndpointError.cs` |

### GetSessionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionStatus(GetSessionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetSessionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionStatusOperationRequest` | `src/AmazonAthena/Requests/Operations/GetSessionStatusOperationRequest.cs` |
| `XAmzTargetGetSessionStatus` | `src/AmazonAthena/Models/Enums/XAmzTargetGetSessionStatus.cs` |
| `GetSessionStatusError` | `src/AmazonAthena/Errors/GetSessionStatusError.cs` |

### ListApplicationDpuSizes

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationDpuSizes(ListApplicationDpuSizesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApplicationDpuSizesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationDpuSizesRequest` | `src/AmazonAthena/Requests/Operations/ListApplicationDpuSizesRequest.cs` |
| `XAmzTargetListApplicationDpuSizes` | `src/AmazonAthena/Models/Enums/XAmzTargetListApplicationDpuSizes.cs` |
| `ListApplicationDpuSizesError` | `src/AmazonAthena/Errors/ListApplicationDpuSizesError.cs` |

### ListEngineVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEngineVersions(ListEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEngineVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEngineVersionsRequest` | `src/AmazonAthena/Requests/Operations/ListEngineVersionsRequest.cs` |
| `XAmzTargetListEngineVersions` | `src/AmazonAthena/Models/Enums/XAmzTargetListEngineVersions.cs` |
| `ListEngineVersionsError` | `src/AmazonAthena/Errors/ListEngineVersionsError.cs` |

### ListExecutors

- **Auth**: `options.Sigv4`
- **Signature**: `ListExecutors(ListExecutorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListExecutorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExecutorsOperationRequest` | `src/AmazonAthena/Requests/Operations/ListExecutorsOperationRequest.cs` |
| `XAmzTargetListExecutors` | `src/AmazonAthena/Models/Enums/XAmzTargetListExecutors.cs` |
| `ListExecutorsError` | `src/AmazonAthena/Errors/ListExecutorsError.cs` |

### ListNotebookSessions

- **Auth**: `options.Sigv4`
- **Signature**: `ListNotebookSessions(ListNotebookSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListNotebookSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNotebookSessionsOperationRequest` | `src/AmazonAthena/Requests/Operations/ListNotebookSessionsOperationRequest.cs` |
| `XAmzTargetListNotebookSessions` | `src/AmazonAthena/Models/Enums/XAmzTargetListNotebookSessions.cs` |
| `ListNotebookSessionsError` | `src/AmazonAthena/Errors/ListNotebookSessionsError.cs` |

### ListSystemTableStatuses

- **Auth**: `options.Sigv4`
- **Signature**: `ListSystemTableStatuses(ListSystemTableStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListSystemTableStatusesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSystemTableStatusesRequest` | `src/AmazonAthena/Requests/Operations/ListSystemTableStatusesRequest.cs` |
| `XAmzTargetListSystemTableStatuses` | `src/AmazonAthena/Models/Enums/XAmzTargetListSystemTableStatuses.cs` |
| `ListSystemTableStatusesError` | `src/AmazonAthena/Errors/ListSystemTableStatusesError.cs` |

### PutCapacityAssignmentConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutCapacityAssignmentConfiguration(PutCapacityAssignmentConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutCapacityAssignmentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCapacityAssignmentConfigurationRequest` | `src/AmazonAthena/Requests/Operations/PutCapacityAssignmentConfigurationRequest.cs` |
| `XAmzTargetPutCapacityAssignmentConfiguration` | `src/AmazonAthena/Models/Enums/XAmzTargetPutCapacityAssignmentConfiguration.cs` |
| `PutCapacityAssignmentConfigurationError` | `src/AmazonAthena/Errors/PutCapacityAssignmentConfigurationError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonAthena/Requests/Operations/TagResourceRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonAthena/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonAthena/Errors/TagResourceError.cs` |

### TerminateSession

- **Auth**: `options.Sigv4`
- **Signature**: `TerminateSession(TerminateSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TerminateSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateSessionOperationRequest` | `src/AmazonAthena/Requests/Operations/TerminateSessionOperationRequest.cs` |
| `XAmzTargetAmazonAthenaOperationsApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaOperationsApi.cs` |
| `TerminateSessionError` | `src/AmazonAthena/Errors/TerminateSessionError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonAthena/Requests/Operations/UntagResourceRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonAthena/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonAthena/Errors/UntagResourceError.cs` |

