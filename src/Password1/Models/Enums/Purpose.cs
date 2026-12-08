using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// Some item types, Login and Password, have fields used for autofill. This property indicates that purpose and is required for some item types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Purpose>))]
public sealed class Purpose : OpenStringEnum<Purpose>
{
    private Purpose(string value) : base(value)
    {
    }

    public static readonly Purpose Member = new("");

    public static readonly Purpose Username = new("USERNAME");

    public static readonly Purpose Password = new("PASSWORD");

    public static readonly Purpose Notes = new("NOTES");

    public TResult Match<TResult>(Func<TResult> onMember,
        Func<TResult> onUsername,
        Func<TResult> onPassword,
        Func<TResult> onNotes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Member => onMember(),
            _ when this == Username => onUsername(),
            _ when this == Password => onPassword(),
            _ when this == Notes => onNotes(),
            _ => otherwise(Value)
        };

    public void Match(Action onMember, Action onUsername, Action onPassword, Action onNotes, Action<string> otherwise)
    {
        if (this == Member) onMember();
        else if (this == Username) onUsername();
        else if (this == Password) onPassword();
        else if (this == Notes) onNotes();
        else otherwise(Value);
    }
}
