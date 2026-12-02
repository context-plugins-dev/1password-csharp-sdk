using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The 1Password account type for the customer. Individual (I) or Family (F). Team and business accounts are not supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccountType>))]
public sealed record AccountType : OpenStringEnum<AccountType>
{
    private AccountType(string value) : base(value)
    {
    }

    public static readonly AccountType I = new("I");

    public static readonly AccountType F = new("F");

    public TResult Match<TResult>(Func<TResult> onI, Func<TResult> onF, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == I => onI(),
            _ when this == F => onF(),
            _ => otherwise(Value)
        };

    public void Match(Action onI, Action onF, Action<string> otherwise)
    {
        if (this == I) onI();
        else if (this == F) onF();
        else otherwise(Value);
    }
}
