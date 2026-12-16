<!-- Generated file — do not edit; regenerated with the SDK. -->

# WorkGroups — operations

Accessor: `client.WorkGroups` · Source: `src/AmazonAthena/Api/WorkGroups.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateWorkGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateWorkGroup(CreateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateWorkGroupError>> CreateWorkGroupAsResult(CreateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateWorkGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateWorkGroupRequest` | `src/AmazonAthena/Requests/WorkGroups/CreateWorkGroupRequest.cs` |
| `XAmzTargetAmazonAthenaWorkGroupsApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaWorkGroupsApi.cs` |
| `CreateWorkGroupError` | `src/AmazonAthena/Errors/CreateWorkGroupError.cs` |

### DeleteWorkGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWorkGroup(DeleteWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteWorkGroupError>> DeleteWorkGroupAsResult(DeleteWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWorkGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWorkGroupRequest` | `src/AmazonAthena/Requests/WorkGroups/DeleteWorkGroupRequest.cs` |
| `XAmzTargetDeleteWorkGroup` | `src/AmazonAthena/Models/Enums/XAmzTargetDeleteWorkGroup.cs` |
| `DeleteWorkGroupError` | `src/AmazonAthena/Errors/DeleteWorkGroupError.cs` |

### GetWorkGroup

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkGroup(GetWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetWorkGroupError>> GetWorkGroupAsResult(GetWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkGroupRequest` | `src/AmazonAthena/Requests/WorkGroups/GetWorkGroupRequest.cs` |
| `XAmzTargetGetWorkGroup` | `src/AmazonAthena/Models/Enums/XAmzTargetGetWorkGroup.cs` |
| `GetWorkGroupError` | `src/AmazonAthena/Errors/GetWorkGroupError.cs` |

### ListWorkGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkGroups(ListWorkGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListWorkGroupsError>> ListWorkGroupsAsResult(ListWorkGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkGroupsRequest` | `src/AmazonAthena/Requests/WorkGroups/ListWorkGroupsRequest.cs` |
| `XAmzTargetListWorkGroups` | `src/AmazonAthena/Models/Enums/XAmzTargetListWorkGroups.cs` |
| `ListWorkGroupsError` | `src/AmazonAthena/Errors/ListWorkGroupsError.cs` |

### UpdateWorkGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkGroup(UpdateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateWorkGroupError>> UpdateWorkGroupAsResult(UpdateWorkGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkGroupRequest` | `src/AmazonAthena/Requests/WorkGroups/UpdateWorkGroupRequest.cs` |
| `XAmzTargetUpdateWorkGroup` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdateWorkGroup.cs` |
| `UpdateWorkGroupError` | `src/AmazonAthena/Errors/UpdateWorkGroupError.cs` |

