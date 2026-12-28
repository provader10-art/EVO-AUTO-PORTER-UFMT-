using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.IO;
using System.Linq;
using UFMT.FnAssetsLogic;
using UFMT.UnrealEngine;

namespace UFMT.UI
{
    public sealed partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            FortniteVersionsText.Text = string.Join("  •  ", FnVersionsData.FnVersions.Keys.OrderByDescending(v => v));
            UnrealVersionsText.Text = string.Join("  •  ", UeVersionsData.UeVersions.Keys.OrderByDescending(v => v));
            RefreshReadiness();
            RefreshCustomMetadata();
        }

        private void RefreshReadiness()
        {
            string project = App.Settings.UeProjectPath ?? string.Empty;
            string unreal = App.Settings.UeExecutablePath ?? string.Empty;
            bool projectExists = File.Exists(project) && string.Equals(Path.GetExtension(project), ".uproject", StringComparison.OrdinalIgnoreCase);
            bool unrealExists = File.Exists(unreal);
            bool fnConfigured = FnVersionsData.FnVersions.ContainsKey(App.Settings.FnVersion ?? string.Empty);
            bool ueConfigured = UeVersionsData.UeVersions.ContainsKey(App.Settings.UeVersion ?? string.Empty);
            int ready = (projectExists ? 1 : 0) + (unrealExists ? 1 : 0) + (fnConfigured ? 1 : 0) + (ueConfigured ? 1 : 0);

            ReadinessSummary.Text = $"Environment checks: {ready}/4 passed";
            ProjectStatus.Text = $"{(projectExists ? "✓" : "○")} Unreal project: {(projectExists ? project : "Not configured or file not found")}";
            UnrealStatus.Text = $"{(unrealExists ? "✓" : "○")} Unreal Editor: {(unrealExists ? unreal : "Not configured or executable not found")}";
            VersionStatus.Text = $"{(fnConfigured && ueConfigured ? "✓" : "○")} Version profiles: Fortnite {App.Settings.FnVersion ?? "not selected"} / Unreal {App.Settings.UeVersion ?? "not selected"}";
            OutputStatus.Text = "○ Output folders are created by each exporter when a valid source cosmetic is loaded.";
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshReadiness();

        private void RefreshCustomMetadata()
        {
            CustomSeriesList.Text = string.Join(Environment.NewLine, EvoMetadataProfiles.GetSeries().Select(x => $"• {x.Name} → {x.Codename}"));
            CustomRarityList.Text = string.Join(Environment.NewLine, EvoMetadataProfiles.GetRarities().Select(x => $"• {x.Name} → {x.QualityCodename} ({x.ColorHex})"));
        }

        private void AddSeries_Click(object sender, RoutedEventArgs e)
        {
            if (EvoMetadataProfiles.AddSeries(SeriesNameBox.Text, SeriesCodenameBox.Text, out string error))
            {
                SeriesFeedback.Text = "Saved. Restart the application before using this mapping in an export.";
                SeriesNameBox.Text = SeriesCodenameBox.Text = "";
                RefreshCustomMetadata();
            }
            else SeriesFeedback.Text = error;
        }

        private void AddRarity_Click(object sender, RoutedEventArgs e)
        {
            if (EvoMetadataProfiles.AddRarity(RarityNameBox.Text, RarityCodenameBox.Text, RarityColorBox.Text, out string error))
            {
                RarityFeedback.Text = "Saved. Restart the application before using this mapping in an export.";
                RarityNameBox.Text = RarityCodenameBox.Text = "";
                RefreshCustomMetadata();
            }
            else RarityFeedback.Text = error;
        }
        private void OpenSkins_Click(object sender, RoutedEventArgs e) => OpenPage(typeof(SkinsPage), "SkinsPage");
        private void OpenPickaxes_Click(object sender, RoutedEventArgs e) => OpenPage(typeof(PickaxesPage), "PickaxesPage");
        private void OpenEmotes_Click(object sender, RoutedEventArgs e) => OpenPage(typeof(EmotesPage), "EmotesPage");
        private void OpenBundler_Click(object sender, RoutedEventArgs e) => OpenPage(typeof(BundlerPage), "BundlerPage");

        private void OpenPage(Type pageType, string pageKey)
        {
            AppSettings.SetValue("LastPage", pageKey);
            if (App.m_window is MainWindow window) window.NavigateTo(pageType);
        }
    }
}