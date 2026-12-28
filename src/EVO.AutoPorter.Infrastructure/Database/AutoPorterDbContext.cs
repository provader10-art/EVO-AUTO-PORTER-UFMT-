using EVO.AutoPorter.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace EVO.AutoPorter.Infrastructure.Database;
public sealed class AutoPorterDbContext(DbContextOptions<AutoPorterDbContext> options) : DbContext(options)
{
 public DbSet<AssetRecord> Assets => Set<AssetRecord>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
  modelBuilder.Entity<AssetRecord>(entity => { entity.HasKey(x => x.Id); entity.Property(x => x.Name).HasMaxLength(256).IsRequired(); entity.Property(x => x.AssetCode).HasMaxLength(128); entity.HasIndex(x => x.AssetCode); entity.HasIndex(x => x.Category); });
 }
}