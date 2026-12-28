using EVO.AutoPorter.Core.Interfaces;
using EVO.AutoPorter.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace EVO.AutoPorter.Infrastructure.Database;
public sealed class SqliteAssetLibrary(IDbContextFactory<AutoPorterDbContext> contextFactory) : IAssetLibrary
{
 public async Task<IReadOnlyList<AssetRecord>> SearchAsync(string? query, AssetCategory? category, CancellationToken cancellationToken = default)
 {
  await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
  var assets = db.Assets.AsNoTracking();
  if (!string.IsNullOrWhiteSpace(query)) assets = assets.Where(x => x.Name.Contains(query) || (x.AssetCode != null && x.AssetCode.Contains(query)));
  if (category.HasValue) assets = assets.Where(x => x.Category == category.Value);
  return await assets.OrderByDescending(x => x.ImportedAt).Take(250).ToListAsync(cancellationToken);
 }
 public async Task AddAsync(AssetRecord asset, CancellationToken cancellationToken = default)
 {
  await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
  db.Assets.Add(asset);
  await db.SaveChangesAsync(cancellationToken);
 }
}