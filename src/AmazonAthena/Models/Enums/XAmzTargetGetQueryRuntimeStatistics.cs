using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetQueryRuntimeStatistics>))]
public sealed class XAmzTargetGetQueryRuntimeStatistics : OpenStringEnum<XAmzTargetGetQueryRuntimeStatistics>
{
    private XAmzTargetGetQueryRuntimeStatistics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetQueryRuntimeStatistics AmazonAthenaGetQueryRuntimeStatistics = new(
        "AmazonAthena.GetQueryRuntimeStatistics");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetQueryRuntimeStatistics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetQueryRuntimeStatistics => onAmazonAthenaGetQueryRuntimeStatistics(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetQueryRuntimeStatistics, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetQueryRuntimeStatistics) onAmazonAthenaGetQueryRuntimeStatistics();
        else otherwise(Value);
    }
}
