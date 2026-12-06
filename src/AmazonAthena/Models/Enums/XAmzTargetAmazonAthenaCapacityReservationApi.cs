using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaCapacityReservationApi>))]
public sealed class XAmzTargetAmazonAthenaCapacityReservationApi : OpenStringEnum<XAmzTargetAmazonAthenaCapacityReservationApi>
{
    private XAmzTargetAmazonAthenaCapacityReservationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaCapacityReservationApi AmazonAthenaCancelCapacityReservation = new(
        "AmazonAthena.CancelCapacityReservation");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCancelCapacityReservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCancelCapacityReservation => onAmazonAthenaCancelCapacityReservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCancelCapacityReservation, Action<string> otherwise)
    {
        if (this == AmazonAthenaCancelCapacityReservation) onAmazonAthenaCancelCapacityReservation();
        else otherwise(Value);
    }
}
