# VR Kanojo → Apple Vision Pro 移植进展 / 交接文档

本机更新于 2026-12-28 00:48 CST

## 第 8 组的近距离双手交互

- Windows 版 `Caress3rd` 通过指令控制双人动作，未注册 `BodyTouchManager`。第 19 场沿用这条路径并叠加第 18 场的近手接触层。仅在导出时读取 `WindowsScenes/aibu.unity` 的球体尺寸和局部偏移，再绑定到第 19 场自身的女方骨骼。原有第三人称机位、自动服装和动作切换不变。
- 对照两场的骨骼路径、5 个区域、20 份配置和 252 个局部姿态样本，逐项相符。沿用双手的两种捏合方式。额外道具和非手部控制未映射到捏合。面板状态区分追踪与实际接触，释放、换手或追踪中断后清除对应手的占用。
- 离线检查 `WindowsContactChecks.CheckEighthGroup` 只在编辑器批处理执行。已验证双手独立接触、交叉操作、转交、阈值、丢失追踪、位置跳变和恢复原始姿态。模拟器以手动模式冷启动第 1、4、8 组，检查双人动画和原生面板。第 8 组的 `PC_HAND_BEGIN` 现在记录 `contacts=1`。模拟器不提供真实关节坐标。
- 可用 `--group 8` 直接启动手动测试。下方较早的 8 组真机日志来自仅支持面板的版本。

## 左肘绑定、八组模拟器复核与原生菜单

- 身体预制体 p_cf_body_00 的两份蒙皮骨骼列表都把索引 41 指到裙骨 495478。修正为左肘 495480，保留裙骨父子关系、原始网格、顶点权重和脸部。WindowsRig 在导出时逐项核对骨骼路径，12 个场景中 24 份网格、2,496 处绑定全部匹配。
- 模拟器第 1 组实拍确认左肘尖角消失。第 1 组待机动作离线采样 41 帧，受影响区域最长网格边从 137.68 毫米降到 33.14 毫米。
- WindowsOutfitBuilder 在 VR_Houshi、VR_Sonyu、aibu 和 aibu 3rd 跳过独立遮罩，保留其他场景和服装逻辑。模拟器按 3+4+1 跑完 8 组，逐组核对双人待机、overlay=False 与原生面板。只定时换组，未注入按钮或模拟手势。
- 主菜单和选项页接入原生窗口，调用游戏原有按钮事件。回到 Title 时窗口发布了 9 项，原先未接通的设置仍禁用。没有代替佩戴者点按。已在模拟器确认原生主菜单可见。
- 2026-12-28 00:36 CST，已覆盖安装同标识 30 场景真机版。世界追踪正常启动，已同时识别双手并收到原生按钮事件。未注入按键、捏合或手部动作。真机按顺序进入第 1 至 8 组，逐组核对了双人动画、原生面板、自动服装和遮罩关闭。前 3 组定时切换，第 4 组手动翻到第 5 组时取消计时。已回到原生主菜单。已收到主菜单原生选择事件。已从主菜单进入换装室，7 项原生菜单可见。

## visionOS 原生注视与捏合

- 同一应用 `local.vrk.visionlesson` 的 SwiftUI 面板由系统处理注视高亮与捏合。移除左右手彩色光标和指尖瞄准。点击加减或捏住百分比上下拖动调速，顶部箭头手动换组。关闭窗口时，原场景面板按系统捏合事件提供的选择射线处理输入。
- `Replay-VisionPro-Pairs.command` 使用 `VRK_PC_CHECK=hands`、`VRK_OUTFIT=auto`、`VRK_MANUAL=1` 和 `VRK_SIM_PAD=0`。从第 1 组开始，保留场景服装，关闭自动输入和连播。下方 8 组连播记录仅适用于旧版本。
- `tools/vision-input` 的 Swift 文件在 Unity 导出后注入应用目标，`VRKSpatial.mm` 与 Unity 交换面板事件。切场清空队列。近距离操作沿用 `VRKHands.mm` 和 ARKit 的双手跟踪，手势结束或丢失后要再次张手。系统无法判断面板操作用哪只手时，短暂屏蔽两只手的近距离输入。
- 已核对场景 15、16、18 各 36、48、20 份接触配置及 728 个方向与静止绑定。第 19 场保留独立指令路径。原版双胶囊碰撞仍使用捏合点与掌心半径近似，未复现控制器震动、独立手模和击打层。
- 模拟器已覆盖安装 30 场景完整版，使用 --hands 进入 15 场第 1 组。PC_HAND_RUN auto=0 replay=0 pad=0，PC_SPATIAL_PANEL native=1 cursor=0，双人待机持续更新。已修复重复的 SwiftUI AppSceneDelegate 引起的退出。未发送测试手势。
- 2026-12-28 00:08，已覆盖安装同标识的 30 场景真机包。上次启动因重复编译了缺两个 AR Foundation 模块的旧注册表而中止。修复版已隔离旧副本，65 个模块逐个匹配，编译记录中两种注册表各只有一份。窗口使用与模拟器验证相同的 SwiftUI 代理配置。
- 已在头显进入第 1 组，世界追踪运行，PC_HAND_RUN auto=0 replay=0 pad=0，PC_SPATIAL_PANEL native=1 cursor=0。已收到原生按钮事件，手动切换至第 2 组后仍在手动模式。未注入任何输入。已读到双手同时追踪。第 8 组保留独立面板操作，未配置近距离接触。

## Vision Pro 真机 · 8 组双人动作连播

- 通过原应用更新，设备回读同一标识 `local.vrk.visionlesson`，核对了 30 个场景、元数据和运行位置。已在实体头显上从 Init2 连续运行至标题，历时约 98.6 秒。第 15 场 3 组、第 16 场 4 组、第 19 场 1 组，逐组核对开始、动作编号、双方骨架位移、状态名、输入和结束事件。共 8,991 帧双人动作采样，58 次程序处理的输入。采样帧数不能当作显示帧率。
- 八组均按场景自动换装，匹配上一轮的 Windows 规则。每组都加载了脸部和 5 个身体材质槽。AR 会话已进入 SessionTracking，逐组读到了设备姿态，第 7 组出现一次持续约 0.08 秒的缺锚点提示，涉及 9 帧，随后恢复。实测使用自动输入，未逐项验证真机手部操作，日志也不能代替佩戴者对肤色的判断。
- 首次运行切到第 4 组时进程收到 SIGKILL。报告显示旧场景在 LateUpdate 读取音频采样位置时等待资源锁，预加载线程正在解码下一场音频。现在先停用旧面板、音频反馈及后续采样，再异步加载。复测第 3、4 组之间的加载时间为 5.2 秒。
- 旧版曾通过 Replay-VisionPro-Pairs.command 连播。该脚本校验安装回执后重启同一个应用，无需重新安装。脚本显式设置 `VRK_PC_CHECK=pairs` 和 `VRK_OUTFIT=auto` 后冷启动进入连播。保留真机头部追踪和自然转头，演示不会因转头退出，也不会增加剧情完成次数。返回标题后不循环。日常游玩请从主屏幕冷启动。实机追踪诊断使用 UnityEngine.Debug.Log 写出 ROOM_AR 和 ROOM_XR。

| 顺序 | 场景 | 动作编号 | 时长（秒） | 双人采样帧 | 输入事件 |
|---:|---:|---:|---:|---:|---:|
| 1 | 15 | 0 | 11.0 | 1095 | 8 |
| 2 | 15 | 1 | 11.0 | 1101 | 8 |
| 3 | 15 | 2 | 11.0 | 1098 | 8 |
| 4 | 16 | 0 | 12.0 | 1200 | 8 |
| 5 | 16 | 1 | 13.2 | 1322 | 8 |
| 6 | 16 | 2 | 13.2 | 1322 | 8 |
| 7 | 16 | 3 | 11.0 | 1098 | 8 |
| 8 | 19 | 0 | 7.6 | 755 | 2 |

## Vision Pro 实机验证 · 追踪和显示已恢复

- 20:23 签名修复版已覆盖安装。安装回执、头显应用列表和运行进程均指向同一个新安装位置。头显上只有一份 `VR Kanojo 2018 VisionPro`。保留 30 个场景、按场景自动换装和肤色修复。无线传输曾中断，重新连接 Device Hub 后完成。
- 20:24 在实体 Apple Vision Pro 上用手动输入模式直达 `VK_Adv:01`。世界追踪启动并报告 Running。用户实际佩戴确认能看见房间和角色，转头正常。场景有两段语音播放、提问、一次 YES 输入以及后续动作 16、18，随后进入 `Interactive:01`。本次没有重放头部动作或写入剧情进度。
- 旧版连续缺少设备锚点的问题已解除。观察期间 20:24:26 和 20:24:34 仍有两小段提交被拒的记录，分别 7 帧和 12 帧，进入 Interactive 后截至本次检查没有新增。Instruments 采样区间为 20:24:24.873–20:24:32.311，未导出有效的逐帧统计，无法据此判断原因或估算帧率。
- 本项目全局 Debug 类只在 Unity 调试构建时输出，VisionRoomOrigin 的 ROOM_AR 和 ROOM_XR 在本次包中没有输出。已通过原生 AR 提供器状态、相机位置、交互和佩戴者确认交叉验证。此轮仅验证了学习房间至 Interactive 这一条路径。

## 之前的进展 · 19:59 首次运行与头显追踪修复

- 用户在头显上信任了 Xcode 个人开发者。正常启动请求获接受。用只在本次进程生效的 `VRK_PC_CHECK=manual`、`VRK_LESSON_TEST=manual` 直达学习房间，保留真人点头摇头，不记剧情进度。未修改角色、服装、存档或原始场景。
- 真机旧包的执行记录为 Init2 → VK_Adv:01（场景索引 8），LESSON_SKIN、14/15 动作、两段语音、提问和 LESSON_UI 都执行了。但没有启动 world tracking，也没有 ROOM_XR，系统抛出 11,537 条 `Presenting a drawable without a device anchor. This drawable won't be presented.`。已主动停止该次异常渲染。
- VisionRoomOrigin.cs 在第一个场景加载前为实体头显创建独立的 AR Foundation ARSession，在单场景切换时用 DontDestroyOnLoad 保持。跳过编辑器和模拟器。Unity 和 Xcode 构建成功，签名包元数据含 StartDeviceTracking。保留 30 个原场景及 10 个适用场景的自动服装和身体材质设置。Xcode 个人开发签名有效期仍至北京时间 2027-01-03 19:14。
- 真机日志可用 devicectl device process launch 的 --console，加启动环境 OS_ACTIVITY_DT_MODE=YES 和 NSUnbufferedIO=YES。按顺序验证 Starting world tracking provider、ROOM_AR state=SessionTracking、ROOM_XR 和 LESSON_UI，留意进入场景后是否仍持续报缺少 device anchor。模拟器结果无法代替这项检查。

## 之前的进展 · 19:28 Vision Pro 真机部署 · 自动服装和身体肤色

- 2026-12-27 在一台配对的实体 Apple Vision Pro 上安装了 `VR Kanojo 2018 VisionPro`。保留原应用标识 `local.vrk.visionlesson`。同包更新已完成，头显最终回读仅一个同名同标识的应用。没有远程启动沉浸空间，实际显示效果与手势待佩戴验证。
- 这次从桌面工程重新导出并签名。已比对 30 个场景文件、场景顺序、globalgamemanagers 和 IL2CPP 元数据。10 个适用场景各自绑定了 5 个身体皮肤材质槽。构建时校验了 88 条服装规则和 5 个启动模式用例。
- 设备构建由 WindowsOutfitBuilder 将 `automaticByDefault` 写入场景。从主屏幕冷启动时 WindowsOutfit 默认按原版场景规则处理服装和配饰，无需启动参数。运行中仍可切换到 PC 存档模式。未改 Windows 存档、脸部或模拟器安装。
- Xcode 个人团队开发描述文件有时效。到期可在桌面项目目录运行 `./Install-VR-Kanojo-2018-VisionPro.command` 重新签名和安装。若代码有改动，先运行 `./"VR Kanojo 2018 VisionPro.command" --device` 重新导出。
- 本次无线安装首次超过 300 秒后头显仍继续安装，19:22 已收到成功回执。同标识重试用的是逐文件比对一致的同一签名包。安装脚本已把超时改为 1200 秒，并在发现 FinderInfo 时先复制到临时目录去掉附加属性，再校验场景和签名。若以后命令超时，先从设备回读结果，避免重复传输。

## 之前的进展 · 19:08 模拟器身体肤色修复

- 女方身体原来由 WindowsOutfit 换成固定方向光并额外混入底色，脸部由 LessonSkin 按场景照明。现在 WindowsOutfitBuilder 在构建时收集五个身体皮肤材质槽，含未激活的换装变体，并校验原始贴图。LessonSkin 复用同一套光照和色彩平衡，按源材质复用实例并在销毁时释放。没有更改脸部网格、脸部贴图、着色器代码或 Windows 存档。
- 第 15 场同机位的自动服装实测，脸颈 ΔE76 从 16.7 降至 4.9，脸肩从 14.4 降至 9.7。存档穿着状态脸与前臂从 13.3 降至 4.7。比较的是脸颊和下巴与身体取样之间的色差，仍有环境光、动作和阴影差异。第 18 场夜景作了目视对照。详见项目目录内的 VR-Kanojo-Skin-Comparison.html。
- 模拟器同一包重新运行 `--auto-outfit --pairs`，八组都记录了五个身体皮肤材质槽、双人骨架位移和结束事件，共 5,464 帧双人采样，最终返回标题。未更新真机。

## 之前的进展 · HScene 服装、双人控制器和操作

本轮基于桌面 Windows 1.07 的游戏目录和导出资源。Windows 程序、UserData 和原始场景均保持不变。同一应用标识 `local.vrk.visionlesson`，本轮只装到模拟器。

- 构建时读取 `game/UserData/Config/Config.xml` 和 `game/UserData/dress/dress.dat`。当前服装配置的 12 项均为穿着，配饰为自动。按已选服装编号从原版表加载，场景 11、12、15–19、27–29 不再创建学习场景专用睡衣。C 在当前游戏进程切换存档策略和原版场景自动策略。衣柜其它服装组合和材质仍需逐项检查。
- 15、16 从 AnimationInfo 逐行读取男女控制器、动作类型、锚点、待机表和 VRcam。19 按原控制器接入两人，17、18 沿用原版女方单控制器。WindowsPartner 根节点保留运行时 Animator，按共同的归一化时间和过渡系数采样。15、16 接入原版语音表、表情曲线、第一人称遮罩、结束图标和速度及进度判断。
- 课程入口根据本机完成次数判断首次，保留原版两条浴室例外。演示不改通关次数。自动演示会跳过点头和摇头并调整取景，手动控制使用相同场景和动作逻辑。模拟器终端转发仅在启动时显式开启，无网络服务。
- `./"VR Kanojo 2018 VisionPro.command" --hscene` 运行四张卡片与五个角色场景。`--pairs` 连续运行八组双人控制器。`--auto-outfit --hscene` 使用原版自动服装。双击项目目录的 `VR Kanojo Simulator Controls.command` 可选择课程并从终端手动操作。A 主操作，B 次操作，P 换动作，+ 和 - 调速，T 收放面板，C 切服装策略，N 结束，Q 断开。
- 最终版本完成四张提示卡和五个角色场景的连续演示并返回标题。手动按键验证了第三页进入、换姿、开始、调速、面板、退出回课程，以及第三人称动作与服装模式切换。复测记录见 `HSCENE-CHECKS.md`。自动演示只覆盖所列状态。完整的 IK、接触和碰撞、道具、布料模拟、全部语音和结算条件、真机手势尚未逐项验证或还原。原导出表中有部分动画、背景音缺失。尚未与 Windows 原程序逐帧对齐。

## 上一轮 · 18:24 的 14 场启动验证

基线为本机 Windows 1.07，应用名为 VR Kanojo 2018 VisionPro，标识沿用 `local.vrk.visionlesson`。本轮仅更新 visionOS 模拟器的同一个安装包。原始 Windows 程序和 `Assets/Scene` 未修改。

- **14/14 独立启动通过。** 每项重新启动应用并进入指定场景，检查前 12 帧的异常、相机及场景组件。连续演示也完成 14 次场景切换并回到标题。复查全部 30 个构建索引，无缺失组件。这些测试不能证明完整剧情通关。
- **两页问号已修复。** 原始简体中文标题分别显示 13/13 和 7/7。未读取过的条目也直接显示名称。两张截图的已读数均为零。11 条新增剧情入口只读前两段动作，6 条新增互动入口只接入原表待机。没有把菜单标题和完整剧情覆盖率等同。
- 取消静态环境巡览。14 个场景在播放器构建副本中改用编辑器直接引用的原资源，避开旧版 Windows VR 服务和 Unity 5 资源清单。四张过渡卡按原表等待五秒并进入下一场。其余十个场景显示角色并执行输入。
- 原版没有独立命名为 HScene 的构建索引。此次走原来的 15–19 和 22–25，接入角色、原控制器、部分姿势切换、动作循环、接近判定以及模拟器输入。原来的双人配合、完整碰撞和道具逻辑、数值及结算、全部语音和分支尚未迁完。衣柜目前只接入眼镜抽屉。浴室只覆盖开场和一组互动。模拟器会调整部分场景的初始构图。
- **服装差异。** `Config/EtceteraSystem.cs` 的 `SetDefault(2)` 默认采用自动服装。按 `ALLClothChange`，VR_Houshi、VR_Sonyu、aibu 及浴室地图会隐藏服装。kiss 默认穿衣，特定主线入口另有覆盖。当前播放器复用 `LessonBuilder.Dress` 的长袖长裤，未移植此状态切换。脸部网格未改动。

### 运行方式

在项目目录运行 `./"VR Kanojo 2018 VisionPro.command"`，可附加下表参数。模拟器演示自动处理点头和摇头，普通模式可点击或按空格操作，Esc 或退格键返回。两个 VR 场景可用上、下方向键或滚轮启动和调节动作。

| 参数 | 功能 |
|---|---|
| `--scenes` | 自动演示本次修复的 14 个场景，HScene 相关场景优先 |
| `--hscene` | 自动演示 4 张过渡卡和 5 个角色场景 |
| `--scene 15` | 直接进入一个场景，可选 11、12、15–19、22–25、27–29 |
| `--page 1` | 自动选择第 1 页，允许 1–9，随后进入该页对应的原版入口 |
| `--route` / `--touch` | 查看剧情或互动菜单 |
| `--bootcheck` / `--scan` | 14 个独立启动检查 / 30 个场景反序列化检查 |
| `--showcase` | 从标题和教学一起演示，包含这 14 个场景 |
| `--manual` | 关闭模拟器自动回答 |
| `--build` / `--device` | 更新模拟器安装包 / 编译未签名设备工程。本次未部署真机 |

### 连续演示顺序与实测结果

| 索引 | PC 场景 | 冷启动 | 本轮验证 |
|---|---|---|---|
| 23 | beforeHoushi | 通过 | 自动进入 VR_Houshi |
| 15 | VR_Houshi | 通过 | 2 次事件，头和左手位移之和的最大值 33.6 cm |
| 24 | beforeSonyu | 通过 | 自动进入 VR_Sonyu |
| 16 | VR_Sonyu | 通过 | 2 次事件，头和左手位移之和的最大值 12.2 cm |
| 22 | beforeAibu | 通过 | 自动进入 aibu |
| 18 | aibu | 通过 | 2 次事件，头和左手位移之和的最大值 6.9 cm |
| 19 | aibu 3rd | 通过 | 2 次事件，头和左手位移之和的最大值 6.9 cm |
| 25 | beforeKiss | 通过 | 自动进入 kiss |
| 17 | kiss | 通过 | 2 次事件，头和左手位移之和的最大值 26.8 cm |
| 28 | VK_Adv_Bathroom | 通过 | 1 次事件，头和左手位移之和的最大值 55.2 cm |
| 29 | BathRoom | 通过 | 2 次事件，头和左手位移之和的最大值 72.8 cm |
| 11 | DressRoom | 通过 | 开关抽屉，依次试戴 3 副眼镜 |
| 12 | TrueLesson | 通过 | 原平板切换 2 次，共 9 个入口 |
| 27 | CharaViewer | 通过 | 3 个站姿切换 |

位移按头和左手距初始位置的距离相加，取演示期间的最大值。仅用于检查动画是否驱动骨骼。浴室剧情的事件来自自动台词，其他角色互动记录模拟输入。

### 课程选择测试

从原平板的选择回调进入提示页，等待自动切换后核对实际控制器与动作编号。九项均进入目标场景。这里的检查止于角色入镜。

| 页码 | 过渡页 | 目标索引 | 动作编号 | 控制器 |
|---|---|---|---|---|
| 1 | beforeKiss | 17 | 0 | `AC_kiss` |
| 2 | beforeAibu | 18 | 0 | `vk_aibu_f_00_000_00_motion` |
| 3 | beforeHoushi | 15 | 0 | `hh_f_00_000` |
| 4 | beforeHoushi | 15 | 1 | `hh_f_00_001` |
| 5 | beforeSonyu | 16 | 0 | `hs_f_00_000` |
| 6 | beforeSonyu | 16 | 1 | `hs_f_00_001` |
| 7 | beforeSonyu | 16 | 2 | `hs_f_00_002` |
| 8 | beforeHoushi | 15 | 2 | `hh_f_00_002` |
| 9 | beforeSonyu | 16 | 3 | `hs_f_00_003` |

## 历史记录 · 17:56 的静态巡览

- 以本机 Windows 1.07 为基准。模拟器已清理到一个应用，沿用 `local.vrk.visionlesson` 更新。名称为 `VR Kanojo 2018 VisionPro`，图标来自 `game/VR_Kanojo.exe` 的 256 像素图层，保留四角并延伸蓝色背景适配 visionOS。旧房间和学习启动器都转到同一应用。
- 运行 `./"VR Kanojo 2018 VisionPro.command" --showcase` 可自动观看。顺序包含设备提示、开场、教程、空相册、选择菜单、学习剧情、互动待机、单独渲染的 14 处静态环境或画布、片尾名单、退出页，最后回标题。演示约 8 分钟。无需本人点头或摇头。独立的 `--tour` 和 `--tour-no` 走同意和拒绝分支。`--overview` 只看 14 个静态预览。
- 默认双击正常启动。模拟器内的教程、注视和剧情选择会自动通过，模拟器 `--manual` 关闭自动回答。Y/N 可在自动确认前输入。真机正常运行保持真实姿态输入。测试不写解锁记录。
- `--build` 更新同一模拟器应用，`--device` 编译未签名真机工程，不自动安装。项目路径分别为 `UnityProject/Builds/VRKanojo2018VisionPro` 和 `UnityProject/Builds/VRKanojo2018VisionPro-Device`。本轮仅在模拟器实测，真机工程已编译；仅模拟器带环境预览。
- `--scan` 逐个加载场景、禁用根对象并检查缺失组件。`--bootcheck` 对旧场景分别启动新进程，隐藏画面并静音，检查早期回调。日志在 `UnityProject/Logs/VRKanojo2018VisionPro`。用 `tools/release_audit.py --log 路径` 与 `tools/route_audit.py` 核验，需 UnityPy。
- 构建过程用 `tools/restore_ugui.py` 修复副本的 296 个 uGUI 引用及 Map00ADV、Map01 的重复 ID。原始 `Assets/Scene`、Windows 数据和脸部网格不变。日间场景采用 Map00ADV、原身高与头部比例，适配材质仍有差异。已修正拒绝分支把闭眼和睁眼指令 21、20 误当作视线下标的问题。
- 详细结果和截图在 `VRKanojo2018VisionPro-Previews/`。下面是历史试验情况，旧学习原型的强制循环没有接入当前正常流程。

- **14 个可见场景有运行画面。** 其中包括单独调出的旧设备提示、两个选择菜单、空相册、局部剧情、互动待机和片尾文字。片尾没有插图，互动没有执行完整触摸脚本。
- **14 个场景的原逻辑启动失败。** 每个场景单独新开进程，关闭画面和声音，检查启动回调。13 个首先找不到旧版资源清单 `abdata/sound_data`，浴室剧情场景缺少 `Manager.Scene`。原版 Unity 5 资源包不兼容当前播放器，导出步骤仍会排除旧包。另用同一模拟器应用单独显示了 10 个环境机位和 4 张过渡页，未启动原角色或互动。
- **2 个初始化场景没有独立画面。** 片中用文字页记录。
- 已在模拟器自动跑过同意与拒绝两条路径。拒绝分支修复后重跑，第一次选择进入 007 段，第二次选择进入 017 段，再经 018 进入 Interactive 01 待机。测试跳过部分找书过程及尚未接通的剧情，未解锁全部分支。
- 13 个剧情条目、7 个互动条目属于场景内的分支。原版列表和 20 份命令表均已逐格核对，当前登记 2 个剧情入口及 1 个互动入口，另有序章。没有把显示菜单记为逐项游玩。

## 历史记录 · Vision Lesson 已接入 H 场景

- `VisionLesson` 学习段结束后，界面提示改为“点头进入下一段”，点头/YES 或按 Y/空格/左键进入 H 模式；H 模式在同一个角色身体/头部/房间上播放 6 段 H 动画：`SLoop1_00 → SLoop1Fast_00 → SLoop1Fast_01 → OrgasmF_IN_00 → Orgasm_OUT_00 → SLoop2_00`。
- 代码：`LessonPlayer.cs` 增加 `hClips` / `StartH()` / `hMode`；`LessonBuilder.cs` 绑定 6 个动画；H 模式隐藏学习用的睡衣和书本，保留当前原版脸部、头发、皮肤和房间。新增 `VRK_LESSON_TEST=h`（`SIMCTL_CHILD_VRK_LESSON_TEST=h`）可直接启动到 H 模式用于验证。
- 已验证模拟器：`LESSON_H start clips=6`，截图 `VisionLesson-Previews/VisionLesson-H-Test.jpg`；构建 `BUILD_RESULT=Succeeded errors=0`。
- H 模式保留原场景学习角色（脸/头发/皮肤不变），保留原 `cf_O_body_00`/`cf_O_body_01` 并启用；`cf_O_body_01.asset` 已换成 `BepInEx/Uncensors/Modelled uncensor` 的原始无码版本（保持原 GUID/meta），用于显示性器官；H 模式隐藏睡衣、书本。
- H 模式把相机/角色对齐到独立 HScene 的位置（origin `(0,1.2,-2)`，看向 `(0,0.9,0)`，角色 `(0,0,0)` 旋转 180°）；已确认截图身体完整、不透明、可见生殖器、无书本。
- 注意：这是把 H 段接在 VisionLesson 的同一角色上；旧独立 `HScene` 原型仍在。脸部/头发/皮肤处理不要改。

## 最新进展 · 学习场景肤色

双击项目根目录的 `vision-lesson.command` 查看已安装版本。机位 1 为问答近景，机位 3 能看到课本和双手。模拟器实拍与对照图在 `VisionLesson-Previews`。保留了上一版截图。

- 本次以迁移前的 Windows PC 版实拍为基准。在 Parallels 运行 PC 版，取第 015 段选项出现约 1.48 秒时的画面。对照相机坐标为 (0.569, 1.220, -1.300)，旋转为零，水平视场角 90°。PC 使用 Map00ADV 和 vk_scale_00 的身高 0.96、头部 1.03 缩放，移植版使用 Map00，未同步这组缩放。三栏图按相同尺度裁切并分别居中，未对截图调色。
- 仅处理学习场景的皮肤。UnityProject/Assets 下的 `Editor/LessonBuilder.cs` 校验贴图并绑定 P_face 和 cf_O_body_pajama_d。`Scripts/Assembly-CSharp/LessonSkin.cs` 在运行时复制 sakura_m_face、sakura_m_body_bace 两个材质。`Shader/VisionLessonSkin.shader` 处理导出时被设为 sRGB 的法线、遮罩和次表面散射查找表，按入射光方向分别校准亮部和暗部，用原遮罩控制鼻尖和嘴唇的反光。用局部光照近似 PC 的 Setting_2 效果，保留全局曝光、脸型、表情、头发、衣服和房间。原始贴图及材质文件不变。
- `VisionLesson-Skin-Compare.png` 从左到右为修复前、修复后、PC 原版。实拍原图分别为 `VisionLesson-01-Question.png`、`VisionLesson-Skin-Question.png` 与 `PC-Original-Question.png`。另有 `VisionLesson-Skin-Reading.png` 和 `VisionLesson-Skin-Book.png`。实拍均为 3840 × 2160。
- 取额头、画面左颊、右颊、鼻尖、下巴及颈部各一处，以局部 RGB 各通道中位数按 sRGB / D65 转 CIELAB。六处平均 L* 从 62.33 升至 71.71，PC 为 71.47。相对 PC 的六处平均 ΔE76 从 14.80 降至 2.35。这是截图的局部比较，无法代表所有角度或实体头显的显示效果。另核对墙面、木柜、头发和 UI 取样，RGB 中位数均保持一致。

| 取样区域 | PC 坐标 | 移植版坐标 | 取样边长（像素） | 修复前 ΔE76 | 修复后 ΔE76 |
| --- | --- | --- | ---: | ---: | ---: |
| 额头 | 2563,1212 | 2757,1026 | 41 | 14.2 | 2.0 |
| 左颊 | 2385,1470 | 2540,1312 | 41 | 16.6 | 0.8 |
| 右颊 | 2665,1460 | 2860,1297 | 41 | 13.5 | 2.9 |
| 鼻尖 | 2520,1517 | 2704,1350 | 27 | 14.6 | 2.5 |
| 下巴 | 2547,1703 | 2732,1560 | 41 | 14.4 | 2.4 |
| 颈部 | 2574,1818 | 2765,1687 | 41 | 15.4 | 3.5 |

- `./vision-lesson.command --build 1` 和 `./vision-lesson.command --device` 均通过 Unity 和 Xcode 构建。模拟器记录 `LESSON_SKIN face=True body=True colorSpace=Linear`。已复查 279 个头部变换、221 项头部蒙皮和 832 项服装绑定。36 份基准文件校验通过。未签名的真机版尚未上机。
- 重建时 Unity 的类型数据库有重复项，已备份并移出 `UnityProject/Library/BuildPlayerData` 下 Editor、Player 两个目录中多余的 TypeDb-All 2.json 和 TypeDb-All 3.json，保留各自的 TypeDb-All.json。

## 之前的进展 · Vision Lesson

用户指定的对照基准是迁移前的 PC 游戏。用 `game/abdata` 内的实际角色包、脚本表和原版组件判断偏差。旧的 HScene 截图仅记录历史状态。

在项目根目录双击 `vision-lesson.command`，约 19 秒后显示问答选项。点头表示 YES，摇头表示 NO。原版 YES 和 NO 表示玩家是否同意角色的猜测。分支结束后点头可重听本段。键盘 Y、N、空格和鼠标左右键是备用输入，是否可用取决于模拟器输入转发。

```bash
./vision-lesson.command              # 机位 1，原剧情相机
./vision-lesson.command 2            # 房间全景
./vision-lesson.command 3            # 平视课本和人物
./vision-lesson.command --nod 3      # 模拟器回放点头
./vision-lesson.command --shake 2    # 模拟器回放摇头
./vision-lesson.command --build 1    # 导出、编译、安装并启动
./vision-lesson.command --device     # 真机 SDK 未签名编译
```

- 独立应用为 `local.vrk.visionlesson`。空房间和旧角色原型保留。入口 `BuildRoomPreview.BuildLesson` 每次生成 `Assets/Scene/VisionLesson.unity`，请在构建脚本和运行时组件中修改逻辑。项目根目录下的 `VisionLesson-Previews` 保存本次模拟器的 3840 × 2160 原图。
- 已接通白天学习问答。编辑器读取 `vk_adv_00_000_01.asset` 的 014 至 018 段、原始日语语音、环境音、椅子声、确认音、`Localization.txt` 简体中文和 animationlookinfo 视线轨道。保留原版 YesNo Root 的 3D 模型和动画、提示气泡贴图，重建世界空间文字层。简体字体为 Noto Sans CJK SC 的 Lesson SC 子集，许可证在 StreamingAssets。字幕移到左侧以免被前倾的角色挡住。
- `LessonGesture` 使用原版 0.2 到 0.4 秒基线、0.01 到 0.2 秒运动窗口、超过 10 度并回正至 5 度内的判定。回放参数向同一个检测器输入角度。014 提问、015 等待、016 同意或 017 不同意、018 回到阅读。当前段在 End_7 后提供重听入口，未加载后续剧情。
- 按 PC 的 `CharReference.HeadParent` 把原头部挂到 `cf_J_Head_s`，保留局部高度 −0.002 米。AssetRipper 导出时 `cf_J_look_R` 和 `A00_J_ponite_I_01` 撞用了同一个编号。仅在生成场景的副本中把 `P_ponite_07[2]`、`P_ponite_010[1]` 和 `A00_J_ponite_I_02.parent` 还原到马尾骨。头部网格、面部贴图和原材质文件均保留。
- `LessonAppearance` 仅给实例应用透明度兼容处理。恢复刘海的原始裁切参数、发丝混合、原始绘制顺序、睫毛颜色和透明度、眼睛高光与阴影，按日常初始值关闭泪痕和额外脸红。保留原眼神和眨眼脚本。恢复 5 段原表情与口型的 249 项形态绑定、10 段书本动画的骨骼路径，保存到 `Assets/VisionLessonFaces`、`Assets/VisionLessonBooks`。没有改动原剪辑。角色穿 PC 原包的 10 号长袖长裤家居服。默认制服裙的布料物理尚未接入。
- PC 对照检查可在装有 UnityPy 1.25.4 的 Python 3.10 环境执行 `python3 tools/verify_lesson.py "$PWD"`。脚本先报告导出源中存在的错误，再直接比较保存后的场景与 PC 包。最终 279 个头部节点的局部变换和父级、221 项头部蒙皮绑定、832 项服装绑定全部匹配。另对旧原型、头部预制件和脸部材质等 36 份基准文件做了 SHA-256 核对，内容未变。
- Unity 与 Xcode 工程分别位于 `UnityProject` 和其中的 `Builds/VisionLesson`、`Builds/VisionLesson-Device`，构建日志在 `UnityProject/Logs/VisionLesson`。模拟器、未签名真机版均编译通过。模拟器已验证两组姿态回放都进入对应分支和 018。尚未在实体头显验证实时头动、立体深度和帧率。模拟器会回退解压 ASTC。对照的是 PC 源数据，没有在本机并排运行 Windows 程序。Unity 6 的光照和透明度兼容着色器仍可能导致画面差异。

## 0. 之前的空房间预览 · Vision Room

桌面项目根目录新增 `vision-room.command`。双击启动模拟器房间预览，默认视角为全景。预览应用 `local.vrk.visionroom` 与原型 `com.oculus.UnitySample` 可以共存。本轮没有改动原场景、角色、脸部材质、脸部透明层或原型播放脚本。此次仅运行房间与相机，未验证角色画面。

三个视角的 4K 原图保存在项目根目录的 `VisionRoom-Previews/`。在项目根目录运行以下命令即可复测。

```bash
./vision-room.command 1           # 窗边全景
./vision-room.command 2           # 书桌和书架
./vision-room.command 3           # 入口和衣帽架
./vision-room.command --build 1   # 重新导出、编译、安装并启动模拟器版
./vision-room.command --device    # 编译未签名的 visionOS 真机版
```

- 验证场景为 `UnityProject/Assets/Scene/VisionRoom.unity`。由 `BuildRoomPreview.Build` 生成，每次重建会覆盖此场景。机位定义在 `BuildRoomPreview.cs` 与 `VisionRoomOrigin.cs` 中。机位是验证用的，未接入原版剧情相机控制器。
- `VR_Sonyu.unity` 没有内置相机或灯光。旧工程由 `Manager/Scene.cs` 动态创建相机和灯光，由 `VK_SceneBase.cs` 加载地图。验证版保留 `Map00.prefab` 自带的根位置 (0.09, 0, 0.3)，从 `VRKanojo_CameraRig` 读取 `CenterEyeAnchor` 参数，从 `MainCameraLights` 复制前后两盏灯。XR 使用中心眼 TrackedPoseDriver，首帧按选定机位对齐。模拟器已验证三个启动机位，真实头动和物理空间对齐仍需实机检查。
- 旧场景的 DXT5 文件仍缺失，但 `Assets/Bundles/assetbundle/prefabs/lightmap/00/Map00_LightMapData.asset` 中另有 13 张可用 PNG 和反射立方体贴图。`VisionRoomLighting` 调用原有 `Change()` 和 `Resetup()`，恢复 98 处图集绑定。49 个网格使用 UV2，其余 49 个使用主 UV。运行时给房间实例单独创建兼容材质，用 `VisionRoom.shader` 解码 RGBM、处理窗纱和树叶透明度，用 `VisionDust.shader` 修复灰尘黑方块。导出的旧着色器是简化版本，兼容材质的亮度、反射等尚未与原版逐像素校准。
- `BuildVisionOS.Export` 支持 `VRK_SDK=simulator` 和 `VRK_SDK=device`，默认模拟器。自动校验并修补 Xcode 的 buildstate 软链接，构建后还原项目的 SDK、产品名称、应用 ID 和脚本后端设置。仅房间版在打包前排除导出目录中约 629 MiB 的旧 abdata 副本，原始 `Assets/StreamingAssets/abdata` 保留。
- 移出 `Library/BuildPlayerData/{Editor,Player}` 中各一份重复的 `TypeDb-All 2.json` 缓存。两个旧版预编译直方图资源及 meta 归档在 `Assets/LegacyCompute`。`Assets/Resources/shaders/EyeHistogram.compute` 用原有的 KEyeHistogram 接口重新实现，已通过 Metal 编译。预览未开启自动曝光，曝光效果仍需单独验证。仅供编辑器使用的 XRSimulationSettings 从 visionOS 构建的预加载列表中排除，修复了启动时的两条 missing script 警告。
- 两个目标平台的 Unity 构建均 `Succeeded errors=0`、Xcode 均 `BUILD SUCCEEDED`。模拟器日志出现 `ROOM_LIGHTING dust=1 maps=13 baked=98 materials=77` 和 `ROOM_XR view=1/2/3`，无异常或脚本缺失提示。模拟器仍会提示 ASTC 纹理在加载时回退解压。使用 Xcode 27.3 和 SDK 27.3，已启动的模拟器运行时为 visionOS 27.0。
- Xcode 工程为 `UnityProject/Builds/VisionRoom` 和 `UnityProject/Builds/VisionRoom-Device`。脚本的编译产物位于 `UnityProject/Library/VisionRoom-<sdk>/Build/Products/Debug-<sdk>/VisionRoom.app`，sdk 取 xrsimulator 或 xros。构建和应用日志保存在 `UnityProject/Logs/VisionRoom`。真机版只验证了未签名编译，尚未安装。
- 下一步优先用同一房间组件验证旧场景的 UI 和相机锚点，保留当前房间预览和原型作为独立对照。没有接入原场景的交互流程。继续保持脸部资源不变。

## 0.1 之前已验证的角色原型

已经用 **Unity Pro + visionOS Build Support** 构建出可在 **Apple Vision Pro 模拟器**运行的 H 场景原型：

- 角色：原版 `p_cf_body_00` + `p_cf_head_bone`，当前**脸是对的**（用户已确认）
- 场景：原版 `Map00` 房间
- 动作：原版 H 动画循环 `SLoop1_00 → SLoop1Fast_00 → SLoop1Fast_01 → OrgasmF_IN_00 → Orgasm_OUT_00 → SLoop2_00`
- 渲染：模拟器可运行，无 Exception；最新截图 `hscene-preview.jpg` / `hscene-face-hd.jpg`
- **还没做的**：原版 `VR_Sonyu` 场景的完整相机/UI/灯光/服装/交互流程；真机安装（设备未连接）

> **重要：用户最在意女主角的脸。当前这版脸已经确认“对了”，接手后不要修改脸部模型、贴图、材质或透明层逻辑，除非是为了修复明显回归。**

## 1. 目录与关键路径

工作根目录：

```text
~/Desktop/VRKanojo-VisionPro/
├── PROGRESS.md                    ← 本文件
├── vision-room.command            ← 独立房间启动与构建脚本
├── VisionRoom-Previews/           ← 三个机位的 3840×2160 模拟器截图
├── hscene-preview.jpg             ← 最新全图预览（模拟器）
├── hscene-face-hd.jpg             ← 最新脸部特写预览
├── game/                          ← 解包的成人版游戏（VR Kanojo v1.07, BetterRepack R1）
├── download/                      ← 原始 7z BetterRepack R1
├── extracted-unity/               ← AssetRipper 导出：Unity 5.4.5p1 主工程（30 个原场景）
├── extracted-h/                   ← AssetRipper 导出：h 动画（592MB）
├── extracted-abdata/              ← AssetRipper 导出：abdata（1.4G+，角色/动画/地图/材质）
└── UnityProject/                  ← Unity 6000.0.0f1 工程（当前实际工作工程）
    ├── Assets/
    │   ├── Scene/VisionRoom.unity ← 独立房间验证场景
    │   ├── Scene/HScene.unity     ← 当前可运行原型场景
    │   ├── Scene/VR_Sonyu.unity   ← 原版 H 场景（有原对象/脚本，但缺角色加载）
    │   ├── Bundles/               ← 从 extracted-abdata 导入的资源（角色/动画/地图/材质/贴图）
    │   ├── StreamingAssets/abdata/ ← 原版 abdata（629MB，Unity 5.4 bundles，Unity 6 无法加载）
    │   ├── Scripts/Assembly-CSharp/HScenePlayer.cs
    │   ├── Editor/BuildVisionOS.cs
    │   ├── Editor/BuildHScene.cs
    │   ├── Editor/FixVisionOSTextures.cs
    │   ├── Editor/ConfigureVisionOS.cs
    │   └── Resources/Shaders/VRKFaceAlpha.shader
    ├── Packages/manifest.json     ← com.unity.xr.visionos: 2.0.0-pre.11
    └── Builds/VRKanojoVisionPro/  ← Unity 生成的 Xcode 工程 + Il2CppOutputProject
```

## 2. 环境/许可

- Unity：`/Applications/Unity/Hub/Editor/6000.0.0f1/Unity.app`
- Unity 版本：`6000.0.0f1`（arm64），已装 `visionOS Build Support`
- Unity CLI：`~/.unity/bin/unity`
- 请使用本机已授权的 Unity 账号。
- 如果 license/auth 状态丢失：

```bash
~/.unity/bin/unity auth status
~/.unity/bin/unity license
# 如需要重新激活（同账号已登录时）：
~/.unity/bin/unity license activate --no-banner
```

- Xcode：Xcode 27.3，visionOS SDK 27.3 / Simulator runtime 27.0
- 模拟器设备：`Apple Vision Pro`
- 上次角色原型的模拟器构建：`/tmp/DD_VRK4/Build/Products/Debug-xrsimulator/VRKanojoVisionPro.app`（安装后已退出模拟器 app；重新启动用 4.4 节命令）
- 本次预览应用 `Vision Room` 使用独立 ID，不会替换上次的已安装原型。
- **Vision Pro 真机尚未连接**。当前可用的 Vision Pro 设备为模拟器。

## 3. 当前原型 HScene 的实现

### 3.1 创建场景

`Assets/Editor/BuildHScene.cs` 的 `BuildHScene.CreateScene()` 会新建 `Assets/Scene/HScene.unity`：

- 实例化 ` Assets/Bundles/assetbundle/prefabs/chara/female/cf_base/p_cf_body_00.prefab`
- 找到身体骨骼 `cf_J_Head`，把 `p_cf_head_bone.prefab` 挂到它下面，localPosition/rotation = 0，localScale = 1
- 实例化 `Assets/Bundles/assetbundle/prefabs/map/00/Map00.prefab`
- 角色 rotation = `(0, 180, 0)`，面向固定相机
- 新建 `Main Camera`（位置 `(0, 1.2, -2.0)`，看向 `(0, 0.9, 0)`）
- 新建 Directional Light（intensity 1.2）
- 给角色根挂 `HScenePlayer`，设置 `target=角色根`，设置 `clips` 列表

运行：

```bash
UNITY='/Applications/Unity/Hub/Editor/6000.0.0f1/Unity.app/Contents/MacOS/Unity'
PROJECT="$HOME/Desktop/VRKanojo-VisionPro/UnityProject"
"$UNITY" -batchmode -nographics -quit -projectPath "$PROJECT" \
  -buildTarget visionOS -executeMethod BuildHScene.CreateScene \
  -logFile /tmp/unity_create_hscene.log
```

### 3.2 动画播放

`Assets/Scripts/Assembly-CSharp/HScenePlayer.cs`：

- 关闭目标身上的所有 `Animator`（避免覆盖 sample 结果）
- 所有 `SkinnedMeshRenderer.updateWhenOffscreen = true`
- 用 `AnimationClip.SampleAnimation(target, t)` 手动采样（不依赖运行时 AnimatorController）
- 当前 clips 顺序：`SLoop1_00`、`SLoop1Fast_00`、`SLoop1Fast_01`、`OrgasmF_IN_00`、`Orgasm_OUT_00`、`SLoop2_00`
- 已重新跑 Unity + Xcode 构建并安装到模拟器；`hscene_final.png` 为带序列的最终模拟器截图。
- 相关后台常驻进程（AssetRipper headless、`simctl launch --console-pty`）已停止；若要再用 AssetRipper，需手动重启。

### 3.3 脸部（非常关键）

当前脸是对的，用户确认过。**不要随便改。**

- 头部原始材质全部保留在 `Assets/Bundles/assetbundle/materials/chara_00/face/`
  - `sakura_m_face.mat`（P_face 基础皮肤/五官）
  - `sakura_m_face_mayuge.mat`（眉毛）
  - `sakura_m_face_matuge_00/01.mat`（睫毛）
  - `sakura_m_face_hohoaka.mat`（脸红 overlay）
  - `sakura_m_face_namida_tare.mat`（泪痕 overlay）
  - `sakura_m_face_eye.mat`、`sakura_m_face_eye_hi.mat`、`sakura_m_face_eye_shadow.mat` 等
- 原版脸部问题是：这些 overlay/透明材质在 Unity 6/visionOS 下渲染成不透明，出现黑粗眉/红块。
- 当前解决方式：`Assets/Resources/Shaders/VRKFaceAlpha.shader`（`VRK/FaceAlpha`，Unlit Alpha Blend）
  + `HScenePlayer.Start()` 中按材质名匹配 `mayuge/matuge/hohoaka/namida/eye_hi/eye_shadow` 替换 shader。
- `BuildHScene.cs` 目前**没有**覆盖 `P_face` 的材质数组；不要重新加回“把 P_face 所有子材质换成 skin”的临时做法，否则会改脸。
- 头部 prefab 的 duplicate ID 修复：`p_cf_body_00.prefab` 和 `p_cf_head_bone.prefab` 原来都有重复 `&495478`，已手工改成第二个为 `&495480` 并更新了 component/parent 引用，否则 Unity 会把 prefab 标成 `BrokenPrefabAsset`、无法加载。

### 3.4 旧 `VR_Sonyu` 场景为什么没直接用

- 原 `Assets/Scene/VR_Sonyu.unity` 的 `chaFemale` 是 `{fileID: 0}`，角色/房间/动画是运行时由 `BaseLoader`/`AssetBundleManager` 从 `abdata` 加载的。
- `game/abdata` 是 Unity 5.4 打的 AssetBundle；Unity 6 加载报 `The AssetBundle ... can't be loaded because it was not built with the right version or build target`。
- 曾把 `game/abdata` 复制到 `Assets/StreamingAssets/abdata`，并把 `BaseLoader` 路径改成 `Application.streamingAssetsPath + "/abdata/"`，但 bundle 仍不能加载。
- 因此先做了 `HScene` 原型（素材全是原版，但相机/灯光/服装/UI/交互是临时搭的）。
- **用户明确要求“按原版来，别改她的脸”**：后续工作是用原版资源还原 `VR_Sonyu` 场景/UI/相机/灯光/H 动作，而非继续扩展临时 HScene 的随意样式。

## 4. 原型构建与模拟器运行流程

本节保留旧原型的构建记录。独立房间版使用第 0 节命令。

### 4.1 构建 Unity visionOS 工程

```bash
UNITY='/Applications/Unity/Hub/Editor/6000.0.0f1/Unity.app/Contents/MacOS/Unity'
PROJECT="$HOME/Desktop/VRKanojo-VisionPro/UnityProject"
VRK_SCENE='Assets/Scene/HScene.unity' "$UNITY" -batchmode -nographics -quit \
  -projectPath "$PROJECT" -buildTarget visionOS \
  -executeMethod BuildVisionOS.Build -logFile /tmp/unity_build_hscene.log
```

说明：

- `BuildVisionOS.Build()` 默认用模拟器 SDK。真机目标可设 `VRK_SDK=device`，输出目录名会增加 `-Device`。
- 默认 `VRK_SCENE` 未设置时会构建 `Assets/Scene/VR_Sonyu.unity`；原型用 `HScene.unity`，改场景时注意。
- 检查 `BUILD_RESULT=Succeeded errors=0` 和 `VISIONOS_BUILDSTATE`。以前的 4 个错误来自重复缓存及旧 Compute Shader，本轮已处理。

### 4.2 Xcode 工程补丁（构建脚本已自动处理）

Unity 生成的 `Unity-VisionOS.xcodeproj/project.pbxproj` 中 `GameAssembly` build phase 用了：

```sh
ln -sF "$PROJECT_DIR/Il2CppOutputProject" "$CONFIGURATION_TEMP_DIR/artifacts/arm64/buildstate"
ln -sF "$PROJECT_DIR/Libraries" "$CONFIGURATION_TEMP_DIR/artifacts/arm64/buildstate"
```

在 macOS 27 / Xcode 27 下这会把 `buildstate` 变成指向 `Libraries` 的链接，导致找不到 `Il2CppOutputProject/IL2CPP/build/deploy_arm64`。`BuildVisionOS.FixBuildState` 现已自动处理。以下是历史手工补丁，供排查时对照。

```python
from os.path import expanduser
p = expanduser('~/Desktop/VRKanojo-VisionPro/UnityProject/Builds/VRKanojoVisionPro/Unity-VisionOS.xcodeproj/project.pbxproj')
s = open(p).read()
old = 'ln -sF \\"$PROJECT_DIR/Il2CppOutputProject\\" \\"$CONFIGURATION_TEMP_DIR/artifacts/arm64/buildstate\\"\\nln -sF \\"$PROJECT_DIR/Libraries\\" \\"$CONFIGURATION_TEMP_DIR/artifacts/arm64/buildstate\\"'
new = 'ln -sfn \\"$PROJECT_DIR/Il2CppOutputProject\\" \\"$CONFIGURATION_TEMP_DIR/artifacts/arm64/buildstate/Il2CppOutputProject\\"\\nln -sfn \\"$PROJECT_DIR/Libraries\\" \\"$CONFIGURATION_TEMP_DIR/artifacts/arm64/buildstate/Libraries\\"'
s = s.replace(old, new)
open(p, 'w').write(s)
```

另外：

- 若 Xcode 链接报 `424 duplicate symbols _g_typeDefinitionSize...`：删除
  `UnityProject/Builds/VRKanojoVisionPro/Il2CppOutputProject`，重新跑一次 Unity Build，再跑 Xcode build（清理 IL2CPP 输出可解）。
- `Il2CppOutputProject/IL2CPP/build/` 里通常有 `deploy_x86_64`；之前建过 `deploy_arm64 -> deploy_x86_64` 符号链接（若缺失可补；Rosetta 可用）。
- 删除 DerivedData 里的 `artifacts/arm64/buildstate` 后再 build。

### 4.3 Xcode 模拟器构建

```bash
cd "$HOME/Desktop/VRKanojo-VisionPro/UnityProject/Builds/VRKanojoVisionPro"
rm -rf /tmp/DD_VRK4
xcodebuild -project Unity-VisionOS.xcodeproj -scheme Unity-VisionOS \
  -configuration Debug -sdk xrsimulator \
  -destination 'platform=visionOS Simulator,name=Apple Vision Pro' \
  -derivedDataPath /tmp/DD_VRK4 CODE_SIGNING_ALLOWED=NO build \
  > /tmp/xcode_build.log 2>&1
grep -E 'BUILD SUCCEEDED|BUILD FAILED|error:|duplicate symbol' /tmp/xcode_build.log | tail
```

### 4.4 安装/启动模拟器

```bash
SIM="${VRK_SIM:-booted}"
APP='/tmp/DD_VRK4/Build/Products/Debug-xrsimulator/VRKanojoVisionPro.app'
xcrun simctl boot "$SIM" 2>/dev/null || true
xcrun simctl terminate "$SIM" com.oculus.UnitySample 2>/dev/null || true
xcrun simctl install "$SIM" "$APP"
xcrun simctl launch --console-pty "$SIM" com.oculus.UnitySample
```

- 当前 Bundle ID 仍是 `com.oculus.UnitySample`（从旧工程继承）。
- 截图：
  ```bash
  xcrun simctl io "$SIM" screenshot /tmp/hscene_sim.png
  ```
- 用户确认当前脸部正确的截图来源是 `/tmp/hscene_sim8.png`（已复制为 `hscene-preview.jpg` / `hscene-face-hd.jpg`）。

## 5. 已做过的工程修复（别踩回去）

### 5.1 编译修复

- 删除了 `Assets/Plugins/Assembly-CSharp-firstpass/UniRx`、`RootMotion/Demos`、`Assembly-UnityScript-firstpass`、`Assets/Scripts/Assembly-UnityScript`、`MonoBehaviourMessage.cs`、`SimpleActivatorMenu.cs`、`ForcedReset.cs` 等不兼容/未使用脚本。
- 旧 `UnityEngine.VR` → `UnityEngine.XR`；`VRNode` → `XRNode`；`VRDevice` → `XRDevice`；`PhysicMaterial` → `PhysicsMaterial`。
- `XRDevice.isPresent` → `XRSettings.isDeviceActive`；`VRSettings` → `XRSettings`；`XRDevice.model` → `XRSettings.loadedDeviceName`；`XRSettings.renderScale` → `XRSettings.eyeTextureResolutionScale`。
- `Application.CaptureScreenshot` → `ScreenCapture.CaptureScreenshot`；`Application.isWebPlayer` → `false`；`Graphics.DrawProcedural` → `Graphics.DrawProceduralNow`。
- `LightmapData.lightmapNear/Far` → `lightmapDir/Color`；`AnimatorUpdateMode.AnimatePhysics` → `Fixed`。
- 建了 `Assets/Scripts/Assembly-CSharp/LegacyGUITypes.cs`（`LegacyGUIText` / `LegacyGUITexture` / `LegacyGUILayer`）兼容旧 `GUIText`/`GUITexture` 引用；`I2/Loc/Localize.cs`、`TextFader.cs`、`SteamVR_Stats.cs` 等替换类型名。
- `InputFieldProxy`/`IInputFieldProxy` 的 `onEndEdit` 改为 `InputField.EndEditEvent`；`ListViewBase` 的 `x--` 改 `x - 1`；`BloomComponent.SetVector` 参数修正；`ParticlePlayground` 补 `thisSnapshotTransition` else 分支。
- `Assets/Editor/AssetRipperPatches/AudioMixerPostprocessor.cs` 中 `Debug.LogFormat` 改 `Debug.Log(string.Format(...))`。
- 若重新从 `extracted-unity` 复制项目，需要重新做以上修复（项目当前版已改好）。

### 5.2 visionOS 纹理/光照问题

- visionOS 不支持 DXT5/BC3；`FixVisionOSTextures.Apply()` 会把所有 `Texture2D` 的 visionOS 平台 override 设为 `ASTC_4x4`。
  - 已运行过；`Assets/Bundles` 导入后再次运行过（共 1114 个）。
  - 路径：`Assets/Editor/FixVisionOSTextures.cs`
  - 命令：
    ```bash
    "$UNITY" -batchmode -nographics -quit -projectPath "$PROJECT" \
      -buildTarget visionOS -executeMethod FixVisionOSTextures.Apply \
      -logFile /tmp/unity_fix_textures.log
    ```
- 旧 `VR_Sonyu` / `Title` 场景中的 `.texture2D` 烘焙光照文件是 DXT5，已全部删除（17 个），否则 build 报 `DXT5 texture format is not supported on visionOS`。
  - 原场景的这些引用已失效。Map00 可复用从其他资源导出的 PNG 光照贴图，已在第 0 节的独立房间版验证。
- 场景构建报错 `TileableTexture ... DXT5` 就是上述问题；已解决。

### 5.3 prefab 导入损坏

- `p_cf_body_00.prefab` / `p_cf_head_bone.prefab` 有重复 fileID `495478`，手工修复（第二个改 `495480`，更新 GameObject/Transform 引用）。
- 其他 prefab 若 `AssetDatabase.LoadAssetAtPath` 返回 null，先检查是否有重复 `--- !u!... &ID`，Unity 会标记 `BrokenPrefabAsset`。
- 旧 `Assets/Bundles` 与主 `Assets/Scripts` 的 GUID 冲突已通过复制时排除 `Scripts/Plugins/Editor` 避免。

## 6. 用户偏好/约束（必须遵守）

- 用户中文交流；回复要简洁中文。
- **女主角的脸不能改**：当前这版用户确认“脸对了”。不要更换五官模型/脸部贴图/脸部材质，也不要用临时统一皮肤材质覆盖 `P_face`。
- 用户要的是**原版 `VR_Sonyu` 的样子**，不是随意新建的 HScene 重制版；当前 HScene 只是可运行原型/兜底。
- 用户对“像不像原版”很敏感；改动场景后最好给清晰大图（原图 3840×2160），并说明哪些是原版资源、哪些仍是临时搭建。
- 真机安装需要 Vision Pro 连接 + Developer Mode + Xcode 签名；当前没有真机连接。

## 7. 接下来建议（按优先级）

### 第一步（已完成）保留已安装的原型

已核验模拟器内原型的 `Data/level0` 与上次 Xcode 构建、Unity 导出的 SHA-256 一致。以下为之前的重建记录，本次没有重新安装原型。
1. 重新运行 `BuildHScene.CreateScene`（已包含 clips 序列）— 实际上 11:15 前刚跑过，`HScene.unity` 已是新序列。
2. 跑 Unity BuildVisionOS（`VRK_SCENE=HScene.unity`）。
3. 确认第 4.2 节自动补丁已生效，再按第 4.3 节 xcodebuild（如 duplicate symbols，删 `Il2CppOutputProject` 重跑 Unity Build）。
4. 按 4.4 安装/启动；截图给用户看，确认脸仍是正确的（应无变化）。

### 第二步：还原原版 `VR_Sonyu` 场景（用户核心目标）
不要改脸。建议顺序：

1. 以 `Assets/Scene/VR_Sonyu.unity` 为参考，检查它的 HUD/UI 对象（`HeartMark`、`HFinishIcon`、`CommandRect`、`FeelRect`、`toggleHCommand`、`VR_Sonyu` 等）和 `VK_H_Houshi_Sonyu.cs` 逻辑。
2. 原 `chaFemale` 是运行时从 `abdata` bundle 加载；现在改成用 `Assets/Bundles` 里的原始 prefab/动画。可考虑：
   - 保留原 `VR_Sonyu` 场景的相机/灯光/UI/服装/Script 对象；
   - 在场景初始化脚本里把 `p_cf_body_00` + `p_cf_head_bone` 实例化并赋给原脚本的 `chaFemale` 引用（注意脚本字段名/序列化字段）；
   - 替换 `BaseLoader`/`AssetBundleManager` 的旧 bundle 加载为直接从 `Assets/Bundles/AnimationClip` 采样/加载（参考 `HScenePlayer` 做法）。
3. 原版服装/发型：`p_cf_body_00` 当前是裸体；原版 H 场景画面有服装/发型，需要找 `cf_base` 之外的服装 prefab 或 `p_cf_body_mnpb` 等，但不要动头部/脸部。
4. 原版相机/灯光：原场景 H 相机是 VR 第一人称；先保证固定相机的预览和原版构图相近，再考虑 visionOS 头部追踪（`Main Camera` 由 XR 驱动）。
5. 对照原版截图（之前从 adult-vr072 / virtual-sex-life 下载过游戏内截图，可重下）逐项核对脸部、头发、房间、UI。

### 第三步：真机安装
1. Vision Pro 与 Mac 同 Wi-Fi 或 USB-C；Vision Pro：设置 → 隐私与安全 → 开发者模式，重启。
2. `xcrun devicectl list devices` 确认设备出现。
3. 使用 `VRK_SDK=device` 构建。独立房间版可以直接运行 `./vision-room.command --device`。
4. Xcode 打开真机目录中的工程（原型为 `Builds/VRKanojoVisionPro-Device/Unity-VisionOS.xcodeproj`，房间版为 `Builds/VisionRoom-Device/Unity-VisionOS.xcodeproj`），在 Xcode Settings → Accounts 登录 Apple ID；给 `Unity-VisionOS` 和 `UnityFramework` target 选 Team，开自动签名；Bundle ID 建议改成自己的唯一 ID（当前 `com.oculus.UnitySample` 是旧值）。
5. Xcode 选真机 ⌘R；或 `xcrun devicectl device install app --device <UDID> <签名后的 .app>`。
6. 免费个人 Apple ID 可自签但 7 天过期；付费账号 1 年。

## 8. 常用诊断命令

```bash
# Unity 状态
~/.unity/bin/unity auth status
~/.unity/bin/unity license
~/.unity/bin/unity editors --json

# 模拟器设备/应用
xcrun simctl list devices | grep -A2 -i visionOS
xcrun simctl listapps "${VRK_SIM:-booted}" | grep -A3 com.oculus.UnitySample
xcrun simctl io "${VRK_SIM:-booted}" screenshot /tmp/shot.png

# Unity 构建日志
tail -30 /tmp/unity_build_hscene*.log
grep -E 'BUILD_RESULT|STEPMSG|error CS|Failed to write' /tmp/unity_build_hscene*.log

# Xcode 构建日志
grep -E 'BUILD SUCCEEDED|BUILD FAILED|error:|duplicate symbol' /tmp/xcode_build*.log

# 重要路径状态
ls -lh "$HOME/Desktop/VRKanojo-VisionPro/UnityProject/Assets/Scene/HScene.unity"
ls -lh "$HOME/Desktop/VRKanojo-VisionPro/UnityProject/Builds/VRKanojoVisionPro/Unity-VisionOS.xcodeproj"
```

## 9. 已知未解决/风险

- 真机未连接。已编译未签名的独立房间真机版，未验证安装、启动或头部追踪。
- 原 `VR_Sonyu` 场景的运行时 AssetBundle 加载链在 Unity 6 下不可用；必须用解出的原始资源重建加载/脚本引用。
- Map00 的 13 张烘焙光照图已在独立房间接回，旧场景本身的 DXT5 引用仍未恢复。
- `BuildHScene` 的固定相机/灯光是临时预览用，不是原版 `VR_Sonyu` 的 VR 相机/灯光。
- 当前 `HScene` 是裸体身体；原版 H 场景的服装/发型/男性/UI 尚未接回。
- 代码里有一处 `Sprites/...`/`VRK/FaceAlpha` 透明层只针对脸；不要改脸部 shader 列表。
- 若 Unity Editor 因崩溃/缓存报 license 或编译器错误，先检查 `unity license`、`~/.unity/bin/unity auth status`；Pro license 已在 2026-12-27 激活。
- 若再次出现 TypeDB 重复注册，先检查 `Library/BuildPlayerData` 是否又有同名带数字的缓存副本。保留正常文件并备份重复项。
