using EVO.AutoPorter.Core.Models;
namespace EVO.AutoPorter.Core.Interfaces;
public interface IVersionAdapter
{
 VersionProfile Profile { get; }
 bool CanProcess(AssetCategory category);
 Task<CompatibilityAssessment> AssessAsync(AssetCategory category, string sourceVersion, CancellationToken cancellationToken);
}
public sealed record CompatibilityAssessment(bool IsCompatible, CompatibilityStatus Status, IReadOnlyList<string> Warnings, IReadOnlyList<string> MissingCapabilities);