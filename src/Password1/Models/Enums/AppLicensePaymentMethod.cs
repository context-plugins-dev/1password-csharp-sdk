using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AppLicensePaymentMethod>))]
public sealed record AppLicensePaymentMethod : OpenStringEnum<AppLicensePaymentMethod>
{
    private AppLicensePaymentMethod(string value) : base(value)
    {
    }

    public static readonly AppLicensePaymentMethod CreditCard = new("CreditCard");

    public static readonly AppLicensePaymentMethod Invoice = new("Invoice");

    public TResult Match<TResult>(Func<TResult> onCreditCard,
        Func<TResult> onInvoice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreditCard => onCreditCard(),
            _ when this == Invoice => onInvoice(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreditCard, Action onInvoice, Action<string> otherwise)
    {
        if (this == CreditCard) onCreditCard();
        else if (this == Invoice) onInvoice();
        else otherwise(Value);
    }
}
