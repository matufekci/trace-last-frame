# Build Guide (blocked pending toolchain)

## Requirements
- A Unity Editor LTS installation with Android Build Support (Android SDK/NDK and OpenJDK) and WebGL Build Support installed through Unity Hub.
- A valid Unity license for the selected editor.
- Browser to smoke-test a WebGL build served over HTTP; Android device and adb for installation/launch validation.
- Exact Unity and package versions must be pinned after verifying current supported releases. Do not guess version compatibility.

## Current state
This checkout is only tracking documentation. It is not yet a Unity project and cannot be built. FQ-001 is blocked. No build output should be inferred from this guide.

## Completion workflow
1. Establish and document supported Unity LTS/editor and package versions.
2. Create/open the Unity project and resolve/import packages.
3. Run editor tests and build Android APK and WebGL from the same source/version.
4. Verify APK file, package ID, versionName/versionCode, install and launch.
5. Serve WebGL over HTTP and verify browser startup/playability and console.
6. Record actual logs, artifact paths, hashes and tests in build/QA reports.
7. Only then mark the queue item complete and increment version.
