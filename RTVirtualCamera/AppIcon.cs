using System.Drawing;
using System.Windows.Forms;

namespace RTVirtualCamera
{
    /// <summary>
    /// The app icon (Resources\icon.ico, the same file as ApplicationIcon), embedded in the
    /// assembly with every size it holds, so all windows show the same, current icon
    /// instead of a copy serialized into a form's .resx.
    /// </summary>
    internal static class AppIcon
    {
        private const string ResourceName = "RTVirtualCamera.AppIcon.ico";
        private static Icon icon;

        /// <summary>The multi-size app icon, or null if the resource is missing.</summary>
        public static Icon Icon
        {
            get
            {
                if (icon == null)
                {
                    using (var stream = typeof(AppIcon).Assembly.GetManifestResourceStream(ResourceName))
                    {
                        if (stream != null)
                            icon = new Icon(stream);
                    }
                }
                return icon;
            }
        }

        /// <summary>Sets the app icon on a window and makes it visible in the title bar.</summary>
        public static void Apply(Form form)
        {
            Icon i = Icon;
            if (i == null)
                return;
            form.Icon = i;
            form.ShowIcon = true;
        }

        /// <summary>The icon image at a given size, picked from the matching frame of the .ico.</summary>
        public static Bitmap ToBitmap(int size)
        {
            Icon i = Icon;
            if (i == null)
                return null;
            using (var sized = new Icon(i, size, size))
                return sized.ToBitmap();
        }
    }
}
