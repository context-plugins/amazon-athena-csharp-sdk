using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaDatabasesApi>))]
public sealed class XAmzTargetAmazonAthenaDatabasesApi : OpenStringEnum<XAmzTargetAmazonAthenaDatabasesApi>
{
    private XAmzTargetAmazonAthenaDatabasesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaDatabasesApi AmazonAthenaGetDatabase = new("AmazonAthena.GetDatabase");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetDatabase, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetDatabase => onAmazonAthenaGetDatabase(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetDatabase, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetDatabase) onAmazonAthenaGetDatabase();
        else otherwise(Value);
    }
}
