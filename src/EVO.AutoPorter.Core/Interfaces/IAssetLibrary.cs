using EVO.AutoPorter.Core.Models;
namespace EVO.AutoPorter.Core.Interfaces;
public interface IAssetLibrary
{
 Task<IReadOnlyList<AssetRecord>> SearchAsync(string? query, AssetCategory? category, CancellationToken cancellationToken = default);
 Task AddAsync(AssetRecord asset, CancellationToken cancellationToken = default);
}