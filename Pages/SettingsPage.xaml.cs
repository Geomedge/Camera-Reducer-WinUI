using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel;
using Windows.Devices.Enumeration;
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
            this.Loaded += SettingsPage_Loaded;
        }

        private async void SettingsPage_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= SettingsPage_Loaded;
            CustomResolutionToggle.IsOn = SettingData.Current.AdvancedMode;
            await PopulateCameraCard();
        }


        public class SettingData
        {
            private readonly ApplicationDataContainer _local = ApplicationData.Current.LocalSettings;
            // Default Values
            private const int DefaultCamera = 0;
            private const string DefaultCameraID = "";
            private const string DefaultCameraName = "No Camera Selected";
            private const int DefaultBaseResolution = 0; // 0 = 1280x720, 1 = 1920x1080, 2 = 2560x1440, 3 = 3840x2160
            private const int DefaultCameraResolution = 1; // 0 = 128x72, 1 = 192x108, 2 = 256x144, 3 = 384x216 (Please change this)
            private const int DefaultFramerate = 30;
            private const bool DefaultAdvancedMode = false;

            // Publically Readable Values
            public int Camera { get; private set; }
            public string CameraID { get; private set; } = string.Empty;
            public string CameraName { get; private set; } = string.Empty;
            public int BaseResolution { get; private set; }
            public int CameraResolution { get; private set; }
            public int Framerate { get; private set; }
            public bool AdvancedMode { get; private set; }

            // Global Access
            public static SettingData Current { get; } = new SettingData();

            //Load Saved Values
            private SettingData() => Load();
            private void Load()
            {
                BaseResolution = _local.Values["BaseResolution"] as int? ?? DefaultBaseResolution;
                CameraResolution = _local.Values["CameraResolution"] as int? ?? DefaultCameraResolution;
                Framerate = _local.Values["Framerate"] as int? ?? DefaultFramerate;
                Camera = _local.Values["Camera"] as int? ?? DefaultCamera;
                CameraID = _local.Values["CameraID"] as string ?? DefaultCameraID;
                CameraName = _local.Values["CameraName"] as string ?? DefaultCameraName;
                AdvancedMode = _local.Values["AdvancedMode"] as bool? ?? DefaultAdvancedMode;
            }

            //Save Updated Values
            public void Update(string key, object value)
            {
                _local.Values[key] = value;

                switch (key)
                {
                    case "Camera":
                        Camera = (int)value; break;
                    case "CameraName":
                        CameraName = (string)value; break;
                    case "BaseResolution":
                        BaseResolution = (int)value; break;
                    case "CameraResolution":
                        CameraResolution = (int)value; break;
                    case "Framerate":
                        Framerate = (int)value; break;
                    case "AdvancedMode":
                        AdvancedMode = (bool)value; break;
                }
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            BaseResolutionCombo.SelectedIndex = SettingData.Current.BaseResolution;
            CameraResolutionCombo.SelectedIndex = SettingData.Current.CameraResolution;
            FramerateSlider.Value = SettingData.Current.Framerate;
        }


        //Camera Selection
        private async Task PopulateCameraCard()
        {
            CameraDropdownCard.Items.Clear();
            DeviceInformationCollection cameras = await DeviceInformation.FindAllAsync(DeviceClass.VideoCapture);

            if (cameras.Count == 0)
            {
                var emptyCard = new SettingsCard
                {
                    Header = "No cameras detected"
                };
                CameraDropdownCard.Items.Add(emptyCard);
                return;
            }

            string savedCameraId = SettingData.Current.CameraID;

            for (int i = 0; i < cameras.Count; i++)
            {
                DeviceInformation camera = cameras[i];
                var radioButton = new RadioButton
                {
                    GroupName = "DefaultCameraGroup",
                    Tag = (camera, i),
                    IsChecked = camera.Id == savedCameraId
                };

                radioButton.Checked += CameraRadioButton_Checked;

                var cameraCard = new SettingsCard
                {
                    Header = camera.Name,
                    Description = camera.IsEnabled ? "Available" : "Disabled",
                    Tag = (Id: camera, Index: i),
                    Content = radioButton
                };

                CameraDropdownCard.Items.Add(cameraCard);

                if (radioButton.IsChecked == true)
                {
                    SettingData.Current.Update("Camera", i);
                    SettingData.Current.Update("CameraName", camera.Name);
                    CameraDropdownCard.Description = $"Selected: {camera.Name}";
                }
            }

        }

        private void CameraRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is (DeviceInformation camera, int index))
            {
                // Save the selection
                SettingData.Current.Update("Camera", index);
                SettingData.Current.Update("CameraID", camera.Id);
                SettingData.Current.Update("CameraName", camera.Name);

                // Update the main header description
                CameraDropdownCard.Description = $"Selected: {camera.Name}";
            }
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
                    case "128x72":
                        SettingData.Current.Update("CameraResolution", 0);
                        break;
                    case "192x108":
                        SettingData.Current.Update("CameraResolution", 1);
                        break;
                    case "256x144":
                        SettingData.Current.Update("CameraResolution", 2);
                        break;
                    case "384x216":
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

        // Custom Resolution Toggle
        private void CustomResolutionToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (CustomResolutionToggle.IsOn)
            {
                SettingData.Current.Update("AdvancedMode", true);

            }
            else
            {
                SettingData.Current.Update("AdvancedMode", false);
            }
        }
    }
}
