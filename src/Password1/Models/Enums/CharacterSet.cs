using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CharacterSet>))]
public sealed record CharacterSet : OpenStringEnum<CharacterSet>
{
    private CharacterSet(string value) : base(value)
    {
    }

    public static readonly CharacterSet Letters = new("LETTERS");

    public static readonly CharacterSet Digits = new("DIGITS");

    public static readonly CharacterSet Symbols = new("SYMBOLS");

    public TResult Match<TResult>(Func<TResult> onLetters,
        Func<TResult> onDigits,
        Func<TResult> onSymbols,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Letters => onLetters(),
            _ when this == Digits => onDigits(),
            _ when this == Symbols => onSymbols(),
            _ => otherwise(Value)
        };

    public void Match(Action onLetters, Action onDigits, Action onSymbols, Action<string> otherwise)
    {
        if (this == Letters) onLetters();
        else if (this == Digits) onDigits();
        else if (this == Symbols) onSymbols();
        else otherwise(Value);
    }
}
