<!-- Generated file — do not edit; regenerated with the SDK. -->

# PreparedStatements — operations

Accessor: `client.PreparedStatements` · Source: `src/AmazonAthena/Api/PreparedStatements.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetPreparedStatement

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetPreparedStatement(BatchGetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetPreparedStatementError>> BatchGetPreparedStatementAsResult(BatchGetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetPreparedStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetPreparedStatementRequest` | `src/AmazonAthena/Requests/PreparedStatements/BatchGetPreparedStatementRequest.cs` |
| `XAmzTargetAmazonAthenaPreparedStatementsApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaPreparedStatementsApi.cs` |
| `BatchGetPreparedStatementError` | `src/AmazonAthena/Errors/BatchGetPreparedStatementError.cs` |

### CreatePreparedStatement

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePreparedStatement(CreatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePreparedStatementError>> CreatePreparedStatementAsResult(CreatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePreparedStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePreparedStatementRequest` | `src/AmazonAthena/Requests/PreparedStatements/CreatePreparedStatementRequest.cs` |
| `XAmzTargetCreatePreparedStatement` | `src/AmazonAthena/Models/Enums/XAmzTargetCreatePreparedStatement.cs` |
| `CreatePreparedStatementError` | `src/AmazonAthena/Errors/CreatePreparedStatementError.cs` |

### DeletePreparedStatement

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePreparedStatement(DeletePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePreparedStatementError>> DeletePreparedStatementAsResult(DeletePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePreparedStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePreparedStatementRequest` | `src/AmazonAthena/Requests/PreparedStatements/DeletePreparedStatementRequest.cs` |
| `XAmzTargetDeletePreparedStatement` | `src/AmazonAthena/Models/Enums/XAmzTargetDeletePreparedStatement.cs` |
| `DeletePreparedStatementError` | `src/AmazonAthena/Errors/DeletePreparedStatementError.cs` |

### GetPreparedStatement

- **Auth**: `options.Sigv4`
- **Signature**: `GetPreparedStatement(GetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPreparedStatementError>> GetPreparedStatementAsResult(GetPreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPreparedStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPreparedStatementRequest` | `src/AmazonAthena/Requests/PreparedStatements/GetPreparedStatementRequest.cs` |
| `XAmzTargetGetPreparedStatement` | `src/AmazonAthena/Models/Enums/XAmzTargetGetPreparedStatement.cs` |
| `GetPreparedStatementError` | `src/AmazonAthena/Errors/GetPreparedStatementError.cs` |

### ListPreparedStatements

- **Auth**: `options.Sigv4`
- **Signature**: `ListPreparedStatements(ListPreparedStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPreparedStatementsError>> ListPreparedStatementsAsResult(ListPreparedStatementsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPreparedStatementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPreparedStatementsRequest` | `src/AmazonAthena/Requests/PreparedStatements/ListPreparedStatementsRequest.cs` |
| `XAmzTargetListPreparedStatements` | `src/AmazonAthena/Models/Enums/XAmzTargetListPreparedStatements.cs` |
| `ListPreparedStatementsError` | `src/AmazonAthena/Errors/ListPreparedStatementsError.cs` |

### UpdatePreparedStatement

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePreparedStatement(UpdatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePreparedStatementError>> UpdatePreparedStatementAsResult(UpdatePreparedStatementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePreparedStatementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePreparedStatementRequest` | `src/AmazonAthena/Requests/PreparedStatements/UpdatePreparedStatementRequest.cs` |
| `XAmzTargetUpdatePreparedStatement` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdatePreparedStatement.cs` |
| `UpdatePreparedStatementError` | `src/AmazonAthena/Errors/UpdatePreparedStatementError.cs` |

