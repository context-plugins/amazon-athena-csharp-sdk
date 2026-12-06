using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateCapacityReservation>))]
public sealed class XAmzTargetUpdateCapacityReservation : OpenStringEnum<XAmzTargetUpdateCapacityReservation>
{
    private XAmzTargetUpdateCapacityReservation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateCapacityReservation AmazonAthenaUpdateCapacityReservation = new(
        "AmazonAthena.UpdateCapacityReservation");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdateCapacityReservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdateCapacityReservation => onAmazonAthenaUpdateCapacityReservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdateCapacityReservation, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdateCapacityReservation) onAmazonAthenaUpdateCapacityReservation();
        else otherwise(Value);
    }
}
