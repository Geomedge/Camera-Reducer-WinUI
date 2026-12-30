using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel;
using Windows.Storage;
using Windows.System;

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
            private const int DefaultBaseResolution = 0; // 0 = 1280x720, 1 = 1920x1080, 2 = 2560x1440, 3 = 3840x2160
            private const int DefaultCameraResolution = 1; // 0 = 1280x720, 1 = 1920x1080, 2 = 2560x1440, 3 = 3840x2160
            private const int DefaultFramerate = 30;

            // Publically Readable Values
            public int BaseResolution { get; private set; }
            public int CameraResolution { get; private set; }
            public int Framerate { get; private set; }

            // Global Access
            public static SettingData Current { get; } = new SettingData();

            //Load Saved Values
            private SettingData() => Load();
            private void Load()
            {
                BaseResolution = _local.Values["BaseResolution"] as int? ?? DefaultBaseResolution;
                CameraResolution = _local.Values["CameraResolution"] as int? ?? DefaultCameraResolution;
                Framerate = _local.Values["Framerate"] as int? ?? DefaultFramerate;
            }

            //Save Updated Values
            public void Update(string key, int value)
            {
                _local.Values[key] = value;

                switch (key)
                {
                    case "BaseResolution":
                        BaseResolution = value; break;
                    case "CameraResolution":
                        CameraResolution = value; break;
                    case "Framerate":
                        Framerate = value; break;
                }
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            BaseResolutionCombo.SelectedIndex = SettingData.Current.BaseResolution;
            CameraResolutionCombo.SelectedIndex = SettingData.Current.CameraResolution;
            FramerateSlider.Value = SettingData.Current.Framerate;
        }


        // Base Resolution
        private void ComboBoxBaseResolution_SelectionChanged(object sender, SelectionChangedEventArgs e) 
        {
            if (e?.AddedItems?.FirstOrDefault() is ComboBoxItem comboBoxItem && comboBoxItem.Content is string selectedBaseResolution) 
            {
                switch (selectedBaseResolution)
                {
                    case "1280x720":
                        SettingData.Current.Update("BaseResolution", 0);
                        break;
                    case "1920x1080":
                        SettingData.Current.Update("BaseResolution", 1);
                        break;
                    case "2560x1440":
                        SettingData.Current.Update("BaseResolution", 2);
                        break;
                    case "3840x2160":
                        SettingData.Current.Update("BaseResolution", 3);
                        break;
                }
            }    
        }

        // Camera Resolution
        private void ComboBoxCameraResolution_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e?.AddedItems?.FirstOrDefault() is ComboBoxItem comboBoxItem && comboBoxItem.Content is string selectedBaseResolution)
            {
                switch (selectedBaseResolution)
                {
                    case "1280x720":
                        SettingData.Current.Update("CameraResolution", 0);
                        break;
                    case "1920x1080":
                        SettingData.Current.Update("CameraResolution", 1);
                        break;
                    case "2560x1440":
                        SettingData.Current.Update("CameraResolution", 2);
                        break;
                    case "3840x2160":
                        SettingData.Current.Update("CameraResolution", 3);
                        break;
                }
            }
        }

    //FPS
    private void FramerateSlider_ValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (!FramerateSlider.IsLoaded) return; // Prevents the UI from sending in 1 before startup
            SettingData.Current.Update("Framerate", (int)e.NewValue);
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
                new Uri("https://github.com/Geomedge/Camera-Reducer-WinUI/issues")
            );
        }

    }
}
