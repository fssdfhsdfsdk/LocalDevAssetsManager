using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using LocalDevAssetsManager.Models;
using LocalDevAssetsManager.Services;

namespace LocalDevAssetsManager.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly PersistenceService _persistenceService;
        private readonly GitService _gitService;
        private readonly ExternalToolService _externalToolService;
        private readonly FolderService _folderService;
        private AppConfig _appConfig;

        public MainViewModel()
        {
            _persistenceService = new PersistenceService();
            _gitService = new GitService();
            _externalToolService = new ExternalToolService();
            _folderService = new FolderService();
            
            _appConfig = _persistenceService.LoadConfig();

            GitRepositories = new ObservableCollection<GitRepository>(_appConfig.GitRepositories);
            ExternalTools = new ObservableCollection<ExternalTool>(_appConfig.ExternalTools);
            ManagedFolders = new ObservableCollection<ManagedFolder>(_appConfig.ManagedFolders);

            InitializeCommands();
            
            // Initial Sort and Check
            SortRepositories();
            CheckMissingRepositories();
        }

        #region Properties

        public ObservableCollection<GitRepository> GitRepositories { get; }
        public ObservableCollection<ExternalTool> ExternalTools { get; }
        public ObservableCollection<ManagedFolder> ManagedFolders { get; }

        private ExternalTool? _selectedExternalTool;
        public ExternalTool? SelectedExternalTool
        {
            get => _selectedExternalTool;
            set
            {
                if (SetProperty(ref _selectedExternalTool, value))
                {
                    _appConfig.AppSettings.SelectedToolId = value?.Id;
                    SaveConfig();
                    // Update selection state in list for UI highlighting
                    foreach(var tool in ExternalTools) tool.IsSelected = tool.Id == value?.Id;
                }
            }
        }

        private string _terminalOutput = string.Empty;
        public string TerminalOutput
        {
            get => _terminalOutput;
            set => SetProperty(ref _terminalOutput, value);
        }

        private string _gitActionCommitMessage = "Update";
        public string GitActionCommitMessage
        {
            get => _gitActionCommitMessage;
            set => SetProperty(ref _gitActionCommitMessage, value);
        }

        #endregion

        #region Commands

        public ICommand AddRepositoryCommand { get; private set; }
        public ICommand RemoveRepositoryCommand { get; private set; }
        public ICommand BatchGitPullCommand { get; private set; }
        public ICommand BatchGitCommitPushCommand { get; private set; }
        public ICommand CloneMissingRepositoriesCommand { get; private set; }
        
        public ICommand AddExternalToolCommand { get; private set; }
        public ICommand RemoveExternalToolCommand { get; private set; }
        public ICommand SelectExternalToolCommand { get; private set; }
        
        public ICommand AddFolderCommand { get; private set; }
        public ICommand RemoveFolderCommand { get; private set; }
        public ICommand ScanFolderSizeCommand { get; private set; }
        public ICommand OpenFolderCommand { get; private set; }

        #endregion

        private void InitializeCommands()
        {
            AddRepositoryCommand = new RelayCommand(ExecuteAddRepository);
            RemoveRepositoryCommand = new RelayCommand(ExecuteRemoveRepository);
            BatchGitPullCommand = new RelayCommand(async _ => await ExecuteBatchGitOperation("pull"));
            BatchGitCommitPushCommand = new RelayCommand(async _ => await ExecuteBatchGitOperation("commit_push"));
            CloneMissingRepositoriesCommand = new RelayCommand(ExecuteCloneMissingRepositories);

            AddExternalToolCommand = new RelayCommand(ExecuteAddExternalTool);
            RemoveExternalToolCommand = new RelayCommand(ExecuteRemoveExternalTool);
            SelectExternalToolCommand = new RelayCommand(param => 
            {
                if (param is ExternalTool tool) SelectedExternalTool = tool;
            });

            AddFolderCommand = new RelayCommand(ExecuteAddFolder);
            RemoveFolderCommand = new RelayCommand(ExecuteRemoveFolder);
            ScanFolderSizeCommand = new RelayCommand(async _ => await ExecuteScanFolderSize());
            OpenFolderCommand = new RelayCommand(ExecuteOpenFolder);
        }

        #region Actions

        private void ExecuteAddRepository(object? parameter)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var path = dialog.SelectedPath;
                var repos = _gitService.FindGitRepositories(path);
                
                int count = 0;
                foreach (var repoPath in repos)
                {
                    if (!GitRepositories.Any(r => r.LocalPath.Equals(repoPath, StringComparison.OrdinalIgnoreCase)))
                    {
                        var repo = new GitRepository
                        {
                            LocalPath = repoPath,
                            RemoteUrl = _gitService.GetRemoteUrl(repoPath),
                            LastAccessTime = DateTime.Now
                        };
                        GitRepositories.Add(repo);
                        _appConfig.GitRepositories.Add(repo);
                        count++;
                    }
                }
                
                AppendTerminalOutput($"Added {count} repositories.");
                SaveConfig();
                SortRepositories();
            }
        }

        private void ExecuteRemoveRepository(object? parameter)
        {
            var selected = GitRepositories.Where(r => r.IsSelected).ToList();
            foreach (var repo in selected)
            {
                GitRepositories.Remove(repo);
                _appConfig.GitRepositories.Remove(repo);
            }
            SaveConfig();
        }

        private async Task ExecuteBatchGitOperation(string operation)
        {
            var selectedRepos = GitRepositories.Where(r => r.IsSelected).ToList();
            if (!selectedRepos.Any())
            {
                AppendTerminalOutput("No repositories selected.");
                return;
            }

            foreach (var repo in selectedRepos)
            {
                if (repo.IsMissing)
                {
                    AppendTerminalOutput($"Skipping missing repo: {repo.Name}");
                    continue;
                }

                repo.Status = "Executing...";
                repo.LastAccessTime = DateTime.Now;

                string command = "";
                if (operation == "pull")
                {
                    command = "pull";
                }
                else if (operation == "commit_push")
                {
                    // Chain commands: add -> commit -> push
                    // Note: GitService.ExecuteGitCommandAsync takes arguments for 'git'.
                    // We can't easily chain "git add && git commit" via Process.Start with "git" as filename unless we run "cmd /c".
                    // Or we run them sequentially.
                    
                    await _gitService.ExecuteGitCommandAsync(repo.LocalPath, "add .", OnTerminalOutput);
                    await _gitService.ExecuteGitCommandAsync(repo.LocalPath, $"commit -m \"{GitActionCommitMessage}\"", OnTerminalOutput);
                    command = "push";
                }

                await _gitService.ExecuteGitCommandAsync(repo.LocalPath, command, OnTerminalOutput);
                repo.Status = "Done";
            }
            
            SortRepositories();
            SaveConfig();
        }

        private void ExecuteCloneMissingRepositories(object? parameter)
        {
            var missingRepos = GitRepositories.Where(r => r.IsMissing && r.IsSelected).ToList();
            if (!missingRepos.Any()) return;

            var dialog = new System.Windows.Forms.FolderBrowserDialog { Description = "Select root folder for cloning" };
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var rootPath = dialog.SelectedPath;
                Task.Run(async () =>
                {
                    foreach (var repo in missingRepos)
                    {
                        string repoName = System.IO.Path.GetFileNameWithoutExtension(repo.RemoteUrl);
                        if (string.IsNullOrEmpty(repoName)) repoName = "Repo_" + repo.Id;
                        
                        string newPath = System.IO.Path.Combine(rootPath, repoName);
                        
                        await _gitService.ExecuteGitCommandAsync(rootPath, $"clone {repo.RemoteUrl} \"{newPath}\"", OnTerminalOutput);
                        
                        // Update path
                        System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        {
                            repo.LocalPath = newPath;
                            repo.IsMissing = false;
                            repo.Status = "Restored";
                        });
                    }
                    SaveConfig();
                });
            }
        }

        private void ExecuteAddExternalTool(object? parameter)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "Executables (*.exe)|*.exe" };
            if (dialog.ShowDialog() == true)
            {
                var path = dialog.FileName;
                var tool = new ExternalTool
                {
                    Name = System.IO.Path.GetFileNameWithoutExtension(path),
                    ExePath = path
                };
                ExternalTools.Add(tool);
                _appConfig.ExternalTools.Add(tool);
                SaveConfig();
            }
        }

        private void ExecuteRemoveExternalTool(object? parameter)
        {
            if (parameter is ExternalTool tool)
            {
                ExternalTools.Remove(tool);
                _appConfig.ExternalTools.Remove(tool);
                SaveConfig();
            }
        }

        private void ExecuteAddFolder(object? parameter)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog();
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var path = dialog.SelectedPath;
                if (!ManagedFolders.Any(f => f.Path.Equals(path, StringComparison.OrdinalIgnoreCase)))
                {
                    var folder = new ManagedFolder { Path = path };
                    ManagedFolders.Add(folder);
                    _appConfig.ManagedFolders.Add(folder);
                    SaveConfig();
                }
            }
        }

        private void ExecuteRemoveFolder(object? parameter)
        {
            var selected = ManagedFolders.Where(f => f.IsSelected).ToList();
            foreach (var f in selected)
            {
                ManagedFolders.Remove(f);
                _appConfig.ManagedFolders.Remove(f);
            }
            SaveConfig();
        }

        private async Task ExecuteScanFolderSize()
        {
            var selected = ManagedFolders.Where(f => f.IsSelected).ToList();
            foreach (var folder in selected)
            {
                AppendTerminalOutput($"Scanning size for: {folder.Path}...");
                long size = await _folderService.CalculateFolderSizeAsync(folder.Path);
                folder.CachedSize = size;
                folder.LastScanTime = DateTime.Now;
                AppendTerminalOutput($"Size for {folder.Name}: {_folderService.FormatSize(size)}");
            }
            SaveConfig();
        }

        private void ExecuteOpenFolder(object? parameter)
        {
            string path = "";
            if (parameter is GitRepository repo) path = repo.LocalPath;
            else if (parameter is ManagedFolder folder) path = folder.Path;

            if (!string.IsNullOrEmpty(path) && System.IO.Directory.Exists(path))
            {
                // If an external tool is selected and it's a repo, try to open with tool
                if (SelectedExternalTool != null && parameter is GitRepository)
                {
                    _externalToolService.OpenTool(SelectedExternalTool.ExePath, path);
                }
                else
                {
                    System.Diagnostics.Process.Start("explorer.exe", path);
                }
            }
        }

        #endregion

        #region Helpers

        private void OnTerminalOutput(string text)
        {
            AppendTerminalOutput(text);
        }

        private void AppendTerminalOutput(string text)
        {
            // Ensure UI thread
            if (System.Windows.Application.Current?.Dispatcher != null && !System.Windows.Application.Current.Dispatcher.CheckAccess())
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() => AppendTerminalOutput(text));
                return;
            }
            
            TerminalOutput += $"{DateTime.Now:HH:mm:ss} {text}\n";
        }

        private void SaveConfig()
        {
            _persistenceService.SaveConfig(_appConfig);
        }

        private void SortRepositories()
        {
            // Simple sorting by LastAccessTime Descending
            // ObservableCollection doesn't support Sort directly easily without extension or creating new view
            // We can use CollectionViewSource in View, or just reorder list.
            // For simplicity, let's reorder the list.
            var sorted = GitRepositories.OrderByDescending(r => r.LastAccessTime).ToList();
            GitRepositories.Clear();
            foreach (var item in sorted) GitRepositories.Add(item);
        }

        private void CheckMissingRepositories()
        {
            foreach (var repo in GitRepositories)
            {
                repo.IsMissing = !System.IO.Directory.Exists(repo.LocalPath);
            }
        }

        #endregion
    }
}
