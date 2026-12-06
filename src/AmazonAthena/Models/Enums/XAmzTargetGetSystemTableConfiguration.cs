using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSystemTableConfiguration>))]
public sealed class XAmzTargetGetSystemTableConfiguration : OpenStringEnum<XAmzTargetGetSystemTableConfiguration>
{
    private XAmzTargetGetSystemTableConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSystemTableConfiguration AmazonAthenaGetSystemTableConfiguration = new(
        "AmazonAthena.GetSystemTableConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetSystemTableConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetSystemTableConfiguration => onAmazonAthenaGetSystemTableConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetSystemTableConfiguration, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetSystemTableConfiguration) onAmazonAthenaGetSystemTableConfiguration();
        else otherwise(Value);
    }
}
