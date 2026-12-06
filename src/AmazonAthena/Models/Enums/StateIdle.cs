using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The state of the session. A description of each state follows. CREATING - The session is being started, including acquiring resources. CREATED - The session has been started. IDLE - The session is able to accept a calculation. BUSY - The session is processing another task and is unable to accept a calculation. TERMINATING - The session is in the process of shutting down. TERMINATED - The session and its resources are no longer running. DEGRADED - The session has no healthy coordinators. FAILED - Due to a failure, the session and its resources are no longer running.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateIdle>))]
public sealed class StateIdle : OpenStringEnum<StateIdle>
{
    private StateIdle(string value) : base(value)
    {
    }

    public static readonly StateIdle Creating = new("CREATING");

    public static readonly StateIdle Created = new("CREATED");

    public static readonly StateIdle Idle = new("IDLE");

    public static readonly StateIdle Busy = new("BUSY");

    public static readonly StateIdle Terminating = new("TERMINATING");

    public static readonly StateIdle Terminated = new("TERMINATED");

    public static readonly StateIdle Degraded = new("DEGRADED");

    public static readonly StateIdle Failed = new("FAILED");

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
