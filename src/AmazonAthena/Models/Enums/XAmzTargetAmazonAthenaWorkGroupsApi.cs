using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaWorkGroupsApi>))]
public sealed class XAmzTargetAmazonAthenaWorkGroupsApi : OpenStringEnum<XAmzTargetAmazonAthenaWorkGroupsApi>
{
    private XAmzTargetAmazonAthenaWorkGroupsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaWorkGroupsApi AmazonAthenaCreateWorkGroup = new(
        "AmazonAthena.CreateWorkGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreateWorkGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreateWorkGroup => onAmazonAthenaCreateWorkGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreateWorkGroup, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreateWorkGroup) onAmazonAthenaCreateWorkGroup();
        else otherwise(Value);
    }
}
