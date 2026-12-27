#!/bin/zsh
# The room and study tests now share the Windows build and its application ID.
set -eu
case "${1:-}" in
    --nod|--shake) export SIMCTL_CHILD_VRK_LESSON_TEST="${1#--}"; shift ;;
esac
exec "${0:A:h}/VR Kanojo 2018 VisionPro.command" "$@"
