namespace EVO.AutoPorter.Core.Models;
public enum AssetCategory { Outfit, Pickaxe, Emote, Map, Other }
public sealed class AssetRecord
{
 public Guid Id { get; set; } = Guid.NewGuid();
 public string? AssetCode { get; set; }
 public required string Name { get; set; }
 public AssetCategory Category { get; set; }
 public string SourceVersion { get; set; } = "Unknown";
 public string? SourceDirectory { get; set; }
 public string? MetadataJson { get; set; }
 public DateTimeOffset ImportedAt { get; set; } = DateTimeOffset.UtcNow;
}