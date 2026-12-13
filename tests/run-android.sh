#!/usr/bin/env bash
set -euo pipefail

dotnet build tests/Consumer -p:TestFramework=net8.0-android34.0 -r "${TEST_ANDROID_RID:-android-x64}" -t:Install
adb logcat -c -b main
adb shell am start -W -n com.sbokatuk.latestversion.test/.MainActivity
for ((attempt=0; attempt<30; attempt++)); do
    if adb logcat -d -s LatestVersionTest:I | grep -Fq 'LatestVersion consumer passed'; then
        exit 0
    fi
    sleep 1
done
adb logcat -d -s LatestVersionTest:I AndroidRuntime:E
exit 1
