// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel;
using Windows.Storage;
using Windows.System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Camera_Reducer.Pages
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            VersionTextBlock.Text = GetAppVersion();
        }

        public class SettingData
        {
            private readonly ApplicationDataContainer _local = ApplicationData.Current.LocalSettings;
            // Default Values
            private static readonly int[] DefaultBaseResolution = { 1920, 1080 };
            private const int DefaultFramerate = 30;

            // Publically Readable Values
            public int[]? BaseResolution { get; private set; }
            public int? Framerate { get; private set; }

            // Global Access
            public static SettingData Current { get; } = new SettingData();

            private SettingData()
            {
                // Load Settings
                Load();
            }

            //Load Saved Values
            private void Load()
            {
                BaseResolution = _local.Values["BaseResolution"] as int[] ?? DefaultBaseResolution;
                Framerate = _local.Values["Framerate"] as int? ?? DefaultFramerate;
            }

            //Save Updated Values
            public void Update(string key, object value)
            {
                _local.Values[key] = value;

                switch (key)
                {
                    case "BaseResolution":
                        BaseResolution = _local.Values["BaseResolution"] as int[] ?? DefaultBaseResolution; break;
                    case "Framerate":
                        Framerate = _local.Values["Framerate"] as int? ?? DefaultFramerate; break;
                }
            }
        }



        // Base Resolution
        private void ComboBoxBaseResolution_SelectionChanged(object sender, SelectionChangedEventArgs e) 
        {
            if (e?.AddedItems?.FirstOrDefault() is ComboBoxItem comboBoxItem && comboBoxItem.Content is string selectedBaseResolution) 
            {
                switch (selectedBaseResolution)
                {
                    case "Res720p":
                        SettingData.Current.Update("BaseResolution", new int[] { 1280, 720 });
                        break;
                    case "Res1080p":
                        SettingData.Current.Update("BaseResolution", new int[] { 1920, 1080 });
                        break;
                    case "Res1440p":
                        SettingData.Current.Update("BaseResolution", new int[] { 2560, 1440 });
                        break;
                    case "Res2160p":
                        SettingData.Current.Update("BaseResolution", new int[] { 3840, 2160 });
                        break;
                }
            }
               
        }



        // About Section
        public static string GetAppVersion()
        {
            Package package = Package.Current;
            PackageId packageId = package.Id;
            PackageVersion version = packageId.Version;

            return string.Format("{0}.{1}.{2}.{3}", version.Major, version.Minor, version.Build, version.Revision);
        }

        private async void OpenIssueLink_Click(object sender, RoutedEventArgs e)
        {
            await Launcher.LaunchUriAsync(
                new Uri("https://github.com/Geomedge/QR-Code-Generator/issues/new/choose")
            );
        }

    }
}
