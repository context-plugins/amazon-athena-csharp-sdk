using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateSystemTableConfiguration>))]
public sealed class XAmzTargetUpdateSystemTableConfiguration : OpenStringEnum<XAmzTargetUpdateSystemTableConfiguration>
{
    private XAmzTargetUpdateSystemTableConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateSystemTableConfiguration AmazonAthenaUpdateSystemTableConfiguration = new(
        "AmazonAthena.UpdateSystemTableConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdateSystemTableConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdateSystemTableConfiguration => onAmazonAthenaUpdateSystemTableConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdateSystemTableConfiguration, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdateSystemTableConfiguration) onAmazonAthenaUpdateSystemTableConfiguration();
        else otherwise(Value);
    }
}
