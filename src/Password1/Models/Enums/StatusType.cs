using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The base status the device's status maps to. Custom statuses always map to one of these.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusType>))]
public sealed record StatusType : OpenStringEnum<StatusType>
{
    private StatusType(string value) : base(value)
    {
    }

    public static readonly StatusType New = new("New");

    public static readonly StatusType ReadyToDeploy = new("ReadyToDeploy");

    public static readonly StatusType Deployed = new("Deployed");

    public static readonly StatusType OutForRepair = new("OutForRepair");

    public static readonly StatusType Retired = new("Retired");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onReadyToDeploy,
        Func<TResult> onDeployed,
        Func<TResult> onOutForRepair,
        Func<TResult> onRetired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == ReadyToDeploy => onReadyToDeploy(),
            _ when this == Deployed => onDeployed(),
            _ when this == OutForRepair => onOutForRepair(),
            _ when this == Retired => onRetired(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onReadyToDeploy,
        Action onDeployed,
        Action onOutForRepair,
        Action onRetired,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == ReadyToDeploy) onReadyToDeploy();
        else if (this == Deployed) onDeployed();
        else if (this == OutForRepair) onOutForRepair();
        else if (this == Retired) onRetired();
        else otherwise(Value);
    }
}
