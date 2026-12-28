using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace UFMT.FnAssetsLogic
{
    public sealed class EvoExportManifest
    {
        public int SchemaVersion { get; set; } = 1;
        public string Product { get; set; } = "EVO AUTO PORTER";
        public string AssetType { get; set; } = "";
        public string Codename { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Rarity { get; set; } = "";
        public string RarityColorHex { get; set; }
        public string Series { get; set; } = "";
        public string SeriesCodename { get; set; }
        public string FortniteVersion { get; set; } = "";
        public string UnrealVersion { get; set; } = "";
        public string PakFile { get; set; } = "";
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Writes a sidecar manifest for each successfully generated PAK.
    /// This preserves EVO metadata and compatibility provenance without
    /// claiming that display-only rarity colors are embedded in Fortnite assets.
    /// </summary>
    internal static class EvoExportManifestWriter
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        internal static string Write(string pakPath, string assetType, string codename,
            string displayName, string description, string rarity, string series,
            string fortniteVersion, string unrealVersion)
        {
            if (string.IsNullOrWhiteSpace(pakPath))
                throw new ArgumentException("A PAK output path is required.", nameof(pakPath));

            var customRarity = EvoMetadataProfiles.GetRarities()
                .FirstOrDefault(x => string.Equals(x.Name, rarity, StringComparison.OrdinalIgnoreCase));
            AssetCreatorHelper.SeriesCodenames.TryGetValue(series ?? "", out string seriesCodename);

            var manifest = new EvoExportManifest
            {
                AssetType = assetType,
                Codename = codename,
                DisplayName = displayName,
                Description = description,
                Rarity = rarity,
                RarityColorHex = customRarity?.ColorHex,
                Series = series,
                SeriesCodename = seriesCodename,
                FortniteVersion = fortniteVersion,
                UnrealVersion = unrealVersion,
                PakFile = Path.GetFileName(pakPath)
            };

            string manifestPath = Path.ChangeExtension(pakPath, ".evo.json");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(manifestPath)));
            File.WriteAllText(manifestPath, JsonSerializer.Serialize(manifest, Options));
            Log.Success($"Saved EVO export manifest: {Path.GetFileName(manifestPath)}");
            return manifestPath;
        }
    }
}
