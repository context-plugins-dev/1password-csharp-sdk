using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type1PasswordConnectItemsApi>))]
public sealed class Type1PasswordConnectItemsApi : OpenStringEnum<Type1PasswordConnectItemsApi>
{
    private Type1PasswordConnectItemsApi(string value) : base(value)
    {
    }

    public static readonly Type1PasswordConnectItemsApi String = new("STRING");

    public static readonly Type1PasswordConnectItemsApi Email = new("EMAIL");

    public static readonly Type1PasswordConnectItemsApi Concealed = new("CONCEALED");

    public static readonly Type1PasswordConnectItemsApi Url = new("URL");

    public static readonly Type1PasswordConnectItemsApi Totp = new("TOTP");

    public static readonly Type1PasswordConnectItemsApi Date = new("DATE");

    public static readonly Type1PasswordConnectItemsApi MonthYear = new("MONTH_YEAR");

    public static readonly Type1PasswordConnectItemsApi Menu = new("MENU");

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
