using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Feature>))]
public sealed record Feature : OpenStringEnum<Feature>
{
    private Feature(string value) : base(value)
    {
    }

    public static readonly Feature Signinattempts = new("signinattempts");

    public static readonly Feature Itemusages = new("itemusages");

    public static readonly Feature Auditevents = new("auditevents");

    public TResult Match<TResult>(Func<TResult> onSigninattempts,
        Func<TResult> onItemusages,
        Func<TResult> onAuditevents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Signinattempts => onSigninattempts(),
            _ when this == Itemusages => onItemusages(),
            _ when this == Auditevents => onAuditevents(),
            _ => otherwise(Value)
        };

    public void Match(Action onSigninattempts, Action onItemusages, Action onAuditevents, Action<string> otherwise)
    {
        if (this == Signinattempts) onSigninattempts();
        else if (this == Itemusages) onItemusages();
        else if (this == Auditevents) onAuditevents();
        else otherwise(Value);
    }
}
