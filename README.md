

中文版（zh）：[README_zh](README_zh.md)

Local Dev Assets Manager is a Windows desktop application built with WPF (.NET 8), designed to help developers efficiently manage scattered local Git repositories, frequently used folders, and external development tools.

<img width="1114" height="749" alt="image" src="https://github.com/user-attachments/assets/8c9aa3e8-c73b-4b32-9eee-4fe7bb52d9a1" />

<img width="1105" height="443" alt="image" src="https://github.com/user-attachments/assets/0f1d330e-bcde-48f1-aed9-68493a52eead" />


## ✨ Key Features

### 1. Git Repository Management
*   **Unified View**: Centrally manage multiple local Git repositories, displaying remote URLs and status.
*   **Batch Operations**:
    *   **Batch Pull**: Fetch the latest code from multiple repositories with one click.
    *   **Batch Commit & Push**: Simultaneously execute `git add .` → `git commit` → `git push` across multiple repositories.
    *   **Auto-sorting**: Repositories are automatically sorted by most recently used.
*   **Repository Recovery**: After switching computers or environments, missing local repositories can be restored in bulk via `git clone` using remote URLs recorded in the configuration file.
*   **Status Monitoring**: Real-time terminal output display of Git command execution results.

### 2. Folder Management
*   **Size Scanning**: Add and manage regular folders, with asynchronous folder size scanning (supports caching results).
*   **Quick Access**: Double-click to open any folder instantly.

### 3. External Tool Integration
*   **Quick Launch**: Register paths to commonly used development tools (e.g., VS Code, Typora).
*   **Icon Extraction**: Automatically extract and display icons from `.exe` files in the top toolbar.
*   **Associated Opening**: With a tool selected, double-clicking a Git repository opens it directly in that tool.

### 4. Data Persistence
*   All configurations (repository paths, tool list, folder info) are automatically saved to `config.json`, enabling easy migration and backup.
*   Includes automatic config backup and fault-tolerance mechanisms to prevent data loss due to unexpected errors.

---

## 🛠️ Prerequisites

*   **Operating System**: Windows 10 or Windows 11
*   **Runtime**: [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
*   **Dependencies**: [Git](https://git-scm.com/) must be installed and added to the system PATH (ensure `git` commands work directly in CMD or PowerShell).

---

## 🚀 Quick Start

### Running the App
1. Ensure the .NET 8 runtime is installed.
2. Download the release package or build it yourself.
3. Double-click `LocalDevAssetsManager.exe` to launch.

### Common Operations
*   **Add a Repository**: In the "Git Repositories" tab, click "Add Repo/Folder" and select a folder containing `.git`.
*   **Batch Update**: Select repositories and click "Pull Selected".
*   **Batch Commit**: Select repositories, enter a commit message, then click "Commit & Push".
*   **Add a Tool**: Click the "+" button in the top toolbar and select an `.exe` file.
*   **Open a Repo with a Tool**:
    1. Click a tool icon in the top toolbar (it will be highlighted with a blue border).
    2. Double-click a Git repository entry to open it with the selected tool.
    3. If no tool is selected, double-clicking opens the repo in File Explorer by default.

---

## 📦 Build & Publish

If you wish to modify the source code or generate your own release package, follow these steps:

### Development Environment Requirements
*   Visual Studio 2022 (with .NET 8 support) or VS Code + C# Dev Kit
*   .NET 8.0 SDK

### Build Commands

Open a terminal in the project root directory (where the `.sln` or `.csproj` file resides):

1.  **Restore Dependencies**:
    ```powershell
    dotnet restore
    ```

2.  **Build & Run (Debug)**:
    ```powershell
    dotnet run --project LocalDevAssetsManager/LocalDevAssetsManager.csproj
    ```

### Publishing

Use `dotnet publish` to generate distributable executables (with or without the runtime included).

**Option A: Framework-dependent Deployment**  
*Smaller package size; requires users to have .NET 8 Runtime installed.*
```powershell
dotnet publish -c Release -r win-x64 --self-contained false -o ./publish
```

**Option B: Self-contained Deployment**  
*Larger package size; includes the .NET runtime so users don’t need to install anything.*
```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish_single
```

After publishing, the contents of the `./publish` or `./publish_single` directory are ready for distribution.

---

## 📂 Project Structure

```
LocalDevAssetsManager/
├── Models/             # Data models (GitRepository, ExternalTool, etc.)
├── ViewModels/         # MVVM view models (MainViewModel)
├── Services/           # Business logic services (GitService, PersistenceService, etc.)
├── Converters/         # WPF UI value converters
├── Views/              # (Optional) Separate view files, if used
├── App.xaml            # Application entry point and resources
└── MainWindow.xaml     # Main window UI
```

## 📝 Configuration File

On first launch, the app automatically generates `config.json` with the following structure:
```json
{
  "AppSettings": { "SelectedToolId": "..." },
  "ExternalTools": [ ... ],
  "GitRepositories": [ ... ],
  "ManagedFolders": [ ... ]
}
```
*   If the app crashes on startup or the config becomes corrupted, it will automatically rename the old config with a `.bak` suffix and reset to defaults.

---

## 🤝 Contributions

Issues and Pull Requests are welcome to help improve this tool!
