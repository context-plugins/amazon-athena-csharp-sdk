<!-- Generated file — do not edit; regenerated with the SDK. -->

# CalculationExecution — operations

Accessor: `client.CalculationExecution` · Source: `src/AmazonAthena/Api/CalculationExecution.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetCalculationExecution

- **Auth**: `options.Sigv4`
- **Signature**: `GetCalculationExecution(GetCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetCalculationExecutionError>> GetCalculationExecutionAsResult(GetCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCalculationExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCalculationExecutionOperationRequest` | `src/AmazonAthena/Requests/CalculationExecution/GetCalculationExecutionOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonAthena/Models/Enums/XAmzTarget.cs` |
| `GetCalculationExecutionError` | `src/AmazonAthena/Errors/GetCalculationExecutionError.cs` |

### ListCalculationExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListCalculationExecutions(ListCalculationExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListCalculationExecutionsError>> ListCalculationExecutionsAsResult(ListCalculationExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCalculationExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCalculationExecutionsOperationRequest` | `src/AmazonAthena/Requests/CalculationExecution/ListCalculationExecutionsOperationRequest.cs` |
| `XAmzTargetListCalculationExecutions` | `src/AmazonAthena/Models/Enums/XAmzTargetListCalculationExecutions.cs` |
| `ListCalculationExecutionsError` | `src/AmazonAthena/Errors/ListCalculationExecutionsError.cs` |

### StartCalculationExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StartCalculationExecution(StartCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartCalculationExecutionError>> StartCalculationExecutionAsResult(StartCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartCalculationExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCalculationExecutionOperationRequest` | `src/AmazonAthena/Requests/CalculationExecution/StartCalculationExecutionOperationRequest.cs` |
| `XAmzTargetStartCalculationExecution` | `src/AmazonAthena/Models/Enums/XAmzTargetStartCalculationExecution.cs` |
| `StartCalculationExecutionError` | `src/AmazonAthena/Errors/StartCalculationExecutionError.cs` |

### StopCalculationExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StopCalculationExecution(StopCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopCalculationExecutionError>> StopCalculationExecutionAsResult(StopCalculationExecutionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopCalculationExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopCalculationExecutionOperationRequest` | `src/AmazonAthena/Requests/CalculationExecution/StopCalculationExecutionOperationRequest.cs` |
| `XAmzTargetStopCalculationExecution` | `src/AmazonAthena/Models/Enums/XAmzTargetStopCalculationExecution.cs` |
| `StopCalculationExecutionError` | `src/AmazonAthena/Errors/StopCalculationExecutionError.cs` |

