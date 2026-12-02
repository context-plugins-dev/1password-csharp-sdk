using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The category of the item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category>))]
public sealed record Category : OpenStringEnum<Category>
{
    private Category(string value) : base(value)
    {
    }

    public static readonly Category Login = new("LOGIN");

    public static readonly Category Password = new("PASSWORD");

    public static readonly Category ApiCredential = new("API_CREDENTIAL");

    public static readonly Category Server = new("SERVER");

    public static readonly Category Database = new("DATABASE");

    public static readonly Category CreditCard = new("CREDIT_CARD");

    public static readonly Category Membership = new("MEMBERSHIP");

    public static readonly Category Passport = new("PASSPORT");

    public static readonly Category SoftwareLicense = new("SOFTWARE_LICENSE");

    public static readonly Category OutdoorLicense = new("OUTDOOR_LICENSE");

    public static readonly Category SecureNote = new("SECURE_NOTE");

    public static readonly Category WirelessRouter = new("WIRELESS_ROUTER");

    public static readonly Category BankAccount = new("BANK_ACCOUNT");

    public static readonly Category DriverLicense = new("DRIVER_LICENSE");

    public static readonly Category Identity = new("IDENTITY");

    public static readonly Category RewardProgram = new("REWARD_PROGRAM");

    public static readonly Category Document = new("DOCUMENT");

    public static readonly Category EmailAccount = new("EMAIL_ACCOUNT");

    public static readonly Category SocialSecurityNumber = new("SOCIAL_SECURITY_NUMBER");

    public static readonly Category MedicalRecord = new("MEDICAL_RECORD");

    public static readonly Category SshKey = new("SSH_KEY");

    public static readonly Category Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onLogin,
        Func<TResult> onPassword,
        Func<TResult> onApiCredential,
        Func<TResult> onServer,
        Func<TResult> onDatabase,
        Func<TResult> onCreditCard,
        Func<TResult> onMembership,
        Func<TResult> onPassport,
        Func<TResult> onSoftwareLicense,
        Func<TResult> onOutdoorLicense,
        Func<TResult> onSecureNote,
        Func<TResult> onWirelessRouter,
        Func<TResult> onBankAccount,
        Func<TResult> onDriverLicense,
        Func<TResult> onIdentity,
        Func<TResult> onRewardProgram,
        Func<TResult> onDocument,
        Func<TResult> onEmailAccount,
        Func<TResult> onSocialSecurityNumber,
        Func<TResult> onMedicalRecord,
        Func<TResult> onSshKey,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Login => onLogin(),
            _ when this == Password => onPassword(),
            _ when this == ApiCredential => onApiCredential(),
            _ when this == Server => onServer(),
            _ when this == Database => onDatabase(),
            _ when this == CreditCard => onCreditCard(),
            _ when this == Membership => onMembership(),
            _ when this == Passport => onPassport(),
            _ when this == SoftwareLicense => onSoftwareLicense(),
            _ when this == OutdoorLicense => onOutdoorLicense(),
            _ when this == SecureNote => onSecureNote(),
            _ when this == WirelessRouter => onWirelessRouter(),
            _ when this == BankAccount => onBankAccount(),
            _ when this == DriverLicense => onDriverLicense(),
            _ when this == Identity => onIdentity(),
            _ when this == RewardProgram => onRewardProgram(),
            _ when this == Document => onDocument(),
            _ when this == EmailAccount => onEmailAccount(),
            _ when this == SocialSecurityNumber => onSocialSecurityNumber(),
            _ when this == MedicalRecord => onMedicalRecord(),
            _ when this == SshKey => onSshKey(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogin,
        Action onPassword,
        Action onApiCredential,
        Action onServer,
        Action onDatabase,
        Action onCreditCard,
        Action onMembership,
        Action onPassport,
        Action onSoftwareLicense,
        Action onOutdoorLicense,
        Action onSecureNote,
        Action onWirelessRouter,
        Action onBankAccount,
        Action onDriverLicense,
        Action onIdentity,
        Action onRewardProgram,
        Action onDocument,
        Action onEmailAccount,
        Action onSocialSecurityNumber,
        Action onMedicalRecord,
        Action onSshKey,
        Action onCustom,
        Action<string> otherwise)
    {
        if (this == Login) onLogin();
        else if (this == Password) onPassword();
        else if (this == ApiCredential) onApiCredential();
        else if (this == Server) onServer();
        else if (this == Database) onDatabase();
        else if (this == CreditCard) onCreditCard();
        else if (this == Membership) onMembership();
        else if (this == Passport) onPassport();
        else if (this == SoftwareLicense) onSoftwareLicense();
        else if (this == OutdoorLicense) onOutdoorLicense();
        else if (this == SecureNote) onSecureNote();
        else if (this == WirelessRouter) onWirelessRouter();
        else if (this == BankAccount) onBankAccount();
        else if (this == DriverLicense) onDriverLicense();
        else if (this == Identity) onIdentity();
        else if (this == RewardProgram) onRewardProgram();
        else if (this == Document) onDocument();
        else if (this == EmailAccount) onEmailAccount();
        else if (this == SocialSecurityNumber) onSocialSecurityNumber();
        else if (this == MedicalRecord) onMedicalRecord();
        else if (this == SshKey) onSshKey();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
