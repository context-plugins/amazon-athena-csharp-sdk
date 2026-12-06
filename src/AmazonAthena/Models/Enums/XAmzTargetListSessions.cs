using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSessions>))]
public sealed class XAmzTargetListSessions : OpenStringEnum<XAmzTargetListSessions>
{
    private XAmzTargetListSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSessions AmazonAthenaListSessions = new("AmazonAthena.ListSessions");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListSessions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListSessions => onAmazonAthenaListSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListSessions, Action<string> otherwise)
    {
        if (this == AmazonAthenaListSessions) onAmazonAthenaListSessions();
        else otherwise(Value);
    }
}
