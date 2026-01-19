using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace LocalDevAssetsManager.Services
{
    public class FolderService
    {
        public async Task<long> CalculateFolderSizeAsync(string path)
        {
            return await Task.Run(() =>
            {
                try
                {
                    return CalculateSizeRecursive(new DirectoryInfo(path));
                }
                catch
                {
                    return 0;
                }
            });
        }

        private long CalculateSizeRecursive(DirectoryInfo dir)
        {
            long size = 0;
            try
            {
                // Add file sizes.
                FileInfo[] fis = dir.GetFiles();
                foreach (FileInfo fi in fis)
                {
                    size += fi.Length;
                }

                // Add subdirectory sizes.
                DirectoryInfo[] dis = dir.GetDirectories();
                foreach (DirectoryInfo di in dis)
                {
                    size += CalculateSizeRecursive(di);
                }
            }
            catch
            {
                // Ignore access denied
            }
            return size;
        }

        public string FormatSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
