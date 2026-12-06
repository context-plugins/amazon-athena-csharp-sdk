using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPreparedStatements>))]
public sealed class XAmzTargetListPreparedStatements : OpenStringEnum<XAmzTargetListPreparedStatements>
{
    private XAmzTargetListPreparedStatements(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPreparedStatements AmazonAthenaListPreparedStatements = new(
        "AmazonAthena.ListPreparedStatements");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListPreparedStatements,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListPreparedStatements => onAmazonAthenaListPreparedStatements(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListPreparedStatements, Action<string> otherwise)
    {
        if (this == AmazonAthenaListPreparedStatements) onAmazonAthenaListPreparedStatements();
        else otherwise(Value);
    }
}
