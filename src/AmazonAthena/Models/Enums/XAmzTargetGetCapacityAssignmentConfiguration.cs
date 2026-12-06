using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCapacityAssignmentConfiguration>))]
public sealed class XAmzTargetGetCapacityAssignmentConfiguration : OpenStringEnum<XAmzTargetGetCapacityAssignmentConfiguration>
{
    private XAmzTargetGetCapacityAssignmentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCapacityAssignmentConfiguration AmazonAthenaGetCapacityAssignmentConfiguration = new(
        "AmazonAthena.GetCapacityAssignmentConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetCapacityAssignmentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonAthenaGetCapacityAssignmentConfiguration => onAmazonAthenaGetCapacityAssignmentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetCapacityAssignmentConfiguration, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetCapacityAssignmentConfiguration) onAmazonAthenaGetCapacityAssignmentConfiguration();
        else otherwise(Value);
    }
}
