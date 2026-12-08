using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Item = new("ITEM");

    public static readonly TypeEnum Vault = new("VAULT");

    public TResult Match<TResult>(Func<TResult> onItem, Func<TResult> onVault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Item => onItem(),
            _ when this == Vault => onVault(),
            _ => otherwise(Value)
        };

    public void Match(Action onItem, Action onVault, Action<string> otherwise)
    {
        if (this == Item) onItem();
        else if (this == Vault) onVault();
        else otherwise(Value);
    }
}
