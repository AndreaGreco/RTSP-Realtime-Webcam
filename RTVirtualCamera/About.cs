using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace RTVirtualCamera
{
    public partial class About : Form
    {
        private const string ProjectUrl = "https://github.com/AndreaGreco/RTSP-Realtime-Webcam";

        public About()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private void About_Load(object sender, EventArgs e)
        {
            Text = AppStrings.Get("App_Title");
            titleLabel.Text = AppStrings.Get("App_Title");
            versionLabel.Text = string.Format(AppStrings.Get("About_VersionFormat"), Application.ProductVersion);
            taglineLabel.Text = AppStrings.Get("About_Tagline");
            creditsLabel.Text = AppStrings.Get("About_Credits");
            // LGPL notice for the bundled FFmpeg DLLs, with the version actually loaded.
            ffmpegLabel.Text = string.Format(AppStrings.Get("About_FfmpegFormat"),
                VirtualCameraWrapper.GetFfmpegVersion() ?? "?");
            closeButton.Text = AppStrings.Get("Button_Close");

            // The app icon (AppIcon.cs, same file as ApplicationIcon) at the box's own size,
            // from the matching .ico frame instead of a 32 px one stretched to 48.
            try
            {
                appIconBox.Image = AppIcon.ToBitmap(appIconBox.Width);
            }
            catch
            {
                // Non-critical: the dialog still works without the icon preview.
            }
        }

        private void GithubLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(ProjectUrl) { UseShellExecute = true });
            }
            catch
            {
                // Non-critical: if the shell can't resolve a browser, there's nothing
                // more useful to do than leave the label showing the URL as text.
            }
        }
    }
}
