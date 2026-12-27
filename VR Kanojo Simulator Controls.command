#!/bin/zsh
set -euo pipefail
project="$HOME/Desktop/VRKanojo-VisionPro"
run="$project/VR Kanojo 2018 VisionPro.command"
sim=$(xcrun simctl list devices available | awk -F '[()]' '/Apple Vision Pro/ && /Booted/ {print $2;exit}')
if [[ -z "$sim" ]]; then sim=$(xcrun simctl list devices available | awk -F '[()]' '/Apple Vision Pro/ {print $2;exit}'); fi
[[ -n "$sim" ]] || { echo "未找到 Apple Vision Pro 模拟器"; exit 1; }
choice=${1:-}
if [[ -z "$choice" ]]; then
  echo "VR Kanojo 2018 VisionPro"
  echo "1、2   前两页课程"
  echo "3、4   第 15 场的两组房间动作"
  echo "5–7    第 16 场的三组房间动作"
  echo "8、9   两组浴室动作"
  echo "0      第 19 场第三人称视角"
  read -r 'choice?选择课程并回车，默认 3   '
  choice=${choice:-3}
fi
[[ "$choice" == [0-9] ]] || { echo "需要一个 0–9 的数字"; exit 2; }
args=(--page "$choice")
if [[ "$choice" == 0 ]]; then args=(--scene 19); fi
base="$project/UnityProject/Logs/VRKanojo2018VisionPro/pad-$(date +%Y%m%d-%H%M%S)-$$"
export VRK_LOG_BASE="$base"
export VRK_SIM="$sim"
export SIMCTL_CHILD_VRK_SIM_PAD=1
export SIMCTL_CHILD_VRK_MANUAL=0
export SIMCTL_CHILD_VRK_LESSON_TEST=
export SIMCTL_CHILD_VRK_OUTFIT=saved
"$run" "$args[@]"
folder="$(xcrun simctl get_app_container "$sim" local.vrk.visionlesson data)/Documents"
[[ -d "$folder" ]] || { echo "模拟器数据目录不存在"; exit 1; }
target="$folder/VRK-simulator-input.txt"
echo "正在进入场景，请稍候。"
for tick in {1..350}; do
   if grep -q '^PC_CONTROL ready' "$base.out" 2>/dev/null; then break; fi
   sleep .1
done
if ! grep -q '^PC_CONTROL ready' "$base.out" 2>/dev/null; then echo "没有收到当前应用的就绪事件，请确认模拟器版本。";exit 3;fi
echo "把模拟器和这个终端并排显示。在终端按键即可，无需回车。"
echo "A 开始或主要操作    B 次要操作    P 切换动作"
echo "+ 加速    - 减速    C 存档服装 / 场景自动    T 收放面板"
echo "N 结束本场    Q 断开控制并保留游戏"
echo "第 15、16 场开场语音结束后才能开始，部分操作只在相应阶段有效。"
serial=$(( $(date +%s) * 10000 ))
if [[ -t 0 ]]; then
   originalTTY=$(stty -g)
   trap 'stty "$originalTTY"' EXIT
   trap 'exit 130' INT TERM HUP
   stty -icanon -echo min 1 time 0
fi
while read -r -u 0 -k 1 key; do
   key=${key:l}
   case "$key" in
      q) break ;;
      ' '|$'\n'|$'\r') key=a ;;
      '=') key=+ ;;
      a|b|p|c|n|t|+|-) ;;
      *) continue ;;
   esac
   ((serial+=1))
   printf '%d %s\n' "$serial" "$key" >"$target.$$.tmp"
   mv -f "$target.$$.tmp" "$target"
   msg=''
   for j in {1..40}; do
       msg=$(grep -F "PC_CONTROL ack=$serial " "$base.out" 2>/dev/null|tail -1) || true
       [[ -n "$msg" ]] && break
       sleep .05
   done
   if [[ -z "$msg" ]]; then echo "未收到按键回应，本次控制已断开。"; exit 4; fi
   printf '\r%-80s\n' "${msg#*key=}"
   if [[ "$key" == n ]]; then break; fi
done
