using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Globalization;
using Boyuan5629_codebase.Base;

namespace BMOUG2.Core
{
    public static class Language
    {
        private static readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        public static CultureInfo Info { get; } = CultureInfo.CurrentCulture;

        public static string CurrentLanguage => Info.Name.Replace("-", "_").ToLower();

        public static string UsingLanguage { internal set; get; } = string.Empty;

        private static Dictionary<string, string> Default { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "pause", "Press any key to continue..." },
            { "core.lang", "English(US)" },
            { "entr.help.title", "Welcome to the BMOUG2 application!" },
            { "entr.help.Usage", "Usage: BMOUG2 <option>" },
            { "entr.help.option", "Option: " },
            { "entr.help.help", "Show this help message and exit, If you pass other parameters on top of this one, it will show the usage format of the other parameters you passed in." },
            { "entr.help.v", "Show short version information and exit" },
            { "entr.help.version", "Show long version information and exit" },
            { "entr.help.gui", "Launch the application using a graphical user interface" },
            { "entr.help.tui", "Launch the application using a character user interface" },
            { "entr.help.cli", "Launch the application using a command-line interface" },
            { "entr.help.seekfolder", "Search for valid whitelist files in this folder, Default is: \"..\\\\\"" },
            { "entr.help.seek", "the same as --seekfolder" },
            { "entr.help.lang", "Set the language for the application" },

            { "gui.error.invalid_seek_path", "Invalid seek path. Please select a valid folder." },
            { "gui.error.invalid_player_name", "Invalid player name.\nMust start with a letter or underscore, and contain only letters, numbers, or underscores." },
            { "gui.error.no_server_selected", "Please select at least one server to export." },
            { "gui.error.no_uuid_generated", "Please generate a UUID first." },
            { "gui.error.no_player_name", "Please enter a player name." }
        };

        private static Dictionary<string, string> _LanguagePlaceholderMappingTable = new(StringComparer.OrdinalIgnoreCase);
        public static IReadOnlyDictionary<string, string> LanguagePlaceholderMappingTable => _LanguagePlaceholderMappingTable;

        public static void Load(string? lang = null)
        {
            if (lang == "Default")
            {
                _LanguagePlaceholderMappingTable = [];
                return;
            }
            
            
            string slang = (lang ?? CurrentLanguage).ToLower();

            string langJson;
            try
            {
                langJson = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Languages", slang + ".json"));

                _LanguagePlaceholderMappingTable = new(JsonSerializer.Deserialize<Dictionary<string, string>>(langJson, options) ?? new(StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);

                if (_LanguagePlaceholderMappingTable.Count == 0)
                {
                    Variable.Log.Add($"Fallback to en_us.json due to empty language file", Log_Builder.Level.Warning);
                    langJson = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Languages", "en_us.json"));
                    _LanguagePlaceholderMappingTable = new(JsonSerializer.Deserialize<Dictionary<string, string>>(langJson, options) ?? Default, StringComparer.OrdinalIgnoreCase);
                    UsingLanguage = "en_us";
                }
                else
                {
                    Variable.Log.Add
                        (slang.Equals("zh_cn", StringComparison.CurrentCultureIgnoreCase) ?
                        "语言文件加载成功，语言：" + slang : "Language file loaded successfully，Language: " + slang,
                        Log_Builder.Level.Info);
                    UsingLanguage = slang;
                }
            }
            catch (Exception)
            {
                Variable.Log.Add
                    (slang.Equals("zh_cn", StringComparison.CurrentCultureIgnoreCase) ?
                    "语言文件加载失败" : "Failed to load language file",
                    Log_Builder.Level.Error);
                UsingLanguage = "Default";
            }
        }

        public static string Get(string key)
        {
            if (_LanguagePlaceholderMappingTable.TryGetValue(key, out var value))
                return value;
            else if(Default.TryGetValue(key, out var defaultValue))
                return defaultValue;
            else
            {
                Variable.Log.Add($"Missing language key: {key}", Log_Builder.Level.Debug);
                return key; // Return the key itself if not found
            }
        }
    }
}
