using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApplicationDpuSizes>))]
public sealed class XAmzTargetListApplicationDpuSizes : OpenStringEnum<XAmzTargetListApplicationDpuSizes>
{
    private XAmzTargetListApplicationDpuSizes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApplicationDpuSizes AmazonAthenaListApplicationDpuSizes = new(
        "AmazonAthena.ListApplicationDPUSizes");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListApplicationDpuSizes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListApplicationDpuSizes => onAmazonAthenaListApplicationDpuSizes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListApplicationDpuSizes, Action<string> otherwise)
    {
        if (this == AmazonAthenaListApplicationDpuSizes) onAmazonAthenaListApplicationDpuSizes();
        else otherwise(Value);
    }
}
