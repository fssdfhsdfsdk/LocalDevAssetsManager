using System.Collections.Generic;

namespace LocalDevAssetsManager.Models
{
    public class AppConfig
    {
        public AppSettings AppSettings { get; set; } = new AppSettings();
        public List<ExternalTool> ExternalTools { get; set; } = new List<ExternalTool>();
        public List<GitRepository> GitRepositories { get; set; } = new List<GitRepository>();
        public List<ManagedFolder> ManagedFolders { get; set; } = new List<ManagedFolder>();
    }
}
