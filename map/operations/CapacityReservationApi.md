<!-- Generated file — do not edit; regenerated with the SDK. -->

# CapacityReservationApi — operations

Accessor: `client.CapacityReservationApi` · Source: `src/AmazonAthena/Api/CapacityReservationApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `CancelCapacityReservation(CancelCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelCapacityReservationError>> CancelCapacityReservationAsResult(CancelCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelCapacityReservationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelCapacityReservationRequest` | `src/AmazonAthena/Requests/CapacityReservationApi/CancelCapacityReservationRequest.cs` |
| `XAmzTargetAmazonAthenaCapacityReservationApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaCapacityReservationApi.cs` |
| `CancelCapacityReservationError` | `src/AmazonAthena/Errors/CancelCapacityReservationError.cs` |

### CreateCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCapacityReservation(CreateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCapacityReservationError>> CreateCapacityReservationAsResult(CreateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCapacityReservationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCapacityReservationRequest` | `src/AmazonAthena/Requests/CapacityReservationApi/CreateCapacityReservationRequest.cs` |
| `XAmzTargetCreateCapacityReservation` | `src/AmazonAthena/Models/Enums/XAmzTargetCreateCapacityReservation.cs` |
| `CreateCapacityReservationError` | `src/AmazonAthena/Errors/CreateCapacityReservationError.cs` |

### DeleteCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCapacityReservation(DeleteCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCapacityReservationError>> DeleteCapacityReservationAsResult(DeleteCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCapacityReservationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCapacityReservationRequest` | `src/AmazonAthena/Requests/CapacityReservationApi/DeleteCapacityReservationRequest.cs` |
| `XAmzTargetDeleteCapacityReservation` | `src/AmazonAthena/Models/Enums/XAmzTargetDeleteCapacityReservation.cs` |
| `DeleteCapacityReservationError` | `src/AmazonAthena/Errors/DeleteCapacityReservationError.cs` |

### GetCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `GetCapacityReservation(GetCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCapacityReservationError>> GetCapacityReservationAsResult(GetCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCapacityReservationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCapacityReservationRequest` | `src/AmazonAthena/Requests/CapacityReservationApi/GetCapacityReservationRequest.cs` |
| `XAmzTargetGetCapacityReservation` | `src/AmazonAthena/Models/Enums/XAmzTargetGetCapacityReservation.cs` |
| `GetCapacityReservationError` | `src/AmazonAthena/Errors/GetCapacityReservationError.cs` |

### ListCapacityReservations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCapacityReservations(ListCapacityReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListCapacityReservationsError>> ListCapacityReservationsAsResult(ListCapacityReservationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCapacityReservationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCapacityReservationsRequest` | `src/AmazonAthena/Requests/CapacityReservationApi/ListCapacityReservationsRequest.cs` |
| `XAmzTargetListCapacityReservations` | `src/AmazonAthena/Models/Enums/XAmzTargetListCapacityReservations.cs` |
| `ListCapacityReservationsError` | `src/AmazonAthena/Errors/ListCapacityReservationsError.cs` |

### UpdateCapacityReservation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCapacityReservation(UpdateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateCapacityReservationError>> UpdateCapacityReservationAsResult(UpdateCapacityReservationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCapacityReservationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCapacityReservationRequest` | `src/AmazonAthena/Requests/CapacityReservationApi/UpdateCapacityReservationRequest.cs` |
| `XAmzTargetUpdateCapacityReservation` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdateCapacityReservation.cs` |
| `UpdateCapacityReservationError` | `src/AmazonAthena/Errors/UpdateCapacityReservationError.cs` |

