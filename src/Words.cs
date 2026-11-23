// The app's words, in the phone's language: from its translations (i18n/),
// which the phone reads; and the page's own words, which its markup names
// (data-t, data-t-placeholder), put in.

using PhoneAppWorld.wit.Imports.bek.host.v1_2_0;
using PhoneAppWorld.wit.Imports.bek.phone.v0_1_0;

namespace Todo;

public static class Words
{
    /// <summary>The word <paramref name="key"/>.</summary>
    public static string T(string key) => IWordsImports.Word(key, []);

    /// <summary>
    /// The word <paramref name="key"/>, given the number <paramref name="count"/>.
    /// </summary>
    public static string T(string key, int count) =>
        IWordsImports.Word(key, [("count", IWordsImports.Arg.Number(count))]);

    /// <summary>The words the markup under <paramref name="scope"/> names, put in.</summary>
    public static void Translate(uint scope)
    {
        foreach (var element in IDomImports.QueryAll(scope, "[data-t]"))
        {
            IDomImports.SetText(element, T(IDomImports.GetAttribute(element, "data-t") ?? ""));
        }
        foreach (var element in IDomImports.QueryAll(scope, "[data-t-placeholder]"))
        {
            var key = IDomImports.GetAttribute(element, "data-t-placeholder") ?? "";
            IDomImports.SetAttribute(element, "placeholder", T(key));
        }
    }
}
