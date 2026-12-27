# VR Kanojo 2018 VisionPro 工程恢复

## 首次打开

1. 将私有仓库克隆到新 Mac 的 `~/Desktop/VRKanojo-VisionPro`。模拟器控制和真机手动测试脚本会从这个路径查找工程。若本机已有此目录，请保留原目录，避免覆盖。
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

安装成功后，运行 `./Replay-VisionPro-Pairs.command` 进入真机手动测试。脚本会核对本机安装回执和头显上的应用位置，并从第 1 组开始。新克隆需要先在本机安装。保留原脚本名方便继续使用旧快捷方式。

1. 看向原生窗口里的按钮，拇指和食指轻捏再松开。窗口可移动。看向速度百分比，捏住上下拖动，或点按加减键调速。开场语音或动作过渡期间，部分指令暂时不可用。
2. 允许手部追踪后，双手可分别在场景内有效的近距离区域捏合、移动和松开。丢失追踪后先张手，再重新捏合。使用面板无需用手指瞄准，不显示彩色光标。
3. 用窗口上方的左右箭头切换 8 组，选择“退出”返回标题。服装沿用 Windows 场景规则。默认手动模式不会自动作答、定时换场或写入课程完成记录。
4. 关闭原生窗口时，场景内的面板可以通过系统捏合事件选择，按钮没有原生窗口的注视高亮。再次运行手动测试脚本可以重开窗口。

可选的 `./Replay-VisionPro-Pairs.command --visit-eight` 从第 1 组开始，每组保持 14 秒，再自动换到下一组，最后返回标题。操作由佩戴者完成，不会模拟捏合或按键。手动翻组将取消本次定时切换。模拟器使用 `SIMCTL_CHILD_VRK_VISIT_EIGHT=1 ./"VR Kanojo 2018 VisionPro.command" --hands` 可做同样的检查。主菜单和选项页通过原生窗口选择。窗口右上角箭头可收起菜单。

在模拟器中运行 `./"VR Kanojo 2018 VisionPro.command" --hands`。启动后停在第 1 组，点按原生窗口，按住百分比上下拖动。模拟器中的 `PC_HAND_TRACK state=-3` 表示没有 ARKit 真手关节数据。验证真手和注视精度需要佩戴头显。

构建脚本使用 `tools/vision-input/isolate.py` 在 Unity 导出前后备份有主文件的编号冲突副本，避免旧版 IL2CPP 注册表被重复编译。备份保存在 `UnityProject/Library/VRKIsolated` 和 `UnityProject/Builds/.VRKIsolated`。构建脚本会在 Unity 导出后运行 `tools/vision-input/install.py`，把 SwiftUI 窗口和系统空间事件接入 Xcode 工程。请从项目脚本重新导出，避免手动导出时漏掉这一步。真机日志中的 `PC_SPATIAL_PANEL native=1` 表示原生面板已显示，`native=0` 表示场景内面板。

这版把原版的扳机、手柄方向和按钮映射到手势。手部碰撞使用捏合点与掌心半径近似原版双胶囊。独立手柄模型、震动与击打反应暂未复现。第 19 场保留原版第三人称指令和镜头，额外接入第一人称场景的接触层。近距离捏合不会代替「开始」或「停止」。面板的「追踪中」表示系统识别到手，「接触中」表示已经抓取。双手可以各自操作不同区域，同一区域由后抓取的手接替。

直接进入第 8 组时，模拟器运行 `./"VR Kanojo 2018 VisionPro.command" --group 8`，装好新版本的头显运行 `./Replay-VisionPro-Pairs.command --group 8`。组号可选 1 至 8，指定组号不会定时换组。此时日志应显示 `PC_CONTACT_READY index=19 zones=5 profiles=20` 和 `PC_HAND_BEGIN index=19 action=0 contacts=1`。可在 Unity 导出后通过批处理的 `-executeMethod WindowsContactChecks.CheckEighthGroup` 复测双手判定，测试只在编辑器中运行。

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
