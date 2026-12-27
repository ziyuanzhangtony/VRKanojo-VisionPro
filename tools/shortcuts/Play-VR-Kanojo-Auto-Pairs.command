#!/bin/zsh
set -euo pipefail
export SIMCTL_CHILD_VRK_LESSON_TEST=''
export SIMCTL_CHILD_VRK_MANUAL=0
export SIMCTL_CHILD_VRK_SIM_PAD=0
open /Applications/Xcode.app/Contents/Applications/DeviceHub.app
exec "$HOME/Desktop/VRKanojo-VisionPro/VR Kanojo 2018 VisionPro.command" --auto-outfit --pairs
