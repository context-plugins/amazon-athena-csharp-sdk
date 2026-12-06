using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The state of the workgroup: ENABLED or DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonAthenaWorkGroupsApi>))]
public sealed class StateAmazonAthenaWorkGroupsApi : OpenStringEnum<StateAmazonAthenaWorkGroupsApi>
{
    private StateAmazonAthenaWorkGroupsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonAthenaWorkGroupsApi Enabled = new("ENABLED");

    public static readonly StateAmazonAthenaWorkGroupsApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
