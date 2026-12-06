using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

/// <summary>
/// The workgroup state that will be updated for the given workgroup.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateUpdateWorkGroupInput>))]
public sealed class StateUpdateWorkGroupInput : OpenStringEnum<StateUpdateWorkGroupInput>
{
    private StateUpdateWorkGroupInput(string value) : base(value)
    {
    }

    public static readonly StateUpdateWorkGroupInput Enabled = new("ENABLED");

    public static readonly StateUpdateWorkGroupInput Disabled = new("DISABLED");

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
