using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetResourceDashboard>))]
public sealed class XAmzTargetGetResourceDashboard : OpenStringEnum<XAmzTargetGetResourceDashboard>
{
    private XAmzTargetGetResourceDashboard(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetResourceDashboard AmazonAthenaGetResourceDashboard = new(
        "AmazonAthena.GetResourceDashboard");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetResourceDashboard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetResourceDashboard => onAmazonAthenaGetResourceDashboard(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetResourceDashboard, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetResourceDashboard) onAmazonAthenaGetResourceDashboard();
        else otherwise(Value);
    }
}
