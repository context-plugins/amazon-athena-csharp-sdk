<!-- Generated file — do not edit; regenerated with the SDK. -->

# Session — operations

Accessor: `client.Session` · Source: `src/AmazonAthena/Api/Session.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSession

- **Auth**: `options.Sigv4`
- **Signature**: `GetSession(GetSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSessionError>> GetSessionAsResult(GetSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionOperationRequest` | `src/AmazonAthena/Requests/Session/GetSessionOperationRequest.cs` |
| `XAmzTargetAmazonAthenaSessionApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaSessionApi.cs` |
| `GetSessionError` | `src/AmazonAthena/Errors/GetSessionError.cs` |

### ListSessions

- **Auth**: `options.Sigv4`
- **Signature**: `ListSessions(ListSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSessionsError>> ListSessionsAsResult(ListSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSessionsOperationRequest` | `src/AmazonAthena/Requests/Session/ListSessionsOperationRequest.cs` |
| `XAmzTargetListSessions` | `src/AmazonAthena/Models/Enums/XAmzTargetListSessions.cs` |
| `ListSessionsError` | `src/AmazonAthena/Errors/ListSessionsError.cs` |

### StartSession

- **Auth**: `options.Sigv4`
- **Signature**: `StartSession(StartSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartSessionError>> StartSessionAsResult(StartSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSessionOperationRequest` | `src/AmazonAthena/Requests/Session/StartSessionOperationRequest.cs` |
| `XAmzTargetStartSession` | `src/AmazonAthena/Models/Enums/XAmzTargetStartSession.cs` |
| `StartSessionError` | `src/AmazonAthena/Errors/StartSessionError.cs` |

