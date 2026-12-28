using System.Windows;
using System.Windows.Controls;
using EVO.AutoPorter.Core.Interfaces;
using Microsoft.Win32;
namespace EVO.AutoPorter.App;
public partial class MainWindow : Window
{
 private readonly IVersionRegistry _versions;
 private readonly IAssetFolderIndexer _indexer;
 public MainWindow(IVersionRegistry versions, IAssetFolderIndexer indexer) { InitializeComponent(); _versions = versions; _indexer = indexer; }
 private async void Navigate_Click(object sender, RoutedEventArgs e)
 {
  if (sender is not Button { Tag: string page }) return;
  PageTitle.Text = page; PageContent.Children.Clear();
  var heading = new TextBlock { Text = page, FontSize = 22, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0,0,0,10) };
  var description = new TextBlock { Text = page == "Asset Library" ? "Index an authorized local asset directory. EVO records asset folders and supported source-file counts in its local SQLite catalogue. Original files are never modified." : "This module is registered in the EVO workspace navigation. Its processing workflow will be implemented in its dedicated milestone; no conversion or export is simulated.", TextWrapping = TextWrapping.Wrap, Foreground = System.Windows.Media.Brushes.LightGray, FontSize = 14 };
  var stack = new StackPanel(); stack.Children.Add(heading); stack.Children.Add(description);
  if (page == "Asset Library")
  {
   var import = new Button { Content = "Import asset folder", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0,18,0,0), Padding = new Thickness(18,10,18,10) };
   import.Click += ImportAssetFolder_Click; stack.Children.Add(import);
  }
  if (page == "Version Manager") foreach (var profile in _versions.Profiles) stack.Children.Add(new TextBlock { Text = $"{profile.DisplayName} — {profile.Status}", Margin = new Thickness(0,12,0,0) });
  PageContent.Children.Add(new Border { Background = (System.Windows.Media.Brush)FindResource("EvoPanel"), CornerRadius = new CornerRadius(10), Padding = new Thickness(22), Child = stack });
 }
 private async void ImportAssetFolder_Click(object sender, RoutedEventArgs e)
 {
  var picker = new OpenFolderDialog { Title = "Select an authorized asset source directory", Multiselect = false };
  if (picker.ShowDialog(this) != true) return;
  try
  {
   if (sender is Button button) { button.IsEnabled = false; button.Content = "Indexing…"; }
   var result = await _indexer.IndexAsync(picker.FolderName);
   var summary = $"Indexed {result.DirectoriesIndexed} asset folders and discovered {result.FilesDiscovered} supported files.";
   if (result.Warnings.Count > 0) summary += Environment.NewLine + string.Join(Environment.NewLine, result.Warnings.Take(8));
   MessageBox.Show(this, summary, "EVO Asset Library", MessageBoxButton.OK, MessageBoxImage.Information);
  }
  catch (Exception ex)
  {
   MessageBox.Show(this, ex.Message, "Asset import failed", MessageBoxButton.OK, MessageBoxImage.Error);
  }
  finally
  {
   if (sender is Button button) { button.IsEnabled = true; button.Content = "Import asset folder"; }
  }
 }
}