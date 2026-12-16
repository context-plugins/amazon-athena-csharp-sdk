<!-- Generated file — do not edit; regenerated with the SDK. -->

# Databases — operations

Accessor: `client.Databases` · Source: `src/AmazonAthena/Api/Databases.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetDatabase

- **Auth**: `options.Sigv4`
- **Signature**: `GetDatabase(GetDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDatabaseError>> GetDatabaseAsResult(GetDatabaseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDatabaseError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDatabaseRequest` | `src/AmazonAthena/Requests/Databases/GetDatabaseRequest.cs` |
| `XAmzTargetAmazonAthenaDatabasesApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaDatabasesApi.cs` |
| `GetDatabaseError` | `src/AmazonAthena/Errors/GetDatabaseError.cs` |

### ListDatabases

- **Auth**: `options.Sigv4`
- **Signature**: `ListDatabases(ListDatabasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDatabasesError>> ListDatabasesAsResult(ListDatabasesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDatabasesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatabasesRequest` | `src/AmazonAthena/Requests/Databases/ListDatabasesRequest.cs` |
| `XAmzTargetListDatabases` | `src/AmazonAthena/Models/Enums/XAmzTargetListDatabases.cs` |
| `ListDatabasesError` | `src/AmazonAthena/Errors/ListDatabasesError.cs` |

