using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The status of the capacity reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCapacityReservation>))]
public sealed class StatusCapacityReservation : OpenStringEnum<StatusCapacityReservation>
{
    private StatusCapacityReservation(string value) : base(value)
    {
    }

    public static readonly StatusCapacityReservation Pending = new("PENDING");

    public static readonly StatusCapacityReservation Active = new("ACTIVE");

    public static readonly StatusCapacityReservation Cancelling = new("CANCELLING");

    public static readonly StatusCapacityReservation Cancelled = new("CANCELLED");

    public static readonly StatusCapacityReservation Failed = new("FAILED");

    public static readonly StatusCapacityReservation UpdatePending = new("UPDATE_PENDING");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onUpdatePending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == UpdatePending => onUpdatePending(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActive,
        Action onCancelling,
        Action onCancelled,
        Action onFailed,
        Action onUpdatePending,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == UpdatePending) onUpdatePending();
        else otherwise(Value);
    }
}
