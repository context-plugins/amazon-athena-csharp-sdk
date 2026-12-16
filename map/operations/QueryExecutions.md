<!-- Generated file — do not edit; regenerated with the SDK. -->

# QueryExecutions — operations

Accessor: `client.QueryExecutions` · Source: `src/AmazonAthena/Api/QueryExecutions.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetQueryExecution

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetQueryExecution(BatchGetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchGetQueryExecutionError>> BatchGetQueryExecutionAsResult(BatchGetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetQueryExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetQueryExecutionRequest` | `src/AmazonAthena/Requests/QueryExecutions/BatchGetQueryExecutionRequest.cs` |
| `XAmzTargetAmazonAthenaQueryExecutionsApi` | `src/AmazonAthena/Models/Enums/XAmzTargetAmazonAthenaQueryExecutionsApi.cs` |
| `BatchGetQueryExecutionError` | `src/AmazonAthena/Errors/BatchGetQueryExecutionError.cs` |

### GetQueryExecution

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryExecution(GetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetQueryExecutionError>> GetQueryExecutionAsResult(GetQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryExecutionRequest` | `src/AmazonAthena/Requests/QueryExecutions/GetQueryExecutionRequest.cs` |
| `XAmzTargetGetQueryExecution` | `src/AmazonAthena/Models/Enums/XAmzTargetGetQueryExecution.cs` |
| `GetQueryExecutionError` | `src/AmazonAthena/Errors/GetQueryExecutionError.cs` |

### GetQueryResults2

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryResults2(GetQueryResults2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetQueryResults2Error>> GetQueryResults2AsResult(GetQueryResults2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryResults2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryResults2Request` | `src/AmazonAthena/Requests/QueryExecutions/GetQueryResults2Request.cs` |
| `XAmzTargetGetQueryResults` | `src/AmazonAthena/Models/Enums/XAmzTargetGetQueryResults.cs` |
| `GetQueryResults2Error` | `src/AmazonAthena/Errors/GetQueryResults2Error.cs` |

### GetQueryRuntimeStatistics2

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryRuntimeStatistics2(GetQueryRuntimeStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetQueryRuntimeStatistics2Error>> GetQueryRuntimeStatistics2AsResult(GetQueryRuntimeStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryRuntimeStatistics2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryRuntimeStatistics2Request` | `src/AmazonAthena/Requests/QueryExecutions/GetQueryRuntimeStatistics2Request.cs` |
| `XAmzTargetGetQueryRuntimeStatistics` | `src/AmazonAthena/Models/Enums/XAmzTargetGetQueryRuntimeStatistics.cs` |
| `GetQueryRuntimeStatistics2Error` | `src/AmazonAthena/Errors/GetQueryRuntimeStatistics2Error.cs` |

### ListQueryExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueryExecutions(ListQueryExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListQueryExecutionsError>> ListQueryExecutionsAsResult(ListQueryExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListQueryExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueryExecutionsRequest` | `src/AmazonAthena/Requests/QueryExecutions/ListQueryExecutionsRequest.cs` |
| `XAmzTargetListQueryExecutions` | `src/AmazonAthena/Models/Enums/XAmzTargetListQueryExecutions.cs` |
| `ListQueryExecutionsError` | `src/AmazonAthena/Errors/ListQueryExecutionsError.cs` |

### StartQueryExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StartQueryExecution(StartQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartQueryExecutionError>> StartQueryExecutionAsResult(StartQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartQueryExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQueryExecutionRequest` | `src/AmazonAthena/Requests/QueryExecutions/StartQueryExecutionRequest.cs` |
| `XAmzTargetStartQueryExecution` | `src/AmazonAthena/Models/Enums/XAmzTargetStartQueryExecution.cs` |
| `StartQueryExecutionError` | `src/AmazonAthena/Errors/StartQueryExecutionError.cs` |

### StopQueryExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StopQueryExecution(StopQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopQueryExecutionError>> StopQueryExecutionAsResult(StopQueryExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopQueryExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopQueryExecutionRequest` | `src/AmazonAthena/Requests/QueryExecutions/StopQueryExecutionRequest.cs` |
| `XAmzTargetStopQueryExecution` | `src/AmazonAthena/Models/Enums/XAmzTargetStopQueryExecution.cs` |
| `StopQueryExecutionError` | `src/AmazonAthena/Errors/StopQueryExecutionError.cs` |

