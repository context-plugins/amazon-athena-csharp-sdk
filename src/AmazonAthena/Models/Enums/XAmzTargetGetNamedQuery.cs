using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetNamedQuery>))]
public sealed class XAmzTargetGetNamedQuery : OpenStringEnum<XAmzTargetGetNamedQuery>
{
    private XAmzTargetGetNamedQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetNamedQuery AmazonAthenaGetNamedQuery = new("AmazonAthena.GetNamedQuery");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetNamedQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetNamedQuery => onAmazonAthenaGetNamedQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetNamedQuery, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetNamedQuery) onAmazonAthenaGetNamedQuery();
        else otherwise(Value);
    }
}
