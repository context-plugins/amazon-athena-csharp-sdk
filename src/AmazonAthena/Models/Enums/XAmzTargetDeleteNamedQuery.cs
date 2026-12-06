using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteNamedQuery>))]
public sealed class XAmzTargetDeleteNamedQuery : OpenStringEnum<XAmzTargetDeleteNamedQuery>
{
    private XAmzTargetDeleteNamedQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteNamedQuery AmazonAthenaDeleteNamedQuery = new(
        "AmazonAthena.DeleteNamedQuery");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaDeleteNamedQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaDeleteNamedQuery => onAmazonAthenaDeleteNamedQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaDeleteNamedQuery, Action<string> otherwise)
    {
        if (this == AmazonAthenaDeleteNamedQuery) onAmazonAthenaDeleteNamedQuery();
        else otherwise(Value);
    }
}
