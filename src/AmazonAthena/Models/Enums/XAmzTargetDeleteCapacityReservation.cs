using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCapacityReservation>))]
public sealed class XAmzTargetDeleteCapacityReservation : OpenStringEnum<XAmzTargetDeleteCapacityReservation>
{
    private XAmzTargetDeleteCapacityReservation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCapacityReservation AmazonAthenaDeleteCapacityReservation = new(
        "AmazonAthena.DeleteCapacityReservation");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaDeleteCapacityReservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaDeleteCapacityReservation => onAmazonAthenaDeleteCapacityReservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaDeleteCapacityReservation, Action<string> otherwise)
    {
        if (this == AmazonAthenaDeleteCapacityReservation) onAmazonAthenaDeleteCapacityReservation();
        else otherwise(Value);
    }
}
