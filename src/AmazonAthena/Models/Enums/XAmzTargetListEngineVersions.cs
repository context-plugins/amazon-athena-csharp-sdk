using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEngineVersions>))]
public sealed class XAmzTargetListEngineVersions : OpenStringEnum<XAmzTargetListEngineVersions>
{
    private XAmzTargetListEngineVersions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEngineVersions AmazonAthenaListEngineVersions = new(
        "AmazonAthena.ListEngineVersions");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListEngineVersions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListEngineVersions => onAmazonAthenaListEngineVersions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListEngineVersions, Action<string> otherwise)
    {
        if (this == AmazonAthenaListEngineVersions) onAmazonAthenaListEngineVersions();
        else otherwise(Value);
    }
}
