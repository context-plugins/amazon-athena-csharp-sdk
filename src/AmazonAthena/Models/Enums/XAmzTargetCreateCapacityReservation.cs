using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCapacityReservation>))]
public sealed class XAmzTargetCreateCapacityReservation : OpenStringEnum<XAmzTargetCreateCapacityReservation>
{
    private XAmzTargetCreateCapacityReservation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCapacityReservation AmazonAthenaCreateCapacityReservation = new(
        "AmazonAthena.CreateCapacityReservation");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreateCapacityReservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreateCapacityReservation => onAmazonAthenaCreateCapacityReservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreateCapacityReservation, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreateCapacityReservation) onAmazonAthenaCreateCapacityReservation();
        else otherwise(Value);
    }
}
