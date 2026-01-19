using System;
using System.Drawing;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LocalDevAssetsManager.Services
{
    public class ExternalToolService
    {
        public ImageSource? GetIconForFile(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;
                
            // Check file existence carefully
            if (!System.IO.File.Exists(path))
                return null;

            try
            {
                // ExtractAssociatedIcon handles most exe/dll/ico files.
                // It throws if file path is invalid or file doesn't have an icon.
                using (var icon = Icon.ExtractAssociatedIcon(path))
                {
                    if (icon == null) return null;

                    var bitmap = Imaging.CreateBitmapSourceFromHIcon(
                        icon.Handle,
                        Int32Rect.Empty,
                        BitmapSizeOptions.FromEmptyOptions());
                    
                    // Freeze the bitmap to make it immutable and safe for cross-thread (if needed)
                    // and to prevent "Must be created on UI thread" issues if cached.
                    bitmap.Freeze(); 
                    return bitmap;
                }
            }
            catch (Exception ex)
            {
                // Catch ALL exceptions to prevent crash.
                // GDI+ errors, file access errors, format errors, etc.
                System.Diagnostics.Debug.WriteLine($"Failed to extract icon from {path}: {ex}");
                return null;
            }
        }

        public void OpenTool(string exePath, string arguments = "")
        {
            if (string.IsNullOrEmpty(exePath) || !System.IO.File.Exists(exePath))
                return;

            try
            {
                System.Diagnostics.Process.Start(exePath, arguments);
            }
            catch
            {
                // Handle error
            }
        }
    }
}
