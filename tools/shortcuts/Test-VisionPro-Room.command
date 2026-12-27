#!/bin/zsh
# Use only the already signed local build and the physical headset recorded by its installer.
set -euo pipefail
cd "$HOME/Desktop/VRKanojo-VisionPro/UnityProject"
product=VRKanojo2018VisionPro
bundle=local.vrk.visionlesson
logs="$PWD/Logs/$product"
app="$PWD/Library/$product-Physical/Build/Products/Debug-xros/$product.app"
reference="$logs/install-check.json"
[[ -d "$app" && -s "$reference" ]] || { echo "未找到桌面项目的签名包或上次安装记录。"; exit 1; }
device=$(python3 -B - "$reference" "$app" "$bundle" <<'PY'
import datetime,json,pathlib,plistlib,sys,uuid
record=json.load(open(sys.argv[1]))['result']
app=pathlib.Path(sys.argv[2])
info=plistlib.loads((app/'Info.plist').read_bytes())
assert info['CFBundleIdentifier']==sys.argv[3] and info['DTPlatformName']=='xros'
assert info['CFBundleDisplayName']=='VR Kanojo 2018 VisionPro'
assert len(record['apps'])==1 and record['apps'][0]['bundleIdentifier']==sys.argv[3]
assert all((app/'Data'/f'level{i}').is_file() for i in range(30))
payload=(app/'Data/Managed/Metadata/global-metadata.dat').read_bytes()
if not all(t in payload for t in [b'StartDeviceTracking',b'ROOM_AR state=',b'Vision Pro AR Session']):
    sys.exit('未找到含头部追踪修复的构建，已停止。')
raw=(app/'embedded.mobileprovision').read_bytes()
profile=plistlib.loads(raw[raw.index(b'<?xml'):raw.index(b'</plist>')+len(b'</plist>')])
if profile['ExpirationDate'].replace(tzinfo=datetime.timezone.utc) <= datetime.datetime.now(datetime.timezone.utc):
    sys.exit('开发描述文件已过期。请先运行项目中的 Install-VR-Kanojo-2018-VisionPro.command 重新签名。')
print(str(uuid.UUID(record["deviceIdentifier"])).upper())
PY
)
if [[ "${1:-}" == --check ]]; then echo '已核对本地包和设备安装记录。'; exit 0; fi
[[ $# -eq 0 ]] || exit 2
echo '请保持原来的 Vision Pro 已佩戴、解锁，并与 Mac 连接同一 Wi-Fi。'
check_unlocked() {
    xcrun devicectl device info lockState --device "$device" --timeout 28 --quiet --json-output - | python3 -B -c '
import json,sys
data=sys.stdin.read()
if not data or json.loads(data)["result"].get("passcodeRequired",True):
    sys.exit("请解锁头显并打开设置中的远程设备页面，然后再运行。")'
}
check_unlocked
transfer=$(mktemp -d /private/tmp/vrk-room.XXXXXXXX)
trap 'rm -rf -- "${transfer:?}"' EXIT
copy="$transfer/$product.app"
ditto --norsrc --noextattr --noacl "$app" "$copy"
codesign --verify --deep --strict "$copy"
echo '正在将签名的修复版覆盖安装到原来的 Vision Pro。请保持解锁，传输可能需要几分钟。'
xcrun devicectl device install app --device "$device" "$copy" --timeout 1200 --quiet --json-output "$transfer/install.json"
xcrun devicectl device info apps --device "$device" --bundle-id "$bundle" --timeout 40 --quiet --json-output "$transfer/installed.json"
python3 -B - "$transfer" "$bundle" <<'PY'
import json,pathlib,sys
folder=pathlib.Path(sys.argv[1])
install,readback=[json.loads((folder/p).read_text())['result'] for p in ['install.json','installed.json']]
assert install['deviceIdentifier']==readback['deviceIdentifier']
assert len(readback['apps'])==1 and readback['apps'][0]['bundleIdentifier']==sys.argv[2]
assert readback['apps'][0]['url']==install['installedApplications'][0]['installationURL']
PY
cp "$transfer/installed.json" "$reference"
check_unlocked
echo '即将进入白天的学习房间。请坐好并面向前方。'
xcrun devicectl device process launch --device "$device" --activate --environment-variables '{"VRK_PC_CHECK":"manual","VRK_LESSON_TEST":"manual"}' "$bundle"
echo '启动请求已发送。提问出现后可以点头或摇头。下次正常启动仍从片头开始。'
