# Feature Queue

Queue items are independently testable deliverables. An item is only `TAMAMLANDI` after its acceptance checks pass and matched-version Android APK + playable WebGL output are verified. Never infer completion from source files alone.

## In progress / blocked

### FQ-001 — Unity project and cross-platform build bootstrap
- **Priority:** P0 — prerequisite
- **Purpose/scope:** Establish a real Unity URP project, pin a supported Unity LTS and package set, configure Android and WebGL targets, a launchable baseline scene, reproducible builds, and artifact validation.
- **Dependencies:** Unity Editor installation; Android Build Support (SDK/NDK/OpenJDK); WebGL Build Support; Unity license available to local/CI build. Browser for runtime smoke-test. Android device optional for device-validation, not a substitute for builds.
- **Acceptance:** Unity project opens without compile/package errors; automated baseline tests pass; Android APK exists, non-empty, package/version verified and launches; same-version WebGL build loads and is playable in browser; reports record actual test status; version/build history updated.
- **Affected systems:** Unity project, URP, Android, WebGL, CI, docs, release artifacts.
- **Tests:** Unity batchmode import/test; Android build and APK package inspection; serve WebGL over HTTP and browser smoke test; device test if device available.
- **Progress:** Unity project skeleton, URP/Input System package manifest, generated prototype scene/build editor methods, keyboard/touch movement prototype, EditMode tests and GitHub Actions Android/WebGL/test workflow are now present. Source structure has not been imported or compiled by Unity.
- **Status:** ENGELLENDİ — no local Unity, Java, Android SDK/adb, or WebGL build toolchain. Workflow is only on this non-default branch, so GitHub does not register/dispatch it yet (`gh workflow list` empty; dispatch 404). Actions API/secrets access returns HTTP 403. No APK/WebGL outputs generated.

## Pending

### FQ-002 — Shared first-person controller and platform input
- **Priority:** P1
- **Purpose/scope:** Playable movement, body-mounted camera, keyboard/mouse WebGL input, touch Android input, interaction and a minimal test area.
- **Dependencies:** FQ-001.
- **Acceptance:** Input and movement tests on both platforms, matched-version Android/WebGL artifacts, browser play test and (when available) Android device test.
- **Affected systems:** gameplay, input, camera, UI, build targets.
- **Tests:** unit/integration and both-platform smoke tests.
- **Status:** BEKLİYOR

### FQ-003 — Original industrial investigation vertical slice
- **Priority:** P2
- **Purpose/scope:** Compact, playable original environment and one objective with usable interactions and environmental storytelling.
- **Dependencies:** FQ-001, FQ-002.
- **Acceptance:** Complete objective loop on Android and WebGL; no blocking defects; matched-version outputs and recorded tests.
- **Affected systems:** scene, interaction, mission flow, audio/visual environment.
- **Tests:** mission integration, regression, Android and browser smoke tests.
- **Status:** BEKLİYOR
