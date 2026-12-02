using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The type of the vault.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1PasswordConnectServerVaultsApi>))]
public sealed record Type1PasswordConnectServerVaultsApi : OpenStringEnum<Type1PasswordConnectServerVaultsApi>
{
    private Type1PasswordConnectServerVaultsApi(string value) : base(value)
    {
    }

    public static readonly Type1PasswordConnectServerVaultsApi UserCreated = new("USER_CREATED");

    public static readonly Type1PasswordConnectServerVaultsApi Personal = new("PERSONAL");

    public static readonly Type1PasswordConnectServerVaultsApi Everyone = new("EVERYONE");

    public static readonly Type1PasswordConnectServerVaultsApi Transfer = new("TRANSFER");

    public TResult Match<TResult>(Func<TResult> onUserCreated,
        Func<TResult> onPersonal,
        Func<TResult> onEveryone,
        Func<TResult> onTransfer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UserCreated => onUserCreated(),
            _ when this == Personal => onPersonal(),
            _ when this == Everyone => onEveryone(),
            _ when this == Transfer => onTransfer(),
            _ => otherwise(Value)
        };

    public void Match(Action onUserCreated,
        Action onPersonal,
        Action onEveryone,
        Action onTransfer,
        Action<string> otherwise)
    {
        if (this == UserCreated) onUserCreated();
        else if (this == Personal) onPersonal();
        else if (this == Everyone) onEveryone();
        else if (this == Transfer) onTransfer();
        else otherwise(Value);
    }
}
