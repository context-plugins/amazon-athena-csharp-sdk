<!-- Generated file — do not edit; regenerated with the SDK. -->

# NamedQueries — operations

Accessor: `client.NamedQueries` · Source: `src/AmazonAthena/Api/NamedQueries.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetNamedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetNamedQuery(BatchGetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetNamedQueryError>> BatchGetNamedQueryAsResult(BatchGetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetNamedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetNamedQueryRequest` | `src/AmazonAthena/Requests/NamedQueries/BatchGetNamedQueryRequest.cs` |
| `XAmzTargetAmazonAthenaNamedQueriesApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaNamedQueriesApi.cs` |
| `BatchGetNamedQueryError` | `src/AmazonAthena/Errors/BatchGetNamedQueryError.cs` |

### CreateNamedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNamedQuery(CreateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateNamedQueryError>> CreateNamedQueryAsResult(CreateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateNamedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNamedQueryRequest` | `src/AmazonAthena/Requests/NamedQueries/CreateNamedQueryRequest.cs` |
| `XAmzTargetCreateNamedQuery` | `src/AmazonAthena/Models/Enums/XAmzTargetCreateNamedQuery.cs` |
| `CreateNamedQueryError` | `src/AmazonAthena/Errors/CreateNamedQueryError.cs` |

### DeleteNamedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNamedQuery(DeleteNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteNamedQueryError>> DeleteNamedQueryAsResult(DeleteNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteNamedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNamedQueryRequest` | `src/AmazonAthena/Requests/NamedQueries/DeleteNamedQueryRequest.cs` |
| `XAmzTargetDeleteNamedQuery` | `src/AmazonAthena/Models/Enums/XAmzTargetDeleteNamedQuery.cs` |
| `DeleteNamedQueryError` | `src/AmazonAthena/Errors/DeleteNamedQueryError.cs` |

### GetNamedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `GetNamedQuery(GetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetNamedQueryError>> GetNamedQueryAsResult(GetNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNamedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNamedQueryRequest` | `src/AmazonAthena/Requests/NamedQueries/GetNamedQueryRequest.cs` |
| `XAmzTargetGetNamedQuery` | `src/AmazonAthena/Models/Enums/XAmzTargetGetNamedQuery.cs` |
| `GetNamedQueryError` | `src/AmazonAthena/Errors/GetNamedQueryError.cs` |

### ListNamedQueries

- **Auth**: `options.Sigv4`
- **Signature**: `ListNamedQueries(ListNamedQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListNamedQueriesError>> ListNamedQueriesAsResult(ListNamedQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNamedQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNamedQueriesRequest` | `src/AmazonAthena/Requests/NamedQueries/ListNamedQueriesRequest.cs` |
| `XAmzTargetListNamedQueries` | `src/AmazonAthena/Models/Enums/XAmzTargetListNamedQueries.cs` |
| `ListNamedQueriesError` | `src/AmazonAthena/Errors/ListNamedQueriesError.cs` |

### UpdateNamedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNamedQuery(UpdateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateNamedQueryError>> UpdateNamedQueryAsResult(UpdateNamedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNamedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNamedQueryRequest` | `src/AmazonAthena/Requests/NamedQueries/UpdateNamedQueryRequest.cs` |
| `XAmzTargetUpdateNamedQuery` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdateNamedQuery.cs` |
| `UpdateNamedQueryError` | `src/AmazonAthena/Errors/UpdateNamedQueryError.cs` |

