using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenCvSharp;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using static Camera_Reducer.Pages.SettingsPage;

namespace Camera_Reducer.Pages
{
    public sealed partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
            InitializeElements();
        }

        int fps;
        int[] cameraResolution = new int[2];

        int[] ArrXCamRes = { 128, 192, 256, 384 };
        int[] ArrYCamRes = { 72, 108, 144, 216 }; 
        

         private void InitializeElements()
            {
                ResolutionSlider.Value = SettingsPage.SettingData.Current.CameraResolution;
                FramerateSlider.Value = SettingsPage.SettingData.Current.Framerate;
                AdvancedResolutionCard.Visibility = Visibility.Collapsed;
                HomePageTextBlock.Text = $"Current Camera Selected: {SettingsPage.SettingData.Current.CameraName}";
                CustomResolutionToggle.IsOn = SettingsPage.SettingData.Current.AdvancedMode;
            }

        public void StartCamera(CancellationToken token)
        {
            int[] ArrXBaseRes = { 1280, 1920, 2560, 3840 };
            int[] ArrYBaseRes = { 720, 1080, 1440, 2160 };
            int XBaseRes = ArrXBaseRes[SettingsPage.SettingData.Current.BaseResolution];
            int YBaseRes = ArrYBaseRes[SettingsPage.SettingData.Current.BaseResolution];
            int XCamRes = ArrXCamRes[SettingsPage.SettingData.Current.CameraResolution];
            int YCamRes = ArrYCamRes[SettingsPage.SettingData.Current.CameraResolution];
            int[] baseResolution = { XBaseRes, YBaseRes };
            cameraResolution[0] = XCamRes;
            cameraResolution[1] = YCamRes;
            fps = SettingsPage.SettingData.Current.Framerate;

            int selectedCamera = SettingsPage.SettingData.Current.Camera;

            // Create a VideoCapture object to access the camera
            using (var capture = new VideoCapture(selectedCamera)) 
            {
                if (!capture.IsOpened())
                {
                    Debug.WriteLine("Failed to open camera.");
                    return;
                }

                capture.Set(VideoCaptureProperties.FrameWidth, (int)capture.Get(VideoCaptureProperties.FrameWidth));
                capture.Set(VideoCaptureProperties.FrameHeight, (int)capture.Get(VideoCaptureProperties.FrameHeight));

                using var window = new OpenCvSharp.Window("Webcam", WindowFlags.Normal | WindowFlags.KeepRatio);
                window.Resize(baseResolution[0], baseResolution[1]);
                using var frame = new Mat();
                using var smallFrame = new Mat();

                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        capture.Read(frame);
                        resizeFrame(frame, smallFrame, cameraResolution[0], cameraResolution[1]);
                        frameRate(smallFrame, fps);
                        window.ShowImage(smallFrame);

                    }
                }
                finally
                {
                    if (!window.IsDisposed)
                        window.Close();
                    Cv2.DestroyAllWindows();
                }

                static void frameRate(Mat frame, int fps)
                {
                    Cv2.WaitKey(1000 / fps);
                }

                static void resizeFrame(Mat frame, Mat smallFrame, int x, int y)
                {
                    Cv2.Resize(frame, smallFrame, new Size(x, y), 0, 0, InterpolationFlags.Area);
                }

            }
        }

        private void DefaultOptionsToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (DefaultOptionsToggle.IsOn)
            {
                ResolutionSlider.IsEnabled = false;
                ResolutionSlider2.IsEnabled = false;
                FramerateSlider.IsEnabled = false;
                CustomResolutionToggle.IsEnabled = false;
            }
            else
            {
                ResolutionSlider.IsEnabled = true;
                ResolutionSlider2.IsEnabled = true;
                FramerateSlider.IsEnabled = true;
                CustomResolutionToggle.IsEnabled = true;
            }
        }

        private void CustomResolutionToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (CustomResolutionToggle.IsOn) // Use this to enable a custom resolution UI
            {
                BasicResolutionCard.Visibility = Visibility.Collapsed;
                AdvancedResolutionCard.Visibility = Visibility.Visible;
            }
            else
            {
                BasicResolutionCard.Visibility = Visibility.Visible;
                AdvancedResolutionCard.Visibility = Visibility.Collapsed;
            }
        }

        private CancellationTokenSource? _cts;
        private Thread? _cameraThread;
        private bool _threadStarted;

        private void ToggleCameraButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_threadStarted)
            {
                _cts = new CancellationTokenSource();
                var token = _cts.Token;
                _cameraThread = new Thread(() => StartCamera(token));
                _cameraThread.Start();
                _threadStarted = true;
                ToggleCameraButton.Content = "Stop Camera";
            }
            else
            {
                _threadStarted = false;

                _cts?.Cancel();
                _cameraThread?.Join();

                _cts?.Dispose();
                _cts = null;
                _cameraThread = null;
                ToggleCameraButton.Content = "Start Camera";
            }
        }

        private void FramerateSlider_ValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (!FramerateSlider.IsLoaded) return; 
            fps = (int)e.NewValue;

        }

        private void ResolutionSlider_ValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (!ResolutionSlider.IsLoaded) return;
            int resolution = (int)e.NewValue;
            int a = ArrXCamRes[0]; 
            cameraResolution[0] = ArrXCamRes[resolution - 1];
            cameraResolution[1] = ArrYCamRes[resolution - 1];
        }

        private void ResolutionSlider_ValueChanged_1(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (!ResolutionSlider2.IsLoaded) return;
            int resolution = (int)e.NewValue;
            cameraResolution[0] = resolution;
            if (resolution % 16 == 0)
            {
                cameraResolution[1] = resolution * 9 / 16;
            }
            else
            {
                cameraResolution[1] = (int)Math.Round(resolution * 9.0 / 16.0);
            }
        }
    }
}
