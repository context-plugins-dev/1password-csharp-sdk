using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Read = new("READ");

    public static readonly ActionEnum Create = new("CREATE");

    public static readonly ActionEnum Update = new("UPDATE");

    public static readonly ActionEnum Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onRead,
        Func<TResult> onCreate,
        Func<TResult> onUpdate,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Read => onRead(),
            _ when this == Create => onCreate(),
            _ when this == Update => onUpdate(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onRead, Action onCreate, Action onUpdate, Action onDelete, Action<string> otherwise)
    {
        if (this == Read) onRead();
        else if (this == Create) onCreate();
        else if (this == Update) onUpdate();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
