using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListExecutors>))]
public sealed class XAmzTargetListExecutors : OpenStringEnum<XAmzTargetListExecutors>
{
    private XAmzTargetListExecutors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListExecutors AmazonAthenaListExecutors = new("AmazonAthena.ListExecutors");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListExecutors, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListExecutors => onAmazonAthenaListExecutors(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListExecutors, Action<string> otherwise)
    {
        if (this == AmazonAthenaListExecutors) onAmazonAthenaListExecutors();
        else otherwise(Value);
    }
}
