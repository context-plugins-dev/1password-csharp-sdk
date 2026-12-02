using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The patch operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OpSaaSManagerScimApi>))]
public sealed record OpSaaSManagerScimApi : OpenStringEnum<OpSaaSManagerScimApi>
{
    private OpSaaSManagerScimApi(string value) : base(value)
    {
    }

    public static readonly OpSaaSManagerScimApi Add = new("add");

    public static readonly OpSaaSManagerScimApi Remove = new("remove");

    public static readonly OpSaaSManagerScimApi Replace = new("replace");

    public TResult Match<TResult>(Func<TResult> onAdd,
        Func<TResult> onRemove,
        Func<TResult> onReplace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Remove => onRemove(),
            _ when this == Replace => onReplace(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd, Action onRemove, Action onReplace, Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Remove) onRemove();
        else if (this == Replace) onReplace();
        else otherwise(Value);
    }
}
