using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PersonValueType>))]
public sealed record PersonValueType : OpenStringEnum<PersonValueType>
{
    private PersonValueType(string value) : base(value)
    {
    }

    public static readonly PersonValueType Contact = new("Contact");

    public static readonly PersonValueType User = new("User");

    public TResult Match<TResult>(Func<TResult> onContact, Func<TResult> onUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contact => onContact(),
            _ when this == User => onUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onContact, Action onUser, Action<string> otherwise)
    {
        if (this == Contact) onContact();
        else if (this == User) onUser();
        else otherwise(Value);
    }
}
