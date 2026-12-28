namespace EVO.AutoPorter.Core.Models;
public enum ProcessingStageStatus { Pending, Running, Succeeded, Warning, Failed, Skipped }
public sealed record ProcessingStageResult(string Stage, ProcessingStageStatus Status, string Message);
public sealed record ProcessingReport(Guid JobId, string AssetName, string SourceVersion, string TargetVersion, IReadOnlyList<ProcessingStageResult> Stages, DateTimeOffset CreatedAt);