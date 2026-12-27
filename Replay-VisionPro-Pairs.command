#!/bin/zsh
# Manual input, with optional scene-only tour or explicit starting group.
set -euo pipefail
cd "$HOME/Desktop/VRKanojo-VisionPro/UnityProject"
product=VRKanojo2018VisionPro
bundle=local.vrk.visionlesson
receipt="$PWD/Logs/$product/install-check.json"
metadata="$PWD/Library/$product-Physical/Build/Products/Debug-xros/$product.app/Data/Managed/Metadata/global-metadata.dat"
device=$(python3 -B - "$receipt" "$metadata" "$bundle" <<'PY'
import json,pathlib,sys,uuid
p=pathlib.Path(sys.argv[1])
if not p.is_file():
    sys.exit("没有找到项目的真机安装记录。")
info=json.loads(p.read_text())['result']
if len(info['apps'])!=1 or info['apps'][0]['bundleIdentifier']!=sys.argv[3]:
    sys.exit('安装记录与当前项目不匹配。')
path=pathlib.Path(sys.argv[2])
m=path.read_bytes() if path.is_file() else b''
if not all(k in m for k in (b'WindowsHandInput',b'StartDeviceTracking',b'PC_HAND_RUN',b'PC_SPATIAL_PANEL')):
    sys.exit('请使用已安装手部追踪版的原项目。')
uuid.UUID(info['deviceIdentifier'])
print(info['deviceIdentifier'])
PY
)
visit=0
page=1
if [[ "${1:-}" == --group ]]; then
    [[ "${2:-}" = [1-8] ]] || { echo '请选择动作组 1–8'; exit 2; }
    page="$2"
    shift 2
elif [[ "${1:-}" == --visit-eight ]]; then
    visit=1
    shift
fi
[[ $# -eq 0 || ( $# -eq 1 && "${1:-}" == --console ) ]] || exit 2
echo '请佩戴并解锁 Vision Pro。将重新启动游戏，按场景自动换装，仅使用手动输入。看向按钮捏合，捏住速度上下拖动，左右箭头切换组。'
xcrun devicectl device info apps --device "$device" --bundle-id "$bundle" --quiet --timeout 40 --json-output - | python3 -B -c '
import json,sys
record=json.load(open(sys.argv[1]))["result"]
live=json.load(sys.stdin)["result"]
if live["deviceIdentifier"]!=record["deviceIdentifier"] or len(live["apps"])!=1 or live["apps"][0]["url"]!=record["apps"][0]["url"]:
    sys.exit("头显上的应用与项目的安装记录不一致。")' "$receipt"
opts=()
envargs='{"VRK_PC_CHECK":"hands","VRK_OUTFIT":"auto","VRK_MANUAL":"1","VRK_SIM_PAD":"0"}'
if [[ "${1:-}" == --console ]]; then
    opts=(--console)
    envargs='{"VRK_PC_CHECK":"hands","VRK_OUTFIT":"auto","VRK_MANUAL":"1","VRK_SIM_PAD":"0","OS_ACTIVITY_DT_MODE":"YES","NSUnbufferedIO":"YES"}'
fi
envargs=$(python3 -B -c 'import sys,json; print(json.dumps(dict(json.loads(sys.argv[1]), VRK_HAND_PAGE=sys.argv[2])))' "$envargs" "$page")
if [[ "$visit" == 1 ]]; then
    envargs=$(python3 -B -c 'import sys,json; print(json.dumps(dict(json.loads(sys.argv[1]), VRK_VISIT_EIGHT="1")))' "$envargs")
    echo '每组停留 14 秒后换组，操作仍由你控制。手动切组取消定时，最后返回主菜单。'
else
    echo "从第 $page 组开始，不定时换场。"
fi
xcrun devicectl device process launch --device "$device" --activate --terminate-existing "${opts[@]}" --environment-variables "$envargs" "$bundle"
