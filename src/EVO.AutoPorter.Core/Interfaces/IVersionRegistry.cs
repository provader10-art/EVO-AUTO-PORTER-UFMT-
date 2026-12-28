using EVO.AutoPorter.Core.Models;
namespace EVO.AutoPorter.Core.Interfaces;
public interface IVersionRegistry { IReadOnlyCollection<VersionProfile> Profiles { get; } VersionProfile? Find(string id); void Register(IVersionAdapter adapter); IVersionAdapter? Resolve(string id); }