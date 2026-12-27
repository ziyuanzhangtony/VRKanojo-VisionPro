#!/bin/zsh
cd ~
~/.unity/bin/unity auth login --no-banner
~/.unity/bin/unity license activate --personal --accept-eula --no-banner
read -k 1 'done - press any key'
