# Local Dev Assets Manager (本地开发资源管理器)

Local Dev Assets Manager 是一个基于 WPF (.NET 8) 开发的 Windows 桌面应用程序，旨在帮助开发者高效管理本地散乱的 Git 仓库、常用文件夹以及外部开发工具。

## ✨ 主要功能

### 1. Git 仓库管理
*   **统一视图**：集中管理本地多个分散的 Git 仓库，查看远程地址和状态。
*   **批量操作**：
    *   **批量 Pull**：一键拉取多个仓库的最新代码。
    *   **批量 Commit & Push**：支持对多个仓库同时执行 `git add .` -> `git commit` -> `git push` 流程。
    *   **自动排序**：仓库列表根据最近使用时间自动排序。
*   **仓库恢复**：更换电脑或环境后，可根据配置文件中记录的远程地址，批量 `git clone` 恢复本地缺失的仓库。
*   **状态监控**：实时显示 Git 命令执行结果的终端输出。

### 2. 文件夹管理
*   **大小扫描**：支持添加管理普通文件夹，并异步扫描文件夹大小（支持缓存结果）。
*   **快速访问**：双击即可打开文件夹。

### 3. 外部工具集成
*   **快捷启动**：添加常用的开发工具（如 VS Code, Typora 等）的 EXE 路径。
*   **图标提取**：自动从 EXE 文件中提取图标显示在界面顶部。
*   **关联打开**：选中某个工具后，双击 Git 仓库列表，可直接使用该工具打开对应仓库目录。

### 4. 数据持久化
*   所有配置（仓库路径、工具列表、文件夹信息）自动保存到 `config.json`，方便迁移和备份。
*   具备配置文件自动备份与容错机制，防止因异常导致配置丢失。

---

## 🛠️ 使用条件 (Prerequisites)

*   **操作系统**: Windows 10 或 Windows 11
*   **运行环境**: [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
*   **依赖工具**: 系统需安装 [Git](https://git-scm.com/) 并配置好环境变量（确保 cmd/powershell 中可直接执行 `git` 命令）。

---

## 🚀 快速开始

### 运行方式
1.  确保已安装 .NET 8 运行时。
2.  下载发布包或自行编译。
3.  双击 `LocalDevAssetsManager.exe` 启动。

### 常用操作指南
*   **添加仓库**：在 "Git Repositories" 标签页点击 "Add Repo/Folder"，选择包含 `.git` 的文件夹。
*   **批量更新**：勾选需要更新的仓库，点击 "Pull Selected"。
*   **批量提交**：勾选仓库，在文本框输入 Commit Message，点击 "Commit & Push"。
*   **添加工具**：点击顶部工具栏的 "+" 号，选择 `.exe` 文件。
*   **使用工具打开仓库**：
    1.  点击顶部的工具图标（图标会被蓝色框选中）。
    2.  双击下方的 Git 仓库行，即可用选中的工具打开该仓库。
    3.  若未选择工具，双击默认使用资源管理器打开。

---

## 📦 如何构建与打包 (Build & Publish)

如果你需要自行修改源码或生成发布包，请参考以下步骤：

### 开发环境要求
*   Visual Studio 2022 (支持 .NET 8) 或 VS Code + C# Dev Kit
*   .NET 8.0 SDK

### 构建命令

在项目根目录下（包含 `.sln` 或 `.csproj` 的目录）打开终端：

1.  **还原依赖**:
    ```powershell
    dotnet restore
    ```

2.  **编译运行 (Debug)**:
    ```powershell
    dotnet run --project LocalDevAssetsManager/LocalDevAssetsManager.csproj
    ```

### 发布打包

要生成可分发的独立 `exe` 文件（包含或不包含运行时），可以使用 `dotnet publish` 命令。

**方式 A：依赖框架发布 (Framework-dependent)**
*   生成的包体积小，但用户电脑必须安装 .NET 8 Runtime。
    ```powershell
    dotnet publish -c Release -r win-x64 --self-contained false -o ./publish
    ```

**方式 B：独立发布 (Self-contained)**
*   生成的包体积大，但内置了 .NET 运行时，用户无需安装环境即可运行。
    ```powershell
    dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish_single
    ```

打包完成后，`./publish` 或 `./publish_single` 目录下的文件即为发布产物。

---

## 📂 项目结构

```
LocalDevAssetsManager/
├── Models/             # 数据模型 (GitRepository, ExternalTool, etc.)
├── ViewModels/         # MVVM 视图模型 (MainViewModel)
├── Services/           # 业务逻辑服务 (GitService, PersistenceService, etc.)
├── Converters/         # WPF UI 转换器
├── Views/              # (可选) 如果有分离的 View 文件
├── App.xaml            # 应用程序入口与资源
└── MainWindow.xaml     # 主窗口 UI
```

## 📝 配置文件说明

程序首次运行会自动生成 `config.json`，结构如下：
```json
{
  "AppSettings": { "SelectedToolId": "..." },
  "ExternalTools": [ ... ],
  "GitRepositories": [ ... ],
  "ManagedFolders": [ ... ]
}
```
*   如果遇到启动崩溃或配置损坏，程序会自动将旧配置重命名为 `.bak` 后缀并重置配置。

---

## 🤝 贡献
欢迎提交 Issue 或 Pull Request 来改进这个工具！
