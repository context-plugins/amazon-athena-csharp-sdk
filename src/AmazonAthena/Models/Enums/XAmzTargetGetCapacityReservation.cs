using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCapacityReservation>))]
public sealed class XAmzTargetGetCapacityReservation : OpenStringEnum<XAmzTargetGetCapacityReservation>
{
    private XAmzTargetGetCapacityReservation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCapacityReservation AmazonAthenaGetCapacityReservation = new(
        "AmazonAthena.GetCapacityReservation");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetCapacityReservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetCapacityReservation => onAmazonAthenaGetCapacityReservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetCapacityReservation, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetCapacityReservation) onAmazonAthenaGetCapacityReservation();
        else otherwise(Value);
    }
}
