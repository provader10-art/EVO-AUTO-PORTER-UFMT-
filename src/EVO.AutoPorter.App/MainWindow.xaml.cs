using System.Windows;
using System.Windows.Controls;
using EVO.AutoPorter.Core.Interfaces;
namespace EVO.AutoPorter.App;
public partial class MainWindow : Window
{
 private readonly IVersionRegistry _versions;
 public MainWindow(IVersionRegistry versions) { InitializeComponent(); _versions = versions; }
 private void Navigate_Click(object sender, RoutedEventArgs e)
 {
  if (sender is not Button { Tag: string page }) return;
  PageTitle.Text = page; PageContent.Children.Clear();
  var heading = new TextBlock { Text = page, FontSize = 22, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0,0,0,10) };
  var description = new TextBlock { Text = page == "Asset Library" ? "Local asset catalogue backed by SQLite. The folder-indexing workflow is the next implementation step." : "This module is registered in the EVO workspace navigation. Its processing workflow will be implemented in its dedicated milestone; no conversion or export is simulated.", TextWrapping = TextWrapping.Wrap, Foreground = System.Windows.Media.Brushes.LightGray, FontSize = 14 };
  var stack = new StackPanel(); stack.Children.Add(heading); stack.Children.Add(description);
  if (page == "Version Manager") foreach (var profile in _versions.Profiles) stack.Children.Add(new TextBlock { Text = $"{profile.DisplayName} — {profile.Status}", Margin = new Thickness(0,12,0,0) });
  PageContent.Children.Add(new Border { Background = (System.Windows.Media.Brush)FindResource("EvoPanel"), CornerRadius = new CornerRadius(10), Padding = new Thickness(22), Child = stack });
 }
}