using EVO.AutoPorter.Core.Interfaces;
using EVO.AutoPorter.Core.Models;
namespace EVO.AutoPorter.Infrastructure.Storage;
public sealed class AssetFolderIndexer(IAssetLibrary library) : IAssetFolderIndexer
{
 private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
 { ".uasset", ".uexp", ".ubulk", ".umap", ".psk", ".psa", ".fbx", ".png", ".jpg", ".jpeg", ".tga", ".dds", ".wav", ".json", ".pak" };

 public async Task<AssetFolderImportResult> IndexAsync(string rootDirectory, CancellationToken cancellationToken = default)
 {
  if (string.IsNullOrWhiteSpace(rootDirectory) || !Directory.Exists(rootDirectory))
   throw new DirectoryNotFoundException("The selected asset directory does not exist.");
  var warnings = new List<string>();
  var indexed = 0; var discovered = 0;
  foreach (var directory in Directory.EnumerateDirectories(rootDirectory, "*", SearchOption.AllDirectories).Prepend(rootDirectory))
  {
   cancellationToken.ThrowIfCancellationRequested();
   string[] files;
   try { files = Directory.EnumerateFiles(directory).Where(f => SupportedExtensions.Contains(Path.GetExtension(f))).ToArray(); }
   catch (UnauthorizedAccessException) { warnings.Add($"Access denied: {directory}"); continue; }
   if (files.Length == 0) continue;
   discovered += files.Length;
   var folderName = Path.GetFileName(directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
   var category = InferCategory(directory);
   var record = new AssetRecord
   {
    Name = string.IsNullOrWhiteSpace(folderName) ? directory : folderName,
    AssetCode = folderName,
    Category = category,
    SourceDirectory = directory,
    SourceVersion = "Unspecified"
   };
   await library.AddAsync(record, cancellationToken);
   indexed++;
  }
  return new AssetFolderImportResult(indexed, discovered, warnings);
 }

 private static AssetCategory InferCategory(string path)
 {
  var normalized = path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
  if (normalized.Contains($"{Path.DirectorySeparatorChar}Pickaxes", StringComparison.OrdinalIgnoreCase)) return AssetCategory.Pickaxe;
  if (normalized.Contains($"{Path.DirectorySeparatorChar}Emotes", StringComparison.OrdinalIgnoreCase)) return AssetCategory.Emote;
  if (normalized.Contains($"{Path.DirectorySeparatorChar}Outfits", StringComparison.OrdinalIgnoreCase) || normalized.Contains($"{Path.DirectorySeparatorChar}Skins", StringComparison.OrdinalIgnoreCase)) return AssetCategory.Outfit;
  if (normalized.Contains($"{Path.DirectorySeparatorChar}Maps", StringComparison.OrdinalIgnoreCase) || normalized.Contains($"{Path.DirectorySeparatorChar}Worlds", StringComparison.OrdinalIgnoreCase)) return AssetCategory.Map;
  return AssetCategory.Other;
 }
}