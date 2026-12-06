using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSystemTableConfiguration>))]
public sealed class XAmzTargetDeleteSystemTableConfiguration : OpenStringEnum<XAmzTargetDeleteSystemTableConfiguration>
{
    private XAmzTargetDeleteSystemTableConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSystemTableConfiguration AmazonAthenaDeleteSystemTableConfiguration = new(
        "AmazonAthena.DeleteSystemTableConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaDeleteSystemTableConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaDeleteSystemTableConfiguration => onAmazonAthenaDeleteSystemTableConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaDeleteSystemTableConfiguration, Action<string> otherwise)
    {
        if (this == AmazonAthenaDeleteSystemTableConfiguration) onAmazonAthenaDeleteSystemTableConfiguration();
        else otherwise(Value);
    }
}
