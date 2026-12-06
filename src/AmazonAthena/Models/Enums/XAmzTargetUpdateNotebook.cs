using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateNotebook>))]
public sealed class XAmzTargetUpdateNotebook : OpenStringEnum<XAmzTargetUpdateNotebook>
{
    private XAmzTargetUpdateNotebook(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateNotebook AmazonAthenaUpdateNotebook = new("AmazonAthena.UpdateNotebook");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdateNotebook, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdateNotebook => onAmazonAthenaUpdateNotebook(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdateNotebook, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdateNotebook) onAmazonAthenaUpdateNotebook();
        else otherwise(Value);
    }
}
