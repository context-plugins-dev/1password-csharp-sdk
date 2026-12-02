using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The state of the item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed record State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Archived = new("ARCHIVED");

    public static readonly State Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onArchived, Func<TResult> onDeleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Archived => onArchived(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onArchived, Action onDeleted, Action<string> otherwise)
    {
        if (this == Archived) onArchived();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
