using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The state of query execution. QUEUED indicates that the query has been submitted to the service, and Athena will execute the query as soon as resources are available. RUNNING indicates that the query is in execution phase. SUCCEEDED indicates that the query completed without errors. FAILED indicates that the query experienced an error and did not complete processing. CANCELLED indicates that a user input interrupted query execution. For queries that experience certain transient errors, the state transitions from RUNNING back to QUEUED. The FAILED state is always terminal with no automatic retr
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonAthenaQueryExecutionsApi>))]
public sealed class StateAmazonAthenaQueryExecutionsApi : OpenStringEnum<StateAmazonAthenaQueryExecutionsApi>
{
    private StateAmazonAthenaQueryExecutionsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonAthenaQueryExecutionsApi Queued = new("QUEUED");

    public static readonly StateAmazonAthenaQueryExecutionsApi Running = new("RUNNING");

    public static readonly StateAmazonAthenaQueryExecutionsApi Succeeded = new("SUCCEEDED");

    public static readonly StateAmazonAthenaQueryExecutionsApi Failed = new("FAILED");

    public static readonly StateAmazonAthenaQueryExecutionsApi Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onRunning,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Running => onRunning(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued,
        Action onRunning,
        Action onSucceeded,
        Action onFailed,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Running) onRunning();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
