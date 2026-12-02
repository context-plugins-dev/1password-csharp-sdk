using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The type of the field.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum String = new("STRING");

    public static readonly TypeEnum Email = new("EMAIL");

    public static readonly TypeEnum Concealed = new("CONCEALED");

    public static readonly TypeEnum Url = new("URL");

    public static readonly TypeEnum Totp = new("TOTP");

    public static readonly TypeEnum Date = new("DATE");

    public static readonly TypeEnum MonthYear = new("MONTH_YEAR");

    public static readonly TypeEnum Menu = new("MENU");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onEmail,
        Func<TResult> onConcealed,
        Func<TResult> onUrl,
        Func<TResult> onTotp,
        Func<TResult> onDate,
        Func<TResult> onMonthYear,
        Func<TResult> onMenu,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Email => onEmail(),
            _ when this == Concealed => onConcealed(),
            _ when this == Url => onUrl(),
            _ when this == Totp => onTotp(),
            _ when this == Date => onDate(),
            _ when this == MonthYear => onMonthYear(),
            _ when this == Menu => onMenu(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onEmail,
        Action onConcealed,
        Action onUrl,
        Action onTotp,
        Action onDate,
        Action onMonthYear,
        Action onMenu,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Email) onEmail();
        else if (this == Concealed) onConcealed();
        else if (this == Url) onUrl();
        else if (this == Totp) onTotp();
        else if (this == Date) onDate();
        else if (this == MonthYear) onMonthYear();
        else if (this == Menu) onMenu();
        else otherwise(Value);
    }
}
