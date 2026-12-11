using GitExtensions.Extensibility.Translations.Xliff;

namespace GitExtensions.Extensibility.Translations;

public static class Translator
{
    private const string EnglishTranslationName = "English";

    // Try to cache the translation as long as possible
    private static IDictionary<string, TranslationFile> _translation = new Dictionary<string, TranslationFile>();
    private static string? _name;

    public static IDictionary<string, TranslationFile> GetTranslation(string? translationName)
    {
        if (string.IsNullOrEmpty(translationName))
        {
            _translation = new Dictionary<string, TranslationFile>();
        }
        else if (translationName != _name)
        {
            _translation = new Dictionary<string, TranslationFile>();
            string translationsDir = GetTranslationDir();
            if (Directory.Exists(translationsDir))
            {
                // Callers apply every file in turn, and a file without an item hands back the neutral text,
                // so the main file (e.g. German.xlf) must come after the plugin file (German.Plugins.xlf) to
                // win. Windows happened to list it last; other file systems do not order the listing.
                IEnumerable<string> result = Directory.EnumerateFiles(translationsDir, translationName + "*.xlf")
                    .OrderBy(file => Path.GetFileNameWithoutExtension(file).Length == translationName.Length)
                    .ThenBy(file => file, StringComparer.Ordinal);
                foreach (string file in result)
                {
                    string name = Path.GetFileNameWithoutExtension(file)[translationName.Length..];
                    if (name.Length > 0 && name[0] != '.')
                    {
                        // Another translation whose name starts with this one, such as "Spanish (Argentina)"
                        // for "Spanish" or "th_TH" for "th". Which one won depended on the file system's order.
                        continue;
                    }

                    TranslationFile t = TranslationSerializer.Deserialize(file) ??
                            new TranslationFile();
                    t.SourceLanguage = t.TranslationCategories.FirstOrDefault()?.SourceLanguage;
                    t.TargetLanguage = t.TranslationCategories.FirstOrDefault()?.TargetLanguage;
                    _translation[name] = t;
                }
            }
        }

        _name = translationName;
        return _translation;
    }

    public static string GetTranslationDir()
    {
        return Path.Join(Path.GetDirectoryName(typeof(Translator).Assembly.Location)!, "Translation");
    }

    public static string[] GetAllTranslations()
    {
        List<string> translations = [];
        try
        {
            string translationDir = GetTranslationDir();
            if (!Directory.Exists(translationDir))
            {
                return [];
            }

            foreach (string fileName in Directory.GetFiles(translationDir, "*.xlf"))
            {
                string name = Path.GetFileNameWithoutExtension(fileName);
                if (name.IndexOf('.') > 0)
                {
                    continue;
                }

                if (string.Compare(EnglishTranslationName, name, StringComparison.CurrentCultureIgnoreCase) == 0)
                {
                    continue;
                }

                translations.Add(name);
            }
        }
        catch
        {
        }

        return [.. translations];
    }

    public static void Translate(ITranslate obj, string? translationName)
    {
        IDictionary<string, TranslationFile> translation = GetTranslation(translationName);
        if (translation.Count == 0)
        {
            return;
        }

        foreach (KeyValuePair<string, TranslationFile> pair in translation)
        {
            obj.TranslateItems(pair.Value);
        }
    }
}
