# VR Kanojo 2018 VisionPro 工程恢复

## 首次打开

1. 将私有仓库克隆到新 Mac 的 `~/Desktop/VRKanojo-VisionPro`。模拟器控制和真机连播脚本会从这个路径查找工程。若本机已有此目录，请保留原目录，避免覆盖。
2. 安装 Unity Hub、Unity 6000.0.0f1 的 visionOS Build Support、Python 3、Xcode 与对应的 visionOS SDK 和模拟器。构建脚本按 Unity Hub 默认位置查找编辑器。
3. 用指定版本的 Unity 打开 `UnityProject`。等待 Package Manager 完成解析、资源导入结束，再关闭编辑器。构建脚本会在启动 Unity 之前，从已解析的 `com.unity.ugui` 包读取组件 GUID。
4. 在项目根目录运行下列命令。首次构建会生成本机 Xcode 工程、日志和构建缓存。

## 模拟器

```zsh
./"VR Kanojo 2018 VisionPro.command" --build
```

应用名为 `VR Kanojo 2018 VisionPro`，应用标识为 `local.vrk.visionlesson`。使用以下任一命令复测现有安装。

```zsh
./"VR Kanojo 2018 VisionPro.command" --auto-outfit --pairs
./"VR Kanojo 2018 VisionPro.command" --help
```

## Apple Vision Pro

在 Xcode 中配置个人开发团队、配对头显并启用开发者模式。脚本要求可用的个人团队和目标头显各有一个。第一条命令生成并检查未签名的设备构建，第二条只检查目标，第三条会签名并安装。执行安装前请佩戴并解锁头显。

```zsh
./"VR Kanojo 2018 VisionPro.command" --device
./Install-VR-Kanojo-2018-VisionPro.command --check
./Install-VR-Kanojo-2018-VisionPro.command
```

安装成功后，运行 `./Replay-VisionPro-Pairs.command` 可按场景自动换装并连播八组动作。脚本会核对本机安装回执和头显上应用的位置。新克隆需要先在本机完成安装。

## 数据与核对

- `UnityProject/Assets` 包含原始场景、可运行场景、脚本、模型、材质、纹理、音频、动作和元数据。`WindowsBuild.cs` 使用 `WindowsScenes/Init.unity` 和其余 29 个处理后的场景，按 Windows 1.07 的顺序导出。
- `game/UserData` 保留编辑器读取的服装设置与服装表。`game/VR_Kanojo_Data` 保留场景校验所需的 `globalgamemanagers` 和 `level0` 至 `level29`。
- `UnityProject/Assets/StreamingAssets/abdata` 保存 Windows 资源包。导出时旧版资源包会从生成的 Xcode 工程中移除。核对脚本查找的 `game/abdata` 与此处的 200 个文件内容一致。
- 在新克隆中，可按下列命令运行可选的 Windows 数据核对。测试环境使用 Python 3.10 和 UnityPy 1.25.4。已存在的 `game/abdata` 会保留。

```zsh
if [[ ! -e game/abdata && ! -L game/abdata ]]; then
    ln -s ../UnityProject/Assets/StreamingAssets/abdata game/abdata
fi
python3 -m venv UnityProject/Library/audit-env
UnityProject/Library/audit-env/bin/python -m pip install UnityPy==1.25.4
UnityProject/Library/audit-env/bin/python tools/route_audit.py --project "$PWD"
UnityProject/Library/audit-env/bin/python tools/verify_lesson.py "$PWD"
```

## 记录

- [真机八组动作测试](verification/VisionPro-8-Pairs.md)记录自动输入、头部追踪和未验证项。
- [模拟器场景复测](verification/VR-Kanojo-14-Checks.md)与[服装复测](verification/VR-Kanojo-Auto-Pairs.md)记录对应版本的结果。
- [项目进展](PROGRESS.md)按时间倒序记录开发历史。旧版命令和预览仅供回顾。桌面上的原始进展文件保留在本机，仓库使用去掉本机账号、设备标识和内网地址的副本。

本仓库保留重建移植版所需的工程与资源。Unity 缓存、签名、安装回执、生成的应用、原始 Windows 安装目录及重复提取目录留在本机。
