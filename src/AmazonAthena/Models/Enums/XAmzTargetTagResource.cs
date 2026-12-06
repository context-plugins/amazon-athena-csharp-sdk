using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AmazonAthenaTagResource = new("AmazonAthena.TagResource");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaTagResource => onAmazonAthenaTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaTagResource, Action<string> otherwise)
    {
        if (this == AmazonAthenaTagResource) onAmazonAthenaTagResource();
        else otherwise(Value);
    }
}
