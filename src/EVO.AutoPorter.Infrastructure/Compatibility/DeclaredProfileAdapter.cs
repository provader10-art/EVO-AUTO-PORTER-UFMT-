using EVO.AutoPorter.Core.Interfaces;
using EVO.AutoPorter.Core.Models;
namespace EVO.AutoPorter.Infrastructure.Compatibility;
// A declared profile is not evidence of compatibility. Unverified profiles must remain experimental or unknown.
public sealed class DeclaredProfileAdapter(VersionProfile profile) : IVersionAdapter
{
 public VersionProfile Profile { get; } = profile;
 public bool CanProcess(AssetCategory category) => Profile.Capabilities.Contains(category.ToString());
 public Task<CompatibilityAssessment> AssessAsync(AssetCategory category, string sourceVersion, CancellationToken cancellationToken)
 {
  var supported = CanProcess(category);
  var warnings = new List<string> { "Profile declaration only; no real Fortnite build compatibility test has been recorded." };
  if (!supported) warnings.Add($"No declared {category} capability.");
  return Task.FromResult(new CompatibilityAssessment(supported && Profile.Status != CompatibilityStatus.Unsupported, supported ? Profile.Status : CompatibilityStatus.Unsupported, warnings, supported ? Array.Empty<string>() : new[] { category.ToString() }));
 }
}