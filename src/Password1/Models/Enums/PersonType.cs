using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PersonType>))]
public sealed record PersonType : OpenStringEnum<PersonType>
{
    private PersonType(string value) : base(value)
    {
    }

    public static readonly PersonType Employee = new("Employee");

    public static readonly PersonType Contractor = new("Contractor");

    public static readonly PersonType ServiceAccount = new("ServiceAccount");

    public static readonly PersonType External = new("External");

    public TResult Match<TResult>(Func<TResult> onEmployee,
        Func<TResult> onContractor,
        Func<TResult> onServiceAccount,
        Func<TResult> onExternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Employee => onEmployee(),
            _ when this == Contractor => onContractor(),
            _ when this == ServiceAccount => onServiceAccount(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmployee,
        Action onContractor,
        Action onServiceAccount,
        Action onExternal,
        Action<string> otherwise)
    {
        if (this == Employee) onEmployee();
        else if (this == Contractor) onContractor();
        else if (this == ServiceAccount) onServiceAccount();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
