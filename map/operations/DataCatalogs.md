<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataCatalogs — operations

Accessor: `client.DataCatalogs` · Source: `src/AmazonAthena/Api/DataCatalogs.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataCatalog(CreateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDataCatalogError>> CreateDataCatalogAsResult(CreateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataCatalogRequest` | `src/AmazonAthena/Requests/DataCatalogs/CreateDataCatalogRequest.cs` |
| `XAmzTargetAmazonAthenaDataCatalogsApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaDataCatalogsApi.cs` |
| `CreateDataCatalogError` | `src/AmazonAthena/Errors/CreateDataCatalogError.cs` |

### DeleteDataCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataCatalog(DeleteDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDataCatalogError>> DeleteDataCatalogAsResult(DeleteDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataCatalogRequest` | `src/AmazonAthena/Requests/DataCatalogs/DeleteDataCatalogRequest.cs` |
| `XAmzTargetDeleteDataCatalog` | `src/AmazonAthena/Models/Enums/XAmzTargetDeleteDataCatalog.cs` |
| `DeleteDataCatalogError` | `src/AmazonAthena/Errors/DeleteDataCatalogError.cs` |

### GetDataCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataCatalog(GetDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDataCatalogError>> GetDataCatalogAsResult(GetDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataCatalogRequest` | `src/AmazonAthena/Requests/DataCatalogs/GetDataCatalogRequest.cs` |
| `XAmzTargetGetDataCatalog` | `src/AmazonAthena/Models/Enums/XAmzTargetGetDataCatalog.cs` |
| `GetDataCatalogError` | `src/AmazonAthena/Errors/GetDataCatalogError.cs` |

### ListDataCatalogs

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataCatalogs(ListDataCatalogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDataCatalogsError>> ListDataCatalogsAsResult(ListDataCatalogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataCatalogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataCatalogsRequest` | `src/AmazonAthena/Requests/DataCatalogs/ListDataCatalogsRequest.cs` |
| `XAmzTargetListDataCatalogs` | `src/AmazonAthena/Models/Enums/XAmzTargetListDataCatalogs.cs` |
| `ListDataCatalogsError` | `src/AmazonAthena/Errors/ListDataCatalogsError.cs` |

### UpdateDataCatalog

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataCatalog(UpdateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDataCatalogError>> UpdateDataCatalogAsResult(UpdateDataCatalogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataCatalogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataCatalogRequest` | `src/AmazonAthena/Requests/DataCatalogs/UpdateDataCatalogRequest.cs` |
| `XAmzTargetUpdateDataCatalog` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdateDataCatalog.cs` |
| `UpdateDataCatalogError` | `src/AmazonAthena/Errors/UpdateDataCatalogError.cs` |

