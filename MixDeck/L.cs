using System.Globalization;
using System.Text.Json;
using System.Windows;

namespace MixDeck;

internal static class L
{
    internal sealed record Locale(string Code, string Name);
    internal static readonly Locale[] Languages =
    [
        new("en", "English"), new("ru", "Русский"), new("de", "Deutsch"),
        new("es", "Español"), new("fr", "Français"), new("pt-BR", "Português (BR)"),
        new("uk", "Українська"), new("zh-CN", "简体中文"), new("ja", "日本語"), new("ko", "한국어")
    ];

    internal static Dictionary<string,string> Read(string code)
    {
        using var stream=typeof(L).Assembly.GetManifestResourceStream("lang."+code+".json");
        return stream==null ? new() : JsonSerializer.Deserialize<Dictionary<string,string>>(stream) ?? new();
    }

    static readonly Dictionary<string,string> english=Read("en");
    // Updated only on the UI thread. Background file readers can look up messages concurrently.
    static volatile Dictionary<string,string> active=english;
    public static string T(string key) => active.GetValueOrDefault(key) ?? english.GetValueOrDefault(key) ?? key;
    public static string T(string key,object? value) => string.Format(CultureInfo.CurrentUICulture,T(key),value);

    internal static Locale Use(string? code)
    {
        var language=Languages.FirstOrDefault(x=>x.Code==code) ?? Languages[0];
        var messages=language.Code=="en" ? english : Read(language.Code);
        if(messages.Count==0) { language=Languages[0]; messages=english; }
        active=messages;
        CultureInfo.CurrentUICulture=CultureInfo.GetCultureInfo(language.Code);
        if(Application.Current is { } app)
            foreach(string key in english.Keys)
                app.Resources["loc."+key]=T(key);
        return language;
    }
}
