using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContractType>))]
public sealed record ContractType : OpenStringEnum<ContractType>
{
    private ContractType(string value) : base(value)
    {
    }

    public static readonly ContractType OrderForm = new("OrderForm");

    public static readonly ContractType Msa = new("MSA");

    public static readonly ContractType GenericContract = new("GenericContract");

    public static readonly ContractType PurchaseOrder = new("PurchaseOrder");

    public static readonly ContractType Subscription = new("Subscription");

    public TResult Match<TResult>(Func<TResult> onOrderForm,
        Func<TResult> onMsa,
        Func<TResult> onGenericContract,
        Func<TResult> onPurchaseOrder,
        Func<TResult> onSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OrderForm => onOrderForm(),
            _ when this == Msa => onMsa(),
            _ when this == GenericContract => onGenericContract(),
            _ when this == PurchaseOrder => onPurchaseOrder(),
            _ when this == Subscription => onSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onOrderForm,
        Action onMsa,
        Action onGenericContract,
        Action onPurchaseOrder,
        Action onSubscription,
        Action<string> otherwise)
    {
        if (this == OrderForm) onOrderForm();
        else if (this == Msa) onMsa();
        else if (this == GenericContract) onGenericContract();
        else if (this == PurchaseOrder) onPurchaseOrder();
        else if (this == Subscription) onSubscription();
        else otherwise(Value);
    }
}
