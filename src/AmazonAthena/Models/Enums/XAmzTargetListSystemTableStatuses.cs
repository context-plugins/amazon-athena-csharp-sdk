using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSystemTableStatuses>))]
public sealed class XAmzTargetListSystemTableStatuses : OpenStringEnum<XAmzTargetListSystemTableStatuses>
{
    private XAmzTargetListSystemTableStatuses(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSystemTableStatuses AmazonAthenaListSystemTableStatuses = new(
        "AmazonAthena.ListSystemTableStatuses");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListSystemTableStatuses,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListSystemTableStatuses => onAmazonAthenaListSystemTableStatuses(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListSystemTableStatuses, Action<string> otherwise)
    {
        if (this == AmazonAthenaListSystemTableStatuses) onAmazonAthenaListSystemTableStatuses();
        else otherwise(Value);
    }
}
