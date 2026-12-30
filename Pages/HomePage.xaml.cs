using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenCvSharp;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Camera_Reducer.Pages
{
    public sealed partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
            InitializeSliders();
        }

        private void InitializeSliders()
        {
            ResolutionSlider.Value = SettingsPage.SettingData.Current.CameraResolution;
            FramerateSlider.Value = SettingsPage.SettingData.Current.Framerate;

            HomePageTextBlock.Text = $"Current Camera Selected: {SettingsPage.SettingData.Current.CameraName}";
        }

        public void StartCamera()
        {
            int[] ArrXBaseRes = { 1280, 1920, 2560, 3840 };
            int[] ArrXCamRes = { 128, 192, 256, 384 };
            int[] ArrYBaseRes = { 720, 1080, 1440, 2160 };
            int[] ArrYCamRes = { 72, 108, 144, 216 };
            int XBaseRes = ArrXBaseRes[SettingsPage.SettingData.Current.BaseResolution];
            int YBaseRes = ArrYBaseRes[SettingsPage.SettingData.Current.BaseResolution];
            int XCamRes = ArrXCamRes[SettingsPage.SettingData.Current.CameraResolution];
            int YCamRes = ArrYCamRes[SettingsPage.SettingData.Current.CameraResolution];


            int[] baseResolution = { XBaseRes, YBaseRes };
            int[] cameraResolution = { XCamRes, YCamRes };
            int fps = SettingsPage.SettingData.Current.Framerate;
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

                while (true)
                {
                    capture.Read(frame);
                    resizeFrame(frame, smallFrame, cameraResolution[0], cameraResolution[1]);
                    frameRate(smallFrame, fps);
                    window.ShowImage(smallFrame);


                    int key = Cv2.WaitKey(1000/fps);
                    if (key == 27 || window.IsDisposed)
                        break;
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
                FramerateSlider.IsEnabled = false;
                CustomResolutionToggle.IsEnabled = false;
            }
            else
            {
                ResolutionSlider.IsEnabled = true;
                FramerateSlider.IsEnabled = true;
                CustomResolutionToggle.IsEnabled = true;
            }
        }

        private void CustomResolutionToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (CustomResolutionToggle.IsOn)
            {
                ResolutionSlider.IsEnabled = true;
            }
            else
            {
                ResolutionSlider.IsEnabled = false;
            }
        }

        private void ToggleCameraButton_Click(object sender, RoutedEventArgs e)
        {
            Thread t = new Thread(new ThreadStart(StartCamera));
            t.Start();
        }
    }
}
