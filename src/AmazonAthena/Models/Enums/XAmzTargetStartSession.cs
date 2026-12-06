using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartSession>))]
public sealed class XAmzTargetStartSession : OpenStringEnum<XAmzTargetStartSession>
{
    private XAmzTargetStartSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartSession AmazonAthenaStartSession = new("AmazonAthena.StartSession");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaStartSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaStartSession => onAmazonAthenaStartSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaStartSession, Action<string> otherwise)
    {
        if (this == AmazonAthenaStartSession) onAmazonAthenaStartSession();
        else otherwise(Value);
    }
}
