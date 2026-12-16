<!-- Generated file — do not edit; regenerated with the SDK. -->

# NotebookMetadataApi — operations

Accessor: `client.NotebookMetadataApi` · Source: `src/AmazonAthena/Api/NotebookMetadataApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetNotebookMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetNotebookMetadata(GetNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetNotebookMetadataError>> GetNotebookMetadataAsResult(GetNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNotebookMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNotebookMetadataRequest` | `src/AmazonAthena/Requests/NotebookMetadataApi/GetNotebookMetadataRequest.cs` |
| `XAmzTargetAmazonAthenaNotebookMetadataApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaNotebookMetadataApi.cs` |
| `GetNotebookMetadataError` | `src/AmazonAthena/Errors/GetNotebookMetadataError.cs` |

### ListNotebookMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `ListNotebookMetadata(ListNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListNotebookMetadataError>> ListNotebookMetadataAsResult(ListNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNotebookMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNotebookMetadataRequest` | `src/AmazonAthena/Requests/NotebookMetadataApi/ListNotebookMetadataRequest.cs` |
| `XAmzTargetListNotebookMetadata` | `src/AmazonAthena/Models/Enums/XAmzTargetListNotebookMetadata.cs` |
| `ListNotebookMetadataError` | `src/AmazonAthena/Errors/ListNotebookMetadataError.cs` |

### UpdateNotebookMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNotebookMetadata(UpdateNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateNotebookMetadataError>> UpdateNotebookMetadataAsResult(UpdateNotebookMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNotebookMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNotebookMetadataRequest` | `src/AmazonAthena/Requests/NotebookMetadataApi/UpdateNotebookMetadataRequest.cs` |
| `XAmzTargetUpdateNotebookMetadata` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdateNotebookMetadata.cs` |
| `UpdateNotebookMetadataError` | `src/AmazonAthena/Errors/UpdateNotebookMetadataError.cs` |

