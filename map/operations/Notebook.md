<!-- Generated file — do not edit; regenerated with the SDK. -->

# Notebook — operations

Accessor: `client.Notebook` · Source: `src/AmazonAthena/Api/Notebook.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNotebook

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNotebook(CreateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateNotebookError>> CreateNotebookAsResult(CreateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateNotebookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateNotebookRequest` | `src/AmazonAthena/Requests/Notebook/CreateNotebookRequest.cs` |
| `XAmzTargetAmazonAthenaNotebookApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaNotebookApi.cs` |
| `CreateNotebookError` | `src/AmazonAthena/Errors/CreateNotebookError.cs` |

### DeleteNotebook

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNotebook(DeleteNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteNotebookError>> DeleteNotebookAsResult(DeleteNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteNotebookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNotebookRequest` | `src/AmazonAthena/Requests/Notebook/DeleteNotebookRequest.cs` |
| `XAmzTargetDeleteNotebook` | `src/AmazonAthena/Models/Enums/XAmzTargetDeleteNotebook.cs` |
| `DeleteNotebookError` | `src/AmazonAthena/Errors/DeleteNotebookError.cs` |

### ExportNotebook

- **Auth**: `options.Sigv4`
- **Signature**: `ExportNotebook(ExportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ExportNotebookError>> ExportNotebookAsResult(ExportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExportNotebookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportNotebookRequest` | `src/AmazonAthena/Requests/Notebook/ExportNotebookRequest.cs` |
| `XAmzTargetExportNotebook` | `src/AmazonAthena/Models/Enums/XAmzTargetExportNotebook.cs` |
| `ExportNotebookError` | `src/AmazonAthena/Errors/ExportNotebookError.cs` |

### ImportNotebook

- **Auth**: `options.Sigv4`
- **Signature**: `ImportNotebook(ImportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ImportNotebookError>> ImportNotebookAsResult(ImportNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ImportNotebookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportNotebookRequest` | `src/AmazonAthena/Requests/Notebook/ImportNotebookRequest.cs` |
| `XAmzTargetImportNotebook` | `src/AmazonAthena/Models/Enums/XAmzTargetImportNotebook.cs` |
| `ImportNotebookError` | `src/AmazonAthena/Errors/ImportNotebookError.cs` |

### UpdateNotebook

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateNotebook(UpdateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateNotebookError>> UpdateNotebookAsResult(UpdateNotebookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateNotebookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateNotebookRequest` | `src/AmazonAthena/Requests/Notebook/UpdateNotebookRequest.cs` |
| `XAmzTargetUpdateNotebook` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdateNotebook.cs` |
| `UpdateNotebookError` | `src/AmazonAthena/Errors/UpdateNotebookError.cs` |

