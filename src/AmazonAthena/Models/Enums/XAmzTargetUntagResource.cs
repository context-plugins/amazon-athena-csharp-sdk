using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AmazonAthenaUntagResource = new("AmazonAthena.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUntagResource => onAmazonAthenaUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUntagResource, Action<string> otherwise)
    {
        if (this == AmazonAthenaUntagResource) onAmazonAthenaUntagResource();
        else otherwise(Value);
    }
}
