# Build Guide (blocked pending toolchain)

## Requirements
- A Unity Editor LTS installation with Android Build Support (Android SDK/NDK and OpenJDK) and WebGL Build Support installed through Unity Hub.
- A valid Unity license for the selected editor.
- Browser to smoke-test a WebGL build served over HTTP; Android device and adb for installation/launch validation.
- Exact Unity and package versions must be pinned after verifying current supported releases. Do not guess version compatibility.

## Current state
A Unity scaffold is present with editor-generated baseline scene/build methods, URP and Input System dependencies, an EditMode test assembly and `.github/workflows/unity-build.yml`. The configured project editor is 6000.0.38f1 and URP package 17.0.3; neither has been verified by an actual Unity import in this environment. The CI workflow requires a valid Unity license (`UNITY_LICENSE`, or the configured email/password activation route) and a runner capable of Android IL2CPP and WebGL. FQ-001 remains blocked until Unity tests, APK build/package verification, WebGL browser smoke test and (if available) Android device validation have succeeded. No artifact should be inferred from source alone.

## Completion workflow
1. Establish and document supported Unity LTS/editor and package versions.
2. Create/open the Unity project and resolve/import packages.
3. Run editor tests and build Android APK and WebGL from the same source/version.
4. Verify APK file, package ID, versionName/versionCode, install and launch.
5. Serve WebGL over HTTP and verify browser startup/playability and console.
6. Record actual logs, artifact paths, hashes and tests in build/QA reports.
7. Only then mark the queue item complete and increment version.
