<!-- Generated file — do not edit; regenerated with the SDK. -->

# TableMetadataApi — operations

Accessor: `client.TableMetadataApi` · Source: `src/AmazonAthena/Api/TableMetadataApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetTableMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetTableMetadata(GetTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetTableMetadataError>> GetTableMetadataAsResult(GetTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTableMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTableMetadataRequest` | `src/AmazonAthena/Requests/TableMetadataApi/GetTableMetadataRequest.cs` |
| `XAmzTargetAmazonAthenaTableMetadataApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaTableMetadataApi.cs` |
| `GetTableMetadataError` | `src/AmazonAthena/Errors/GetTableMetadataError.cs` |

### ListTableMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `ListTableMetadata(ListTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTableMetadataError>> ListTableMetadataAsResult(ListTableMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTableMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTableMetadataRequest` | `src/AmazonAthena/Requests/TableMetadataApi/ListTableMetadataRequest.cs` |
| `XAmzTargetListTableMetadata` | `src/AmazonAthena/Models/Enums/XAmzTargetListTableMetadata.cs` |
| `ListTableMetadataError` | `src/AmazonAthena/Errors/ListTableMetadataError.cs` |

