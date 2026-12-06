using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateNamedQuery>))]
public sealed class XAmzTargetUpdateNamedQuery : OpenStringEnum<XAmzTargetUpdateNamedQuery>
{
    private XAmzTargetUpdateNamedQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateNamedQuery AmazonAthenaUpdateNamedQuery = new(
        "AmazonAthena.UpdateNamedQuery");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdateNamedQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdateNamedQuery => onAmazonAthenaUpdateNamedQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdateNamedQuery, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdateNamedQuery) onAmazonAthenaUpdateNamedQuery();
        else otherwise(Value);
    }
}
