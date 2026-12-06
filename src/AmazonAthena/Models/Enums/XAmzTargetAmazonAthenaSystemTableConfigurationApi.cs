using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaSystemTableConfigurationApi>))]
public sealed class XAmzTargetAmazonAthenaSystemTableConfigurationApi : OpenStringEnum<XAmzTargetAmazonAthenaSystemTableConfigurationApi>
{
    private XAmzTargetAmazonAthenaSystemTableConfigurationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaSystemTableConfigurationApi AmazonAthenaCreateSystemTableConfiguration = new(
        "AmazonAthena.CreateSystemTableConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreateSystemTableConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreateSystemTableConfiguration => onAmazonAthenaCreateSystemTableConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreateSystemTableConfiguration, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreateSystemTableConfiguration) onAmazonAthenaCreateSystemTableConfiguration();
        else otherwise(Value);
    }
}
