# M3 SDK .NET for Android sample

This is a standalone native .NET for Android application targeting `net10.0-android`. Xamarin is
out of support; the sample uses the current SDK-style .NET Android project format while consuming
the package published to NuGet Gallery. The APK targets `android-arm64`, which matches the supported
M3 devices used for release verification.

Build it only with an SDK version that is already available from NuGet Gallery:

```powershell
dotnet build samples\dotnet-android-nuget\M3SdkPublishedSample.csproj -p:M3SdkVersion=RELEASED_VERSION
```

Replace `RELEASED_VERSION` with the released package being verified. Restore fails with an explicit message
when `M3SdkVersion` is omitted.

For source-level debugging only (this does not count as package or release verification), build with the local project reference:

```powershell
dotnet build samples\dotnet-android-nuget\M3SdkPublishedSample.csproj -p:UseLocalM3Sdk=true -p:TargetFramework=net9.0-android --source https://api.nuget.org/v3/index.json
```

`EmbedAssembliesIntoApk` is enabled so that the generated Debug APK is standalone and can be
installed with `adb install` without the .NET Fast Deployment directory.

`MainActivity` lists the SDK manual categories. `CategoryActivity` initializes the SDK and shows
only the selected category and its representative verification function. Scanner registration is
active only while the Scanner category is open.

Both screens apply the current system-bar insets, including the bottom navigation area.
Every SDK action clears text-field focus and hides the software keyboard before running. The result
is kept after the controls and scrolled into view after the action finishes.
Every executed operation writes `operation`, `attempt`, and `at` before its result. Repeating
the same API or changing its arguments therefore always produces a visibly new result. KeyTool
results include the requested key and function values.

The App screen exposes local and remote APK installation, same-version reinstall, and launch after
install. The result records only option values, not the full file path or URL. StartUp handles the
request asynchronously, so the screen reports `REQUEST_SENT_UNVERIFIED`; verify the StartUp
notification and logs, installed package, and launched screen.

The Wi-Fi screen exposes `Enable Wi-Fi` and `Disable Wi-Fi` buttons that call
`SetWifiEnabled(true)` and `SetWifiEnabled(false)`. Verify the device Wi-Fi state after calling
them on SM20, SL20, SL20P, SL20K, US20, US30, UL20 (including F/W/WF), UL30, SM24, SM25,
PC10, or WD10. StartUp 6.8.5 or later is required, except SM24 requires 6.8.3 or later.

The `PROJECT_MEDIA` screen accepts any installed target package name and calls
`AllowProjectMediaAsync(packageName)`. It includes live presets for DroidVNC-NG, a deliberately
missing package, and an empty package. On SM24 these cover `Success`, `TargetNotInstalled`, and
`InvalidTarget`; updated StartUp builds on other models return `UnsupportedDevice`. A separate,
clearly labelled preview area renders the condition and recommended action for all seven statuses
without calling StartUp. `PermissionDenied`, `AppOpUnavailable`, and `ApplyFailed` should be
verified through unit tests and previews rather than by damaging a test device system configuration.

The `MediaProjection indicator` screen calls the SM24 and StartUp 6.8.7+ APIs that replace, add,
remove, or clear screen-recording indicator exception packages. Enter multiple package names with
commas. These requests are one-way and persisted by StartUp; start a real MediaProjection session
after each change to verify whether the status-bar indicator is hidden. Changes do not affect an
active session, so stop and restart it before verification, then restore the required exception list.

The USB screen provides `Block SD/USB storage mounting` and `Allow SD/USB storage mounting`,
calling `SetSdUsbStorageMountingBlocked(true/false)`. These require a candidate or released
SDK package containing the new API and StartUp 6.9.0 or later on any M3 model; older packages
cannot build this sample revision. The buttons omit `resultAction` and report
`REQUEST_SENT_UNVERIFIED`. Verify SD card and USB OTG unmounting, blocked reconnection,
and mounting after allowing it, then restore the original setting. `Get current USB modes`
only reports the PC connection mode and cannot confirm storage mounting.
The API also accepts a result action for a separately registered receiver; these buttons do
not implement that receiver.

In the StartUp Setting screen, `Save two StartUp settings` saves media volume 4 and open Wi-Fi
notifications disabled. Check that the actual device values remain unchanged, then use
`Apply saved StartUp settings` and verify both values. Both buttons require StartUp 6.10.0 or later
and report only `REQUEST_SENT_UNVERIFIED`. Apply also runs other pending StartUp jobs, so first
prepare an isolated test job list and restore the original settings after verification.

StartUp 설정 화면에서 `StartUp 설정 두 개 저장`을 누르면 미디어 음량 4와 열린 Wi-Fi 알림 끄기를 저장한다.
실제 단말 값이 유지되는지 확인한 뒤 `저장한 StartUp 설정 적용`을 눌러 두 값의 적용을 확인한다.
두 버튼은 StartUp 6.10.0 이상이 필요하며 전송 결과만 표시한다. 적용 시 다른 대기 작업도 실행되므로
시험용 작업 목록을 먼저 준비하고 검증 후 기존 설정을 복원한다.

The application enables M3 SDK strict mode and shows:

- `SUCCESS` for APIs with a response or observable value.
- `REQUEST_SENT_UNVERIFIED` for one-way broadcasts with no acknowledgement.
- `FAILED` with exception, device, Android, SDK package, and companion-app version details.

The KeyTool screen defaults to `Left Scan` and `Volume Up`, demonstrates the SM24 three-argument
`SetKeyFunction` overload that sends mapping and Wake-Up together, exposes left/right Scan Key
Wake-Up controls for SL20P and SM24, and exposes Home and Recent controls for SM24 and SM25. SM24
Wake-Up requires KeyTool 1.3.8 or later; 1.3.9 or later is recommended. Confirm changes with the
physical buttons and restore the required device state after verification.

The Back controls call `EnableBackButton()` and `DisableBackButton()` on SM24 with KeyTool
1.4.3 or later. They are also visible on SM25 to demonstrate the unsupported-model error.
Verify the screen Back button after each request; the SDK does not confirm SystemUI application.

Default UI resources are English. Only Korean localization is included under `Resources/values-ko`.

## Candidate package verification

Run `pwsh -File tools/workflow/build-nuget-candidate.ps1 -Version VERSION` from the repository root.
It tests the C# contracts, builds the classic Xamarin DLL, packs the actual NuGet payload, and
builds this sample using PackageReference with an isolated cache and a feed mapping pinned to
that candidate package. ProjectReference is rejected. Release verification uses .NET 10 and
an installed Android workload. See [development workflow](../../docs/development-workflow.md).

The NuGet reference uses an exact version range. A missing requested version must fail restore;
a newer available package must not substitute for the release under verification.
