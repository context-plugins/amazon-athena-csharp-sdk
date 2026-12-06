using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateNamedQuery>))]
public sealed class XAmzTargetCreateNamedQuery : OpenStringEnum<XAmzTargetCreateNamedQuery>
{
    private XAmzTargetCreateNamedQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateNamedQuery AmazonAthenaCreateNamedQuery = new(
        "AmazonAthena.CreateNamedQuery");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreateNamedQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreateNamedQuery => onAmazonAthenaCreateNamedQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreateNamedQuery, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreateNamedQuery) onAmazonAthenaCreateNamedQuery();
        else otherwise(Value);
    }
}
