using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DevicePlatform>))]
public sealed record DevicePlatform : OpenStringEnum<DevicePlatform>
{
    private DevicePlatform(string value) : base(value)
    {
    }

    public static readonly DevicePlatform Mac = new("Mac");

    public static readonly DevicePlatform Windows = new("Windows");

    public static readonly DevicePlatform IOs = new("iOS");

    public static readonly DevicePlatform Android = new("Android");

    public static readonly DevicePlatform ChromeOs = new("ChromeOS");

    public static readonly DevicePlatform Linux = new("Linux");

    public TResult Match<TResult>(Func<TResult> onMac,
        Func<TResult> onWindows,
        Func<TResult> onIOs,
        Func<TResult> onAndroid,
        Func<TResult> onChromeOs,
        Func<TResult> onLinux,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mac => onMac(),
            _ when this == Windows => onWindows(),
            _ when this == IOs => onIOs(),
            _ when this == Android => onAndroid(),
            _ when this == ChromeOs => onChromeOs(),
            _ when this == Linux => onLinux(),
            _ => otherwise(Value)
        };

    public void Match(Action onMac,
        Action onWindows,
        Action onIOs,
        Action onAndroid,
        Action onChromeOs,
        Action onLinux,
        Action<string> otherwise)
    {
        if (this == Mac) onMac();
        else if (this == Windows) onWindows();
        else if (this == IOs) onIOs();
        else if (this == Android) onAndroid();
        else if (this == ChromeOs) onChromeOs();
        else if (this == Linux) onLinux();
        else otherwise(Value);
    }
}
