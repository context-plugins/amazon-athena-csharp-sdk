using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCapacityReservations>))]
public sealed class XAmzTargetListCapacityReservations : OpenStringEnum<XAmzTargetListCapacityReservations>
{
    private XAmzTargetListCapacityReservations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCapacityReservations AmazonAthenaListCapacityReservations = new(
        "AmazonAthena.ListCapacityReservations");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListCapacityReservations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListCapacityReservations => onAmazonAthenaListCapacityReservations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListCapacityReservations, Action<string> otherwise)
    {
        if (this == AmazonAthenaListCapacityReservations) onAmazonAthenaListCapacityReservations();
        else otherwise(Value);
    }
}
