using EVO.AutoPorter.Core.Interfaces;
using EVO.AutoPorter.Core.Models;
namespace EVO.AutoPorter.Infrastructure.Compatibility;
public sealed class VersionRegistry : IVersionRegistry
{
 private readonly Dictionary<string, IVersionAdapter> _adapters = new(StringComparer.OrdinalIgnoreCase);
 public IReadOnlyCollection<VersionProfile> Profiles => _adapters.Values.Select(x => x.Profile).ToArray();
 public VersionProfile? Find(string id) => Resolve(id)?.Profile;
 public void Register(IVersionAdapter adapter) => _adapters[adapter.Profile.Id] = adapter;
 public IVersionAdapter? Resolve(string id) => _adapters.GetValueOrDefault(id);
}