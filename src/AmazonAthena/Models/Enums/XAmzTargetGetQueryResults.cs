using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetQueryResults>))]
public sealed class XAmzTargetGetQueryResults : OpenStringEnum<XAmzTargetGetQueryResults>
{
    private XAmzTargetGetQueryResults(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetQueryResults AmazonAthenaGetQueryResults = new("AmazonAthena.GetQueryResults");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetQueryResults, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetQueryResults => onAmazonAthenaGetQueryResults(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetQueryResults, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetQueryResults) onAmazonAthenaGetQueryResults();
        else otherwise(Value);
    }
}
