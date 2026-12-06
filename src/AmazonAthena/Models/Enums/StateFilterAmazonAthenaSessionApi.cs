using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// A filter for a specific session state. A description of each state follows. CREATING - The session is being started, including acquiring resources. CREATED - The session has been started. IDLE - The session is able to accept a calculation. BUSY - The session is processing another task and is unable to accept a calculation. TERMINATING - The session is in the process of shutting down. TERMINATED - The session and its resources are no longer running. DEGRADED - The session has no healthy coordinators. FAILED - Due to a failure, the session and its resources are no longer running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateFilterAmazonAthenaSessionApi>))]
public sealed class StateFilterAmazonAthenaSessionApi : OpenStringEnum<StateFilterAmazonAthenaSessionApi>
{
    private StateFilterAmazonAthenaSessionApi(string value) : base(value)
    {
    }

    public static readonly StateFilterAmazonAthenaSessionApi Creating = new("CREATING");

    public static readonly StateFilterAmazonAthenaSessionApi Created = new("CREATED");

    public static readonly StateFilterAmazonAthenaSessionApi Idle = new("IDLE");

    public static readonly StateFilterAmazonAthenaSessionApi Busy = new("BUSY");

    public static readonly StateFilterAmazonAthenaSessionApi Terminating = new("TERMINATING");

    public static readonly StateFilterAmazonAthenaSessionApi Terminated = new("TERMINATED");

    public static readonly StateFilterAmazonAthenaSessionApi Degraded = new("DEGRADED");

    public static readonly StateFilterAmazonAthenaSessionApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onCreated,
        Func<TResult> onIdle,
        Func<TResult> onBusy,
        Func<TResult> onTerminating,
        Func<TResult> onTerminated,
        Func<TResult> onDegraded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Created => onCreated(),
            _ when this == Idle => onIdle(),
            _ when this == Busy => onBusy(),
            _ when this == Terminating => onTerminating(),
            _ when this == Terminated => onTerminated(),
            _ when this == Degraded => onDegraded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onCreated,
        Action onIdle,
        Action onBusy,
        Action onTerminating,
        Action onTerminated,
        Action onDegraded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Created) onCreated();
        else if (this == Idle) onIdle();
        else if (this == Busy) onBusy();
        else if (this == Terminating) onTerminating();
        else if (this == Terminated) onTerminated();
        else if (this == Degraded) onDegraded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
