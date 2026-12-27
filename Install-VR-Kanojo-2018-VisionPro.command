#!/bin/zsh
# Sign and install this project's 30-scene Unity export on one paired headset.
set -euo pipefail
case "${1:-}" in
    --check|"") ;;
    --help|-h)
        echo "不带参数时签名并安装。--check 只核对导出工程和已配对的实体头显。"
        exit 0 ;;
    *) echo "只接受 --check 或 --help。"; exit 2 ;;
esac
[[ $# -le 1 ]] || { echo "参数过多。"; exit 2; }
root="${0:A:h}"
if [[ ! -d "$root/UnityProject" ]]; then
    root="$HOME/Desktop/VRKanojo-VisionPro"
fi
cd "$root/UnityProject"
product=VRKanojo2018VisionPro
display="VR Kanojo 2018 VisionPro"
bundle=local.vrk.visionlesson
exported="$PWD/Builds/${product}-Device"
project="$exported/Unity-VisionOS.xcodeproj"
logs="$PWD/Logs/$product"
derived="$PWD/Library/${product}-Physical"
app="$derived/Build/Products/Debug-xros/$product.app"
if [[ ! -f "$project/project.pbxproj" ]]; then
    echo "未找到 $display 真机工程，请先在项目目录运行 ./\"$display.command\" --device。"
    exit 2
fi

# The old preview and the full scene export use the same application ID.
# Verify the Windows scene order and payload, both before signing and before installation.
verify_windows_export() {
    python3 -B - "$1" "$exported" "$display" "$bundle" <<'PYTHON'
import filecmp
import pathlib
import plistlib
import re
import sys

target, source = map(pathlib.Path, sys.argv[1:3])
display, bundle = sys.argv[3:5]
expected = (
    "Init","Init2","CheckHMD","SetHMD","Logo2","Logo","Attention","Title","VK_Adv","Exit",
    "Interactive","DressRoom","TrueLesson","Route","InteractiveRoute","VR_Houshi","VR_Sonyu",
    "kiss","aibu","aibu 3rd","MainTutorial","Ending","beforeAibu","beforeHoushi","beforeSonyu",
    "beforeKiss","PhotoRoom","CharaViewer","VK_Adv_Bathroom","BathRoom",
)
def stop(message):
    sys.exit(f"{message}。为防止误装，已停止。")

try:
    info = plistlib.loads((target/"Info.plist").read_bytes())
    name = info.get("CFBundleDisplayName", "")
    if name != display and not (target == source and name.startswith(("$(", "${"))):
        stop(f"应用显示名不匹配，预期 {display}，读到 {name}")
    if target != source:
        if info.get("CFBundleIdentifier") != bundle or info.get("DTPlatformName") != "xros":
            stop("包标识或目标平台与头显版本不匹配")
    data = target/"Data"
    levels = {p.name for p in data.iterdir() if re.fullmatch(r"level[0-9]+", p.name)}
    if levels != {f"level{i}" for i in range(len(expected))}:
        stop(f"预期 30 个场景文件 level0 至 level29，读到 {len(levels)} 个")
    manager = (data/"globalgamemanagers").read_bytes()
    scenes = [v.decode("ascii") for v in re.findall(
        rb"Assets/Windows(?:Scenes|Player)/([A-Za-z0-9_ ]+)\.unity", manager)]
    if tuple(scenes) != expected:
        stop("构建中的场景名称、顺序或路径与 Windows 版本不符")
    for relative in ("globalgamemanagers", "Managed/Metadata/global-metadata.dat", *sorted(levels)):
        path = data/relative
        if not path.is_file() or not path.stat().st_size:
            stop(f"{relative} 缺失或为空")
        if target != source and not filecmp.cmp(path, source/"Data"/relative, shallow=False):
            stop(f"{relative} 与当前导出工程不同")
except (OSError, ValueError, plistlib.InvalidFileException) as error:
    stop(f"无法读取 {target.name} 的构建数据，{error}")
print(f"已核对 {target.name} 的 30 个场景文件及其顺序。")
PYTHON
}

verify_windows_export "$exported"

echo "正在检查实体 Vision Pro 的配对状态…"
device=$(xcrun devicectl list devices --timeout 20 --quiet --json-output - | python3 -B -c '
import json, sys
devices = []
for item in json.load(sys.stdin)["result"]["devices"]:
    p = item.get("properties", {})
    h = p.get("hardware", item.get("hardwareProperties", {}))
    c = p.get("connection", item.get("connectionProperties", {}))
    if h.get("fidelity", h.get("reality")) != "physical":
        continue
    if h.get("platform") != "visionOS" and h.get("deviceType") != "realityDevice":
        continue
    if c.get("pairingState") == "paired" and c.get("state", c.get("tunnelState")) in ("connected", "available", "connecting"):
        devices.append((h["udid"], p.get("state", item.get("deviceProperties", {}))))
if not devices:
    sys.exit("未找到在线且已配对的实体 Vision Pro。请在同一 Wi-Fi 下打开头显的「设置 → 通用 → 远程设备」，在 Mac 的 Device Hub 配对。")
if len(devices) > 1:
    sys.exit("检测到多台在线头显。请只保留目标头显连接后再运行。")
udid, status = devices[0]
if str(status.get("developerModeStatus", "")).lower() == "disabled":
    sys.exit("请在头显「设置 → 隐私与安全性 → 开发者模式」启用开发者模式，重启并确认后再运行。")
print("目标设备为", status.get("name", "Apple Vision Pro"), file=sys.stderr)
print(udid)
')
if [[ "${1:-}" == --check ]]; then
    echo "已检测到目标设备。"
    exit 0
fi

# Select the only local personal team. Never default to a company account.
team=$(python3 -B -c '
import pathlib, plistlib, sys
prefs = plistlib.loads((pathlib.Path.home()/"Library/Preferences/com.apple.dt.Xcode.plist").read_bytes())
teams = {t["teamID"] for name,accounts in prefs.items()
         if "provisioningteam" in name.lower() and isinstance(accounts, dict)
         for group in accounts.values() if isinstance(group, list)
         for t in group if isinstance(t, dict) and t.get("teamID")
         and t.get("isFreeProvisioningTeam") and t.get("teamType")=="Personal Team"}
if len(teams)!=1:
    sys.exit("Xcode 没有唯一的个人团队，请先确认 Xcode 账号。")
print(teams.pop())
')
mkdir -p "$logs"
echo "正在使用 Xcode 个人团队为 $display 签名。首次构建可能需要几分钟。"
xcodebuild -project "$project" -scheme Unity-VisionOS -configuration Debug -sdk xros \
    -destination "platform=visionOS,id=$device" -destination-timeout 60 \
    -derivedDataPath "$derived" -allowProvisioningUpdates -allowProvisioningDeviceRegistration \
    CODE_SIGN_STYLE=Automatic "DEVELOPMENT_TEAM=$team" CODE_SIGN_IDENTITY="Apple Development" \
    build > "$logs/install-build.log" 2>&1 || {
        grep -E 'error:|BUILD FAILED|[Ee]rror [Dd]omain' "$logs/install-build.log" | tail -10 || true
        echo "签名或构建未完成，详见 $logs/install-build.log"
        exit 3
    }
# Desktop sync can attach FinderInfo to signed bundles after the build.
# Validate and install a metadata-free copy in this case, leaving the original alone.
if xattr -p com.apple.FinderInfo "$app" >/dev/null 2>&1 ||
   xattr -p com.apple.FinderInfo "$app/Frameworks/UnityFramework.framework" >/dev/null 2>&1; then
    transfer=$(mktemp -d /private/tmp/vrk-vision-install.XXXXXXXX)
    trap 'rm -rf -- "${transfer:?}"' EXIT
    ditto --norsrc --noextattr --noacl "$app" "$transfer/$product.app"
    app="$transfer/$product.app"
fi
verify_windows_export "$app"
codesign --verify --deep --strict "$app"
security cms -D -i "$app/embedded.mobileprovision" | python3 -B -c '
import sys, plistlib
profile = plistlib.loads(sys.stdin.buffer.read())
if sys.argv[1] not in profile.get("ProvisionedDevices", []) or sys.argv[2] not in profile.get("TeamIdentifier", []):
    sys.exit("签名配置与目标设备或个人团队不匹配，已停止安装。")
print("签名有效期至", profile["ExpirationDate"].date())
' "$device" "$team"
echo "正在安装 $display，请保持头显解锁并连接 Wi-Fi。"
xcrun devicectl device install app --device "$device" "$app" --timeout 1200
xcrun devicectl device info apps --device "$device" --bundle-id "$bundle" --timeout 30 \
    --json-output "$logs/install-check.json"
python3 -B -c '
import sys, json
apps = json.load(open(sys.argv[1]))["result"]["apps"]
if not any(a.get("bundleIdentifier")==sys.argv[2] and a.get("name")==sys.argv[3] for a in apps):
    sys.exit("未能从头显应用列表确认新版本的包标识和显示名。")
print(f"已在头显确认安装。请坐好并面向前方，在主屏幕打开 {sys.argv[3]}。")
' "$logs/install-check.json" "$bundle" "$display"
