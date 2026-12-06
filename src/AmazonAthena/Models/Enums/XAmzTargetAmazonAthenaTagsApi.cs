using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaTagsApi>))]
public sealed class XAmzTargetAmazonAthenaTagsApi : OpenStringEnum<XAmzTargetAmazonAthenaTagsApi>
{
    private XAmzTargetAmazonAthenaTagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaTagsApi AmazonAthenaListTagsForResource = new(
        "AmazonAthena.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListTagsForResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListTagsForResource => onAmazonAthenaListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListTagsForResource, Action<string> otherwise)
    {
        if (this == AmazonAthenaListTagsForResource) onAmazonAthenaListTagsForResource();
        else otherwise(Value);
    }
}
