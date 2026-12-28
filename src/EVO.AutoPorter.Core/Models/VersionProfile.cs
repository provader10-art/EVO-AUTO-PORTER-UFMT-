namespace EVO.AutoPorter.Core.Models;
public enum CompatibilityStatus { FullyTested, Supported, Experimental, PartiallySupported, Unsupported, UnknownVersion }
public sealed record VersionProfile(string Id, string DisplayName, string UnrealVersion, string? FortniteVersion, CompatibilityStatus Status, IReadOnlySet<string> Capabilities, string? Notes = null);