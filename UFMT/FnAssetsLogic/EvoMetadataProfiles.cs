using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace UFMT.FnAssetsLogic
{
    public sealed class EvoSeriesDefinition
    {
        public string Name { get; set; } = "";
        public string Codename { get; set; } = "";
    }

    public sealed class EvoRarityDefinition
    {
        public string Name { get; set; } = "";
        public string QualityCodename { get; set; } = "";
        public string ColorHex { get; set; } = "#7657E8";
    }

    /// <summary>
    /// Stores EVO-specific display metadata without changing UFMT's built-in Fortnite enum mappings.
    /// Custom entries are merged into the existing dictionaries at application startup.
    /// </summary>
    public static class EvoMetadataProfiles
    {
        private const string SeriesKey = "EvoCustomSeriesV1";
        private const string RaritiesKey = "EvoCustomRaritiesV1";
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        public static List<EvoSeriesDefinition> GetSeries() => Read<List<EvoSeriesDefinition>>(SeriesKey) ?? new();
        public static List<EvoRarityDefinition> GetRarities() => Read<List<EvoRarityDefinition>>(RaritiesKey) ?? new();

        public static void Apply(IDictionary<string, string> series, IDictionary<string, string> rarities)
        {
            foreach (var item in GetSeries())
                if (IsValidName(item.Name) && IsValidCodename(item.Codename))
                    series[item.Name.Trim()] = item.Codename.Trim();

            foreach (var item in GetRarities())
                if (IsValidName(item.Name) && IsValidCodename(item.QualityCodename))
                    rarities[item.Name.Trim()] = item.QualityCodename.Trim();
        }

        public static bool AddSeries(string name, string codename, out string error)
        {
            error = Validate(name, codename);
            if (error.Length > 0) return false;
            var items = GetSeries();
            if (items.Any(x => x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            { error = "A series with that display name already exists."; return false; }
            items.Add(new EvoSeriesDefinition { Name = name.Trim(), Codename = codename.Trim() });
            Write(SeriesKey, items);
            return true;
        }

        public static bool AddRarity(string name, string qualityCodename, string colorHex, out string error)
        {
            error = Validate(name, qualityCodename);
            if (error.Length > 0) return false;
            if (!IsHexColor(colorHex))
            { error = "Color must be a six-digit hex value such as #7657E8."; return false; }
            var items = GetRarities();
            if (items.Any(x => x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            { error = "A rarity with that display name already exists."; return false; }
            items.Add(new EvoRarityDefinition { Name = name.Trim(), QualityCodename = qualityCodename.Trim(), ColorHex = colorHex.Trim().ToUpperInvariant() });
            Write(RaritiesKey, items);
            return true;
        }

        private static string Validate(string name, string codename)
        {
            if (!IsValidName(name)) return "Display name must contain 1–48 characters.";
            if (!IsValidCodename(codename)) return "Internal codename must contain 1–80 letters, numbers, or underscores.";
            return "";
        }

        private static bool IsValidName(string value) => !string.IsNullOrWhiteSpace(value) && value.Trim().Length <= 48;
        private static bool IsValidCodename(string value) => !string.IsNullOrWhiteSpace(value) && value.Length <= 80 && value.All(c => char.IsLetterOrDigit(c) || c == '_');
        private static bool IsHexColor(string value) => !string.IsNullOrWhiteSpace(value) && System.Text.RegularExpressions.Regex.IsMatch(value, "^#[0-9A-Fa-f]{6}$");

        private static T Read<T>(string key)
        {
            try
            {
                string json = AppSettings.GetValue(key, "");
                return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, JsonOptions);
            }
            catch { return default; }
        }

        private static void Write<T>(string key, T value) => AppSettings.SetValue(key, JsonSerializer.Serialize(value));
    }
}