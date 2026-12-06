using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListNamedQueries>))]
public sealed class XAmzTargetListNamedQueries : OpenStringEnum<XAmzTargetListNamedQueries>
{
    private XAmzTargetListNamedQueries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListNamedQueries AmazonAthenaListNamedQueries = new(
        "AmazonAthena.ListNamedQueries");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListNamedQueries, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListNamedQueries => onAmazonAthenaListNamedQueries(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListNamedQueries, Action<string> otherwise)
    {
        if (this == AmazonAthenaListNamedQueries) onAmazonAthenaListNamedQueries();
        else otherwise(Value);
    }
}
