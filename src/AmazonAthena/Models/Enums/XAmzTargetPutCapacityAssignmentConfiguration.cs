using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutCapacityAssignmentConfiguration>))]
public sealed class XAmzTargetPutCapacityAssignmentConfiguration : OpenStringEnum<XAmzTargetPutCapacityAssignmentConfiguration>
{
    private XAmzTargetPutCapacityAssignmentConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutCapacityAssignmentConfiguration AmazonAthenaPutCapacityAssignmentConfiguration = new(
        "AmazonAthena.PutCapacityAssignmentConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaPutCapacityAssignmentConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonAthenaPutCapacityAssignmentConfiguration => onAmazonAthenaPutCapacityAssignmentConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaPutCapacityAssignmentConfiguration, Action<string> otherwise)
    {
        if (this == AmazonAthenaPutCapacityAssignmentConfiguration) onAmazonAthenaPutCapacityAssignmentConfiguration();
        else otherwise(Value);
    }
}
