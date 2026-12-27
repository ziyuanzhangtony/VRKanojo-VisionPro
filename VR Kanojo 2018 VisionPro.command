#!/bin/zsh
set -euo pipefail
cd "${0:A:h}"
project="$PWD/UnityProject"
appID=local.vrk.visionlesson
product=VRKanojo2018VisionPro
logs="$project/Logs/$product"
mkdir -p "$logs"
sdk=xrsimulator; target=simulator; exportDir=$product; rebuild=false
destination='generic/platform=visionOS Simulator'
if [[ "${1:-}" == "--auto-outfit" ]]; then export SIMCTL_CHILD_VRK_OUTFIT=auto; shift; fi
case "${1:-}" in
    --build) rebuild=true; shift ;;
    --device) rebuild=true; sdk=xros; target=device; exportDir=$product-Device; destination='generic/platform=visionOS'; shift ;;
    --page)
        [[ "${2:-}" = [1-9] ]] || { echo '请选择课程 1–9'; exit 2; }
        export SIMCTL_CHILD_VRK_PC_CHECK="page-$2"; shift 2 ;;
    --scene)
        [[ "${2:-}" =~ ^(11|12|1[5-9]|2[2-5]|2[7-9])$ ]] || { echo '请选择 11、12、15–19、22–25 或 27–29'; exit 2; }
        export SIMCTL_CHILD_VRK_PC_CHECK="scene-$2"; shift 2 ;;
    --bootcheck) export SIMCTL_CHILD_VRK_PC_CHECK=cold; shift ;;
    --hands|--group)
        if [[ "$1" == --group ]]; then
            [[ "${2:-}" = [1-8] ]] || { echo '请选择动作组 1–8'; exit 2; }
            export SIMCTL_CHILD_VRK_HAND_PAGE="$2" SIMCTL_CHILD_VRK_VISIT_EIGHT=0
            shift
        fi
        export SIMCTL_CHILD_VRK_PC_CHECK=hands SIMCTL_CHILD_VRK_MANUAL=1 SIMCTL_CHILD_VRK_SIM_PAD=0 SIMCTL_CHILD_VRK_OUTFIT=auto
        shift ;;
    --manual) export SIMCTL_CHILD_VRK_MANUAL=1; shift ;;
    --tour|--tour-no|--showcase|--pairs|--scenes|--hscene|--overview|--route|--touch|--scan|--question|--question-no|--tutorial|--devices|--photo|--credits) export SIMCTL_CHILD_VRK_PC_CHECK="${1#--}"; shift ;;
    --help|-h) echo 'VR Kanojo 2018 VisionPro.command [--hands|--group 1..8|--scene ID|--page 1..9|--build|--device|--tour|--tour-no|--showcase|--pairs|--scenes|--hscene|--overview|--route|--touch|--scan|--auto-outfit|--manual|--question|--question-no|--tutorial|--devices|--photo|--credits|--bootcheck] [1|2|3]'; exit ;;
esac
if (( $# )); then
    [[ "$1" = [123] ]] || { echo '机位可选 1、2 或 3'; exit 2; }
    export SIMCTL_CHILD_VRK_ROOM_VIEW="$1"
fi
out="$project/Builds/$exportDir"
dd="$project/Library/$product-$sdk"
app="$dd/Build/Products/Debug-$sdk/$product.app"
cd "$project"
if [[ "$sdk" == xrsimulator ]]; then
    sim=${VRK_SIM:-$(xcrun simctl list devices available | awk -F '[()]' '/Apple Vision Pro/ {if(!first)first=$2; if(/Booted/)active=$2}END{print active?active:first}')}
    [[ -n "$sim" ]] || { echo '未找到模拟器'; exit 2; }
    xcrun simctl bootstatus "$sim" -b
    installed=$(xcrun simctl get_app_container "$sim" "$appID" app 2>/dev/null || true)
    if [[ ! -d "$app" ]]; then rebuild=true; fi
fi
if $rebuild; then
    echo "正在导出 $product $target"
    python3 -B ../tools/vision-input/isolate.py pre "$project"
    python3 -B ../tools/restore_ugui.py --project "$project" --output "$project/Assets/WindowsScenes" >"$logs/ui.log"
    unity='/Applications/Unity/Hub/Editor/6000.0.0f1/Unity.app/Contents/MacOS/Unity'
    export VRK_SDK=$target
    "$unity" -batchmode -nographics -quit -projectPath "$project" -buildTarget visionOS \
      -executeMethod WindowsBuild.Export -logFile "$logs/unity-$sdk.log" || {
        grep -E 'error CS|BuildFailedException|Exception:|^STEPMSG' "$logs/unity-$sdk.log" | tail -20 || true; exit 1
    }
    grep '^BUILD_RESULT=Succeeded errors=0' "$logs/unity-$sdk.log"
    # This Unity exporter replaces non-ASCII privacy strings with question marks.
    # Write the UTF-8 description on the generated plist before either Xcode build.
    plutil -replace NSHandsTrackingUsageDescription -string '使用左右手的位置和捏合动作来操作场景和菜单。手部坐标只在设备上实时处理。' "$out/Info.plist"
    python3 -B ../tools/vision-input/isolate.py post "$out"
    python3 -B ../tools/vision-input/install.py "$out"
    ../tools/install_icon "$out"
    xcodebuild -project "$out/Unity-VisionOS.xcodeproj" -scheme Unity-VisionOS -configuration Debug \
      -sdk "$sdk" -destination "$destination" -derivedDataPath "$dd" CODE_SIGNING_ALLOWED=NO build > "$logs/xcode-$sdk.log" 2>&1 || {
        grep 'error:' "$logs/xcode-$sdk.log" |tail -10 || true; exit 1
    }
fi
[[ "$(plutil -extract CFBundleDisplayName raw -o - "$app/Info.plist")" == "VR Kanojo 2018 VisionPro" ]]
[[ "$(plutil -extract CFBundleIdentifier raw -o - "$app/Info.plist")" == "$appID" ]]
[[ "$(plutil -extract DTPlatformName raw -o - "$app/Info.plist")" == "$sdk" ]]
for i in {0..29}; do
    [[ -s "$app/Data/level$i" ]] || { echo "缺少 PC 场景 $i，停止安装"; exit 3; }
done
[[ -s "$app/Assets.car" && ! -e "$app/Data/level30" ]]
if [[ "$sdk" == xros ]]; then echo "未签名的真机工程 $out/Unity-VisionOS.xcodeproj"; exit; fi
if [[ "${VRK_COMPILE_ONLY:-}" == 1 ]]; then echo "编译完成，保留当前运行中的模拟器会话"; exit; fi
if $rebuild || [[ ! -d "$installed" ]] || ! cmp -s "$app/Assets.car" "$installed/Assets.car" || ! cmp -s "$app/Frameworks/UnityFramework.framework/UnityFramework" "$installed/Frameworks/UnityFramework.framework/UnityFramework" || ! cmp -s "$app/Data/level19" "$installed/Data/level19" || ! cmp -s "$app/Data/level0" "$installed/Data/level0" || ! cmp -s "$app/Info.plist" "$installed/Info.plist" || ! cmp -s "$app/Data/Managed/Metadata/global-metadata.dat" "$installed/Data/Managed/Metadata/global-metadata.dat"; then
    xcrun simctl install "$sim" "$app"
fi
base="${VRK_LOG_BASE:-$logs/session-$(date +%Y%m%d-%H%M%S)}"
if [[ "${SIMCTL_CHILD_VRK_PC_CHECK:-}" == cold ]]; then
    # Use separate processes to prevent PC singletons or failed bundle state leaking across tests.
    : >"$base.out"
    for i in 11 12 15 16 17 18 19 22 23 24 25 27 28 29; do
        export SIMCTL_CHILD_VRK_PC_CHECK="boot-$i"
        log="$base-$i.out"
        xcrun simctl launch --terminate-running-process --stdout="$log" --stderr="$base-$i.err" "$sim" "$appID"
        for tick in {1..130}; do
            if grep -q "^PC_BOOT index=$i " "$log" 2>/dev/null; then break; fi
            sleep .2
        done
        grep "^PC_BOOT index=$i " "$log" >> "$base.out" || echo "PC_BOOT index=$i status=timeout" >> "$base.out"
        tail -1 "$base.out" |cut -c1-110
    done
    unset SIMCTL_CHILD_VRK_PC_CHECK
    base="$base-return"
fi
xcrun simctl launch --terminate-running-process --stdout="$base.out" --stderr="$base.err" "$sim" "$appID"
echo "已打开 $product，日志在 $base.out"
