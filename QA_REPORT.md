# QA Report

## Current baseline
- Repository identity lookup: PASS (`matufekci/trace-last-frame`, public).
- Git branch/base status inspected: PASS.
- Source/project scaffold authored: NOT compiled or imported; unverified.
- Unity EditMode tests: NOT RUN — Unity unavailable; branch-only workflow is not registered in Actions (`gh workflow list` empty; dispatch 404).
- Android APK build/install/launch: NOT RUN — Unity, Java, Android SDK/adb unavailable; no CI run/artifact accessible.
- WebGL build/browser runtime: NOT RUN — Unity/WebGL module and browser automation unavailable; no CI run/artifact accessible.
- Device/performance/thermal test: NOT RUN — no attached test device or build.

No feature acceptance criteria have passed. FQ-001 remains blocked; do not release or increment version.
