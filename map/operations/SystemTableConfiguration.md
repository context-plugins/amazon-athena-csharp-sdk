<!-- Generated file — do not edit; regenerated with the SDK. -->

# SystemTableConfiguration — operations

Accessor: `client.SystemTableConfiguration` · Source: `src/AmazonAthena/Api/SystemTableConfiguration.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSystemTableConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSystemTableConfiguration(CreateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateSystemTableConfigurationError>> CreateSystemTableConfigurationAsResult(CreateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSystemTableConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSystemTableConfigurationRequest` | `src/AmazonAthena/Requests/SystemTableConfiguration/CreateSystemTableConfigurationRequest.cs` |
| `XAmzTargetAmazonAthenaSystemTableConfigurationApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaSystemTableConfigurationApi.cs` |
| `CreateSystemTableConfigurationError` | `src/AmazonAthena/Errors/CreateSystemTableConfigurationError.cs` |

### DeleteSystemTableConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSystemTableConfiguration(DeleteSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSystemTableConfigurationError>> DeleteSystemTableConfigurationAsResult(DeleteSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSystemTableConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSystemTableConfigurationRequest` | `src/AmazonAthena/Requests/SystemTableConfiguration/DeleteSystemTableConfigurationRequest.cs` |
| `XAmzTargetDeleteSystemTableConfiguration` | `src/AmazonAthena/Models/Enums/XAmzTargetDeleteSystemTableConfiguration.cs` |
| `DeleteSystemTableConfigurationError` | `src/AmazonAthena/Errors/DeleteSystemTableConfigurationError.cs` |

### GetSystemTableConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetSystemTableConfiguration(GetSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSystemTableConfigurationError>> GetSystemTableConfigurationAsResult(GetSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSystemTableConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSystemTableConfigurationRequest` | `src/AmazonAthena/Requests/SystemTableConfiguration/GetSystemTableConfigurationRequest.cs` |
| `XAmzTargetGetSystemTableConfiguration` | `src/AmazonAthena/Models/Enums/XAmzTargetGetSystemTableConfiguration.cs` |
| `GetSystemTableConfigurationError` | `src/AmazonAthena/Errors/GetSystemTableConfigurationError.cs` |

### UpdateSystemTableConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSystemTableConfiguration(UpdateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateSystemTableConfigurationError>> UpdateSystemTableConfigurationAsResult(UpdateSystemTableConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSystemTableConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSystemTableConfigurationRequest` | `src/AmazonAthena/Requests/SystemTableConfiguration/UpdateSystemTableConfigurationRequest.cs` |
| `XAmzTargetUpdateSystemTableConfiguration` | `src/AmazonAthena/Models/Enums/XAmzTargetUpdateSystemTableConfiguration.cs` |
| `UpdateSystemTableConfigurationError` | `src/AmazonAthena/Errors/UpdateSystemTableConfigurationError.cs` |

