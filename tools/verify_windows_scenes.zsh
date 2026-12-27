#!/bin/zsh
set -euo pipefail
D=${VRK_CHECK_DIR:-${0:A:h}}
sim=${VRK_SIM:-$(xcrun simctl list devices available | awk -F '[()]' '/Apple Vision Pro/ && /Booted/ {print $2; exit}')}
[[ -n "$sim" ]]
id=local.vrk.visionlesson
mode="$1"
name="$2"
mkdir -p "$D"
base="$D/$name"
[[ ! -e "$base.out" ]]
app=$(xcrun simctl get_app_container "$sim" "$id" app)
[[ "$(plutil -extract CFBundleDisplayName raw -o - "$app/Info.plist")" == 'VR Kanojo 2018 VisionPro' ]]
export SIMCTL_CHILD_VRK_MANUAL=0
export SIMCTL_CHILD_VRK_PC_CHECK=$mode
export SIMCTL_CHILD_VRK_LESSON_TEST=""
xcrun simctl launch --terminate-running-process --stdout="$base.out" --stderr="$base.err" "$sim" "$id"
gate(){
    local i line="$1" max="$2"
    for i in {1..$((max*5))}; do
        if grep -qE "$line" "$base.out" 2>/dev/null; then
            grep -E "$line" "$base.out"|tail -1; return 0
        fi
        if [[ "$mode" != bootcheck ]] && grep -qE '(Exception:|^PC_TOUR_ERROR)' "$base.out" 2>/dev/null; then
            grep -E '(Exception:|^PC_TOUR_ERROR)' "$base.out" |head -5; return 5
        fi
        sleep .2
    done
    echo "miss $line"; return 6
}
snap(){ sleep "$2"; xcrun simctl io "$sim" screenshot "$base-$1.png" 2>/dev/null; }
case "$mode" in
    overview|scenes|hscene)
        order=(23 15 24 16 22 18 19 25 17)
        if [[ "$mode" != hscene ]]; then order+=(28 29 11 12 27); fi
        for n in $order; do
           gate "^PC_SCENE .* index=$n " 32
           case $n in
            23|24|22|25) snap "$n" 1.35;;
            11|12|27) snap "$n" 3.65;;
            28) snap "$n" 3.8;;
            *) snap "$n" 1.4; snap "$n-alt" 2.1;;
           esac
        done
        gate "^PC_PLAY_DONE count=" 18
        gate "^PC_SCENE Title " 15
        [[ $(grep -c '^PC_VISIT_DONE index=' "$base.out") == ${#order} ]]
        expect=7
        if [[ "$mode" == hscene ]]; then expect=5; fi
        awk -v want="$expect" '/^PC_PLAY_END / {n++;split($3,a,"=");split($4,b,"=");if(a[2]+0<1 || b[2]+0<=0) bad++} END{exit(n!=want || bad>0)}' "$base.out" ;;
    route|touch) gate "^WINDOWS_ROUTE entries=" 22; snap "$mode" 1.2 ;;
    entry-*) gate '^PC_CHAPTER ' 24; snap entry 2.7 ;;
    scene-*) gate "^PC_SCENE .* index=${mode#*-} " 23; snap "$mode" 1.7 ;;
    photo) gate '^PC_PHOTO ' 30; snap photo 1; gate '^PC_SCENE Title ' 20 ;;
    credits) gate '^PC_ENDING credits test' 30; snap credits 11; gate '^PC_ENDING credits finished' 96; gate '^PC_SCENE Title ' 20 ;;
    boot-*) for x in {1..130}; do
                if grep -q '^PC_BOOT index=' "$base.out" 2>/dev/null; then grep '^PC_BOOT index=' "$base.out" |cut -c1-105; exit 0; fi
                sleep .2
            done
            exit 7 ;;
    scan) gate '^PC_PROBE_DONE ' 95
          grep -c '^PC_PROBE index=' "$base.out"
          grep -E '^PC_PROBE_ERROR|.*Exception:' "$base.out" |head -4 || true ;;
    question|question-no)
         gate '^LESSON_UI ' 55; snap question .24
         gate '^LESSON_CHOICE' 18
         gate '^PC_INTERACTIVE' 44; snap idle .8 ;;
    arrival|arrival-no)
         gate '^PC_ARRIVAL look' 36; snap look .6
         gate '^PC_ARRIVAL motion vk_00_001_00' 45; snap entry 6
         gate '^PC_ARRIVAL select 1' 100; snap first .35
         gate '^PC_READING begin' 75; snap reading 5
         gate '^LESSON_UI ' 90; snap question .25
         gate '^PC_INTERACTIVE' 60; snap idle .6 ;;
    tour|tour-no)
         gate '^PC_SCENE Logo ' 26; snap logo 2.5
         gate '^PC_SCENE Logo2 ' 15; snap logo2 2.15
         gate '^PC_SCENE Attention ' 15; snap attention 2.5
         gate '^PC_SCENE Title ' 24; snap title .55
         gate '^PC_SCENE MainTutorial ' 20; snap tutorial 5
         gate '^PC_SCENE PhotoRoom ' 100; snap photo 1
         gate '^PC_SCENE Route ' 20; snap route .5
         gate '^PC_SCENE InteractiveRoute ' 30; snap routes .45
         gate '^PC_PROLOGUE begin' 30; snap intro 5.2
         gate '^PC_ARRIVAL begin' 65
         gate '^PC_ARRIVAL look' 28; snap look .6
         gate '^PC_ARRIVAL motion vk_00_001_00' 50; snap entry 6
         gate '^PC_ARRIVAL select 1' 90; snap first .6
         gate '^PC_READING begin' 65; snap reading 4
         gate '^LESSON_UI ' 95; snap question .22
         gate '^PC_INTERACTIVE' 55; snap idle .6
         gate '^PC_TOUR_DONE' 22
         [[ $(grep -c '^PC_ARRIVAL hit ' "$base.out") == 3 ]]
         if [[ "$mode" == tour-no ]]; then
            grep '^PC_TUTORIAL branch=No_' "$base.out"
            grep '^PC_ARRIVAL answer -1' "$base.out"
            grep '^PC_EYE command=21 gaze=0' "$base.out"
            grep '^PC_EYE command=20 gaze=1' "$base.out"
            grep '^LESSON_CHOICE NO' "$base.out"
         else
            grep '^PC_TUTORIAL branch=Yes_' "$base.out"
            grep '^PC_ARRIVAL answer 1' "$base.out"
            grep '^LESSON_CHOICE YES' "$base.out"
         fi ;;
    devices) gate '^PC_SCENE CheckHMD ' 24; snap hardware .5
             gate '^PC_SCENE SetHMD ' 15; snap wear .5
             gate '^PC_SCENE Exit ' 15; snap exit 2.45
             gate '^PC_SCENE Title ' 15 ;;
    tutorial) gate '^PC_SCENE MainTutorial ' 30; snap tutorial 5; gate '^PC_TUTORIAL finished' 100 ;;
    *) echo "Unknown check $mode"; exit 2 ;;
esac
if grep -Eq 'Exception:|^PC_TOUR_ERROR|^PC_PROBE_ERROR|^PC_PLAY failed|^ERROR:' "$base.out"; then
    echo "检测到异常，详见 $base.out"
    exit 5
fi
