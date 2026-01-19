using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace LocalDevAssetsManager.Services
{
    public class GitService
    {
        public bool IsGitRepository(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                return false;

            return Directory.Exists(Path.Combine(path, ".git"));
        }

        public string GetRemoteUrl(string path)
        {
            try
            {
                // Simple parsing of config file to avoid spawning process if possible, 
                // but process is more robust. Let's try process first for reliability.
                var startInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = "config --get remote.origin.url",
                    WorkingDirectory = path,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process != null)
                {
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    return output.Trim();
                }
            }
            catch
            {
                // Fallback or ignore
            }
            return string.Empty;
        }

        public IEnumerable<string> FindGitRepositories(string rootPath)
        {
            var repos = new List<string>();

            if (IsGitRepository(rootPath))
            {
                repos.Add(rootPath);
                return repos;
            }

            try
            {
                // Check immediate subdirectories
                foreach (var dir in Directory.GetDirectories(rootPath))
                {
                    if (IsGitRepository(dir))
                    {
                        repos.Add(dir);
                    }
                }
            }
            catch (Exception)
            {
                // Access denied etc.
            }

            return repos;
        }

        public async Task ExecuteGitCommandAsync(string workingDirectory, string arguments, Action<string> outputCallback)
        {
            await RunProcessAsync("git", arguments, workingDirectory, outputCallback);
        }

        private async Task RunProcessAsync(string fileName, string arguments, string workingDirectory, Action<string> outputCallback)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            outputCallback?.Invoke($"> {fileName} {arguments} ({workingDirectory})");

            using var process = new Process();
            process.StartInfo = startInfo;
            process.OutputDataReceived += (sender, e) => { if (e.Data != null) outputCallback?.Invoke(e.Data); };
            process.ErrorDataReceived += (sender, e) => { if (e.Data != null) outputCallback?.Invoke(e.Data); };

            try
            {
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                await process.WaitForExitAsync();
            }
            catch (Exception ex)
            {
                outputCallback?.Invoke($"Error starting process: {ex.Message}");
            }
        }
    }
}
