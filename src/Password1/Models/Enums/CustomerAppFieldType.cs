using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CustomerAppFieldType>))]
public sealed record CustomerAppFieldType : OpenStringEnum<CustomerAppFieldType>
{
    private CustomerAppFieldType(string value) : base(value)
    {
    }

    public static readonly CustomerAppFieldType Number = new("Number");

    public static readonly CustomerAppFieldType Text = new("Text");

    public static readonly CustomerAppFieldType Option = new("Option");

    public static readonly CustomerAppFieldType Date = new("Date");

    public static readonly CustomerAppFieldType Link = new("Link");

    public static readonly CustomerAppFieldType Person = new("Person");

    public static readonly CustomerAppFieldType Email = new("Email");

    public static readonly CustomerAppFieldType Currency = new("Currency");

    public TResult Match<TResult>(Func<TResult> onNumber,
        Func<TResult> onText,
        Func<TResult> onOption,
        Func<TResult> onDate,
        Func<TResult> onLink,
        Func<TResult> onPerson,
        Func<TResult> onEmail,
        Func<TResult> onCurrency,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Number => onNumber(),
            _ when this == Text => onText(),
            _ when this == Option => onOption(),
            _ when this == Date => onDate(),
            _ when this == Link => onLink(),
            _ when this == Person => onPerson(),
            _ when this == Email => onEmail(),
            _ when this == Currency => onCurrency(),
            _ => otherwise(Value)
        };

    public void Match(Action onNumber,
        Action onText,
        Action onOption,
        Action onDate,
        Action onLink,
        Action onPerson,
        Action onEmail,
        Action onCurrency,
        Action<string> otherwise)
    {
        if (this == Number) onNumber();
        else if (this == Text) onText();
        else if (this == Option) onOption();
        else if (this == Date) onDate();
        else if (this == Link) onLink();
        else if (this == Person) onPerson();
        else if (this == Email) onEmail();
        else if (this == Currency) onCurrency();
        else otherwise(Value);
    }
}
