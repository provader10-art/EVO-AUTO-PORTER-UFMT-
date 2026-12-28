using EVO.AutoPorter.Core.Models;
namespace EVO.AutoPorter.Core.Interfaces;
public sealed record AssetFolderImportResult(int DirectoriesIndexed, int FilesDiscovered, IReadOnlyList<string> Warnings);
public interface IAssetFolderIndexer
{
 Task<AssetFolderImportResult> IndexAsync(string rootDirectory, CancellationToken cancellationToken = default);
}