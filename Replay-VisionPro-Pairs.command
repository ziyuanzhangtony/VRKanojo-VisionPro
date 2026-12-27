#!/bin/zsh
# Start one tour of the eight paired controllers on the installed headset build.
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
if not all(k in m for k in (b'pairRun',b'StartDeviceTracking',b'PC_PAIR_DONE')):
    sys.exit('请使用已安装真机连播版的原项目。')
uuid.UUID(info['deviceIdentifier'])
print(info['deviceIdentifier'])
PY
)
[[ $# -eq 0 || ( $# -eq 1 && "${1:-}" == --console ) ]] || exit 2
echo '请佩戴并解锁 Vision Pro。将重新启动游戏，按场景自动换装，播放 8 组后返回标题。'
xcrun devicectl device info apps --device "$device" --bundle-id "$bundle" --quiet --timeout 40 --json-output - | python3 -B -c '
import json,sys
record=json.load(open(sys.argv[1]))["result"]
live=json.load(sys.stdin)["result"]
if live["deviceIdentifier"]!=record["deviceIdentifier"] or len(live["apps"])!=1 or live["apps"][0]["url"]!=record["apps"][0]["url"]:
    sys.exit("头显上的应用与项目的安装记录不一致。")' "$receipt"
opts=()
envargs='{"VRK_PC_CHECK":"pairs","VRK_OUTFIT":"auto"}'
if [[ "${1:-}" == --console ]]; then
    opts=(--console)
    envargs='{"VRK_PC_CHECK":"pairs","VRK_OUTFIT":"auto","OS_ACTIVITY_DT_MODE":"YES","NSUnbufferedIO":"YES"}'
fi
xcrun devicectl device process launch --device "$device" --activate --terminate-existing "${opts[@]}" --environment-variables "$envargs" "$bundle"
