using System.IO;
using EVO.AutoPorter.Core.Interfaces;
using EVO.AutoPorter.Core.Models;
using EVO.AutoPorter.Infrastructure.Compatibility;
using EVO.AutoPorter.Infrastructure.Database;
using EVO.AutoPorter.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System.Windows;
namespace EVO.AutoPorter.App;
public partial class App : Application
{
 private IHost? _host;
 protected override async void OnStartup(StartupEventArgs e)
 {
  base.OnStartup(e);
  var root = AppContext.BaseDirectory;
  var data = Path.Combine(root, "data"); var logs = Path.Combine(root, "logs");
  Directory.CreateDirectory(data); Directory.CreateDirectory(logs);
  Log.Logger = new LoggerConfiguration().MinimumLevel.Information().WriteTo.File(Path.Combine(logs, "evo-.log"), rollingInterval: RollingInterval.Day).CreateLogger();
  _host = Host.CreateDefaultBuilder().UseSerilog().ConfigureServices(services =>
  {
   services.AddDbContextFactory<AutoPorterDbContext>(options => options.UseSqlite($"Data Source={Path.Combine(data, "evo-assets.db")}"));
   services.AddSingleton<IAssetLibrary, SqliteAssetLibrary>();
   services.AddSingleton<IAssetFolderIndexer, AssetFolderIndexer>();
   services.AddSingleton<IVersionRegistry>(_ =>
   {
    var registry = new VersionRegistry();
    registry.Register(new DeclaredProfileAdapter(new VersionProfile("unknown", "Unknown / Custom", "Unknown", null, CompatibilityStatus.UnknownVersion, new HashSet<string>(), "No verified adapter configured.")));
    return registry;
   });
   services.AddSingleton<MainWindow>();
  }).Build();
  await _host.StartAsync();
  await using (var scope = _host.Services.CreateAsyncScope())
  {
   var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AutoPorterDbContext>>();
   await using var db = await factory.CreateDbContextAsync();
   await db.Database.EnsureCreatedAsync();
  }
  _host.Services.GetRequiredService<MainWindow>().Show();
 }
 protected override async void OnExit(ExitEventArgs e)
 {
  if (_host is not null) { await _host.StopAsync(); _host.Dispose(); }
  Log.CloseAndFlush(); base.OnExit(e);
 }
}