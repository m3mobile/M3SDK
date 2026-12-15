# M3 SDK Xamarin 매뉴얼

**매뉴얼 버전: 2.5.0-r2 / 대상 SDK 버전: 2.5.0**

공개 PDF 다운로드(2.5.0): [M3SDK_Xamarin_Manual_kr_v2.5.0.pdf](https://github.com/m3mobile/M3SDK/releases/download/2.5.0/M3SDK_Xamarin_Manual_kr_v2.5.0.pdf)

NuGet 배포 링크 : [M3Mobile.M3Sdk.Xamarin 2.5.0](https://www.nuget.org/packages/M3Mobile.M3Sdk.Xamarin/2.5.0)


M3 SDK Xamarin 패키지는 Xamarin.Android 애플리케이션에서 M3 Mobile 장치를 구성하고 제어하기 위한 C# API 모음을 제공합니다.

## 목차
- [요구 사항 (Requirements)](#요구-사항-requirements)
- [설치 방법 (Installation)](#설치-방법-installation)
  - [1. NuGet 패키지 설치](#1-nuget-패키지-설치)
  - [2. 패키지 참조 확인](#2-패키지-참조-확인)
- [기본 사용법 (Basic Usage)](#기본-사용법-basic-usage)
  - [API 접근](#api-접근)
  - [비동기 조회 및 콜백](#비동기-조회-및-콜백)
  - [API 그룹 접근](#api-그룹-접근)
  - [Strict Mode 및 예외 처리](#strict-mode-및-예외-처리)
  - [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)
- [API](#api)
  - [Airplane Mode API](#airplane-mode-api)
    - [비행기 모드 켜기](#비행기-모드-켜기)
    - [비행기 모드 끄기](#비행기-모드-끄기)
  - [App API](#app-api)
    - [로컬 APK 설치](#로컬-apk-설치)
    - [원격 APK 설치](#원격-apk-설치)
    - [애플리케이션 활성화](#애플리케이션-활성화)
    - [애플리케이션 비활성화](#애플리케이션-비활성화)
    - [애플리케이션 실행](#애플리케이션-실행)
    - [애플리케이션 실행 및 고정](#애플리케이션-실행-및-고정)
  - [Device API](#device-api)
    - [미디어 볼륨 설정](#미디어-볼륨-설정)
    - [벨소리 볼륨 설정](#벨소리-볼륨-설정)
    - [알림 볼륨 설정](#알림-볼륨-설정)
    - [알람 볼륨 설정](#알람-볼륨-설정)
    - [진동 모드 활성화](#진동-모드-활성화)
    - [진동 모드 비활성화](#진동-모드-비활성화)
    - [디스플레이 설정](#디스플레이-설정)
    - [시리얼 번호 조회](#시리얼-번호-조회)
    - [상태 표시줄 확장 잠금](#상태-표시줄-확장-잠금)
    - [상태 표시줄 확장 잠금 해제](#상태-표시줄-확장-잠금-해제)
    - [Bluetooth MAC 주소 조회](#bluetooth-mac-주소-조회)
    - [위치 설정](#위치-설정)
    - [기본 홈 앱 설정](#기본-홈-앱-설정)
    - [키보드 표시 및 지정 입력기](#키보드-표시-및-지정-입력기)
    - [Bluetooth 상태 설정](#bluetooth-상태-설정)
    - [터치 모드 설정](#터치-모드-설정)
    - [설치 및 초기 설정 옵션](#설치-및-초기-설정-옵션)
  - [Language API](#language-api)
    - [언어 설정](#언어-설정)
  - [Network API](#network-api)
    - [APN 설정](#apn-설정)
    - [NFC 활성화](#nfc-활성화)
    - [NFC 비활성화](#nfc-비활성화)
  - [Permission API](#permission-api)
    - [권한 부여](#권한-부여)
    - [권한 취소](#권한-취소)
    - [애플리케이션 PROJECT_MEDIA 허용](#allow-project-media)
    - [MediaProjection 화면 녹화 표시 예외 설정](#mediaprojection-화면-녹화-표시-예외-설정)
  - [Quick Tile API](#quick-tile-api)
    - [빠른 설정 타일 지정](#빠른-설정-타일-지정)
    - [빠른 설정 타일 초기화](#빠른-설정-타일-초기화)
  - [Scanner API](#scanner-api)
    - [스캔 시작](#스캔-시작)
    - [스캔 중지](#스캔-중지)
    - [스캐너 상태 조회](#스캐너-상태-조회)
    - [스캐너 타입 조회](#스캐너-타입-조회)
    - [스캔 결과 리스너](#스캔-결과-리스너-scan-result-listener)
    - [GS1 파싱 결과 리스너](#gs1-파싱-결과-리스너-gs1-parsed-listener)
    - [디지털 링크 파싱 결과 리스너](#디지털-링크-파싱-결과-리스너-digital-link-parsed-listener)
    - [스캐너 설정 (Scanner Settings)](#스캐너-설정-scanner-settings)
    - [플로팅 스캐너 버튼 UI](#플로팅-스캐너-버튼-ui)
  - [KeyTool API](#keytool-api)
    - [Function 키 모드 제어](#function-키-모드-제어)
    - [키 기능 설정](#키-기능-설정)
    - [Home 및 Recent 버튼 제어](#home-및-recent-버튼-제어)
      - [Back 버튼 제어 (SM24)](#back-버튼-제어-sm24)
    - [스캔 키 Wake-Up 제어](#스캔-키-wake-up-제어)
  - [AppCenter Kiosk API](#appcenter-kiosk-api)
    - [키오스크 관리자 비밀번호 변경](#키오스크-관리자-비밀번호-변경)
    - [화면 OFF 시 관리자 모드 유지](#화면-off-시-관리자-모드-유지)
  - [StartUp Setting API](#startup-setting-api)
    - [StartUp 설정 초기화](#startup-설정-초기화)
  - [파일 다운로드 API](#파일-다운로드-api)
    - [파일 다운로드](#파일-다운로드)
  - [OTA 업데이트 (Broadcast)](#ota-업데이트-broadcast)
    - [URL로 OS 업데이트 요청 (Broadcast)](#url로-os-업데이트-요청-broadcast)
    - [로컬 OTA 파일로 OS 업데이트 요청 (M3OTA Broadcast)](#로컬-ota-파일로-os-업데이트-요청-m3ota-broadcast)
  - [Time API](#time-api)
    - [날짜 및 시간 설정](#날짜-및-시간-설정)
    - [NTP 서버 설정](#ntp-서버-설정)
    - [시간대 설정](#시간대-설정)
    - [NTP 서버 조회](#ntp-서버-조회)
    - [NTP 동기화 간격 조회](#ntp-동기화-간격-조회)
    - [시간대 조회](#시간대-조회)
  - [Usb API](#usb-api)
    - [USB 모드를 MTP로 설정](#usb-모드를-mtp로-설정)
    - [USB 모드를 RNDIS로 설정](#usb-모드를-rndis로-설정)
    - [USB 모드를 MIDI로 설정](#usb-모드를-midi로-설정)
    - [USB 모드를 PTP로 설정](#usb-모드를-ptp로-설정)
    - [USB 데이터 비활성화 (충전 전용)](#usb-데이터-비활성화-충전-전용)
    - [SD 카드·USB 저장장치 마운트 차단 설정](#sd-usb-storage-mounting)
    - [현재 USB 모드 조회](#현재-usb-모드-조회)
  - [Wifi API](#wifi-api)
    - [Wi-Fi MAC 주소 조회](#wi-fi-mac-주소-조회)
    - [Factory Wi-Fi MAC 주소 조회](#factory-wi-fi-mac-주소-조회)
    - [Wi-Fi 활성화 상태 설정](#wi-fi-활성화-상태-설정)
    - [캡티브 포털 감지 (Captive Portal Detection)](#캡티브-포털-감지-captive-portal-detection)
    - [주파수 대역 제어 (Frequency Band Control)](#주파수-대역-제어-frequency-band-control)
    - [Wi-Fi 국가 코드 설정](#wi-fi-국가-코드-설정)
    - [개방형 네트워크 알림 (Open Network Notification)](#개방형-네트워크-알림-open-network-notification)
    - [로밍 구성 (Roaming Configuration)](#로밍-구성-roaming-configuration)
      - [로밍 트리거 설정](#로밍-트리거-설정)
      - [로밍 델타 설정](#로밍-델타-설정)
      - [로밍 주기 설정](#로밍-주기-설정)
    - [Wi-Fi 절전 정책 (Wi-Fi Sleep Policy)](#wi-fi-절전-정책-wi-fi-sleep-policy)
    - [Wi-Fi 안정성 (Wi-Fi Stability)](#wi-fi-안정성-wi-fi-stability)
    - [Wi-Fi 채널 설정](#wi-fi-채널-설정)
    - [네트워크 관리 (Network Management)](#네트워크-관리-network-management)
      - [액세스 포인트 설정](#액세스-포인트-설정)
      - [저장된 Wi-Fi 네트워크 초기화](#저장된-wi-fi-네트워크-초기화)
      - [Wi-Fi 네트워크 제거](#wi-fi-네트워크-제거)
    - [기기별 Wi-Fi 설정 (Device Specific Wi-Fi Settings)](#기기별-wi-fi-설정-device-specific-wi-fi-settings)
      - [로밍 임계값 조회](#로밍-임계값-조회)
      - [로밍 델타값 조회](#로밍-델타값-조회)
      - [Wi-Fi 주파수 대역 조회](#wi-fi-주파수-대역-조회)
      - [Wi-Fi 국가 코드 조회](#wi-fi-국가-코드-조회)


## 요구 사항 (Requirements)

*   **MonoAndroid**: 7.0 이상
*   **예제 컴파일 기준**: C# 7.3, Visual Studio 2017 15.7 이상

## 설치 방법 (Installation)

### 1. NuGet 패키지 설치

Visual Studio의 NuGet 패키지 관리자에서 `M3Mobile.M3Sdk.Xamarin`을 검색하여 설치하거나, 패키지 관리자 콘솔에서 다음 명령을 실행합니다.

```powershell
Install-Package M3Mobile.M3Sdk.Xamarin -Version 2.5.0
```

NuGet 패키지 페이지는 문서 상단의 배포 링크에서 확인할 수 있습니다.

### 2. 패키지 참조 확인

프로젝트 파일에서 다음과 같은 패키지 참조를 확인할 수 있습니다.

```xml
<PackageReference Include="M3Mobile.M3Sdk.Xamarin" Version="2.5.0" />
```

## 기본 사용법 (Basic Usage)

Xamarin용 SDK는 Android `Context`를 사용하여 인스턴스를 생성합니다. 애플리케이션에서 하나의 인스턴스를 생성해 재사용하는 방식을 권장합니다.

### API 접근

기본 API는 `M3Mobile.Create(...)`가 반환하는 `IM3Sdk` 인스턴스에서 호출합니다. 설정을 저장하고 일괄 적용하는 방법은 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고하세요.

```csharp
using Android.App;
using M3Sdk.Xamarin;

// 예시: 비행기 모드 켜기
IM3Sdk m3 = M3Mobile.Create(Application.Context);
m3.TurnOnAirplaneMode();
```

사용이 끝난 뒤에는 `Dispose()`를 호출하여 스캔 리스너와 내부 연결을 정리할 수 있습니다.

```csharp
m3.Dispose();
```

### 비동기 조회 및 콜백

값을 반환하는 일부 StartUp/ScanEmul 조회 API는 `Task` 기반 비동기 메서드와 콜백 메서드를 함께 제공합니다. `Async` 메서드는 `CancellationToken` 오버로드도 제공합니다.

콜백 메서드는 `M3RequestCallback<T>` delegate를 사용합니다. 성공 시 `error`는 `null`이고, 실패 시 `result`는 기본값이며 `error`에 예외가 전달됩니다. 콜백 요청은 `IM3Cancelable`을 반환하며, `Cancel()`, `IsCancellationRequested`, `Dispose()`를 제공합니다. 취소된 콜백 요청은 이후 콜백을 호출하지 않습니다.

```csharp
using System.Threading;
using M3Sdk.Xamarin;

CancellationToken cancellationToken = CancellationToken.None;

// Task 기반 조회
string serialNumber = await m3.GetSerialNumberAsync();
string serialNumberWithCancel = await m3.GetSerialNumberAsync(cancellationToken);

// 콜백 기반 조회
IM3Cancelable request = m3.GetSerialNumber((result, error) =>
{
    if (error != null)
        return;

    string value = result;
});

request.Cancel();
request.Dispose();
```

### API 그룹 접근

루트 `IM3Sdk` 인스턴스에서 바로 호출할 수도 있고, 기능별 그룹 속성을 통해 호출할 수도 있습니다.

```csharp
using System.Collections.Generic;
using M3Sdk.Xamarin.ScanEmul;

m3.StartUp.SetWifiCountry("KR");
m3.ScanEmul.SetScannerReadMode(ReadMode.Multiple);
m3.AppCenter.SetKeepAdminModeOnSleep(true);

string ntpServer = m3.Time.GetNtpServer();
IList<string> usbModes = m3.Usb.GetCurrentUsbModes();
int roamingDelta = m3.Wifi.GetRoamingDelta();
```

`IM3Sdk`는 `StartUp`, `ScanEmul`, `KeyTool`, `AppCenter`, `Time`, `Wifi`, `Usb` 그룹을 제공합니다. 각 그룹의 타입은 `IStartUpApi`, `IScanEmulApi`, `IKeyToolApi`, `IAppCenterApi`, `ITimeApi`, `IWifiApi`, `IUsbApi`입니다. `M3Mobile.Create(...)`는 공개 루트 구현체 `M3Sdk`를 `IM3Sdk`로 반환하며, 그룹 구현체는 `StartUpApi`, `ScanEmulApi`, `KeyToolApi`, `AppCenterApi`, `TimeApi`, `WifiApi`, `UsbApi`입니다. `ScanEmul` 그룹은 내부 스캔 연결을 정리하기 위해 `IDisposable`을 구현합니다. 루트 `IM3Sdk.Dispose()`를 호출하면 함께 정리됩니다.

### Strict Mode 및 예외 처리

M3 SDK는 특정 API 호출이 (장치 지원 또는 앱 버전과 같은) 조건을 충족하지 못할 때의 동작 방식에 영향을 미치는 **Strict Mode**를 제공합니다.

**작동 방식:**

*   **활성화된 경우**: Strict Mode가 활성화되면, Java/Kotlin SDK의 다음 조건 구조에 대응되는 API 호출은 조건이 충족되지 않을 경우 예외를 발생시킵니다.
    *   `@SupportedModels`: 해당 API를 이용 가능한 장치 모델들을 명시합니다.
    *   `@UnsupportedModels`: 해당 API 이용이 불가능한 장치 모델들을 명시합니다.
    *   `@RequiresStartUp`: 해당 API를 이용하기 위해서는 특정 버전 이상의 StartUp이 설치되어 있어야 함을 나타냅니다.
    *   `@RequiresScanEmul`: 해당 API를 이용하기 위해서는 특정 버전 이상의 ScanEmul이 설치되어 있어야 함을 나타냅니다.

    발생할 수 있는 예외는 다음과 같습니다.
    *   `UnsupportedDeviceModelException`: 지원되지 않는 장치 모델에서 API가 호출될 경우 발생합니다.
    *   `KeyToolAppUnavailableException`: API에 필요한 KeyTool 앱이 설치되어 있지 않거나 앱에서 확인할 수 없을 때 발생합니다. KeyTool 호출은 단방향 broadcast이므로 이 검사는 Strict Mode 설정과 관계없이 수행됩니다.

    *   `UnsatisfiedVersionException`: 설치된 StartUp, ScanEmul, AppCenter 또는 KeyTool 앱 버전이 API 요구 버전보다 낮을 때 발생합니다. AppCenter Kiosk 및 `com.m3.keytoolsl20` 기반 KeyTool API의 버전 검사는 Strict Mode 설정과 관계없이 항상 수행됩니다.

*   **비활성화된 경우**: 이 모드에서는 필요한 조건을 충족하지 못하는 API 호출은 **자동으로 무시**됩니다. 예외가 발생하지 않으므로 애플리케이션은 중단 없이 계속 실행됩니다.

**Strict Mode 활성화:**

Strict Mode는 기본적으로 비활성화 상태입니다.

Strict Mode를 활성화하려면 애플리케이션의 `AndroidManifest.xml` 파일 내 `<application>` 태그 안에 다음 `<meta-data>` 태그를 추가하세요.

```xml
<application ...>
    <meta-data
        android:name="M3_STRICT_MODE"
        android:value="true" />
</application>
```

개발 및 테스트 중에는 잠재적인 문제를 조기에 발견하기 위해 Strict Mode를 활성화하는 것이 좋습니다. 프로덕션 환경에서는 애플리케이션의 오류 처리 전략에 따라 자동 무시 또는 명시적인 예외 처리 중 어떤 것이 더 적합한지 고려하세요.


**브로드캐스트 요청 공통 예제**

SDK 메서드를 거치지 않고 브로드캐스트를 보낼 때는 각 API의 `브로드캐스트 요청` 표에 나온 action, target package, typed extra를 다음 형식에 대입합니다. AirWatch, SOTI 등 MDM 콘솔에서는 동일 값을 각 Broadcast 입력 필드에 설정하세요.

```csharp
// Implicit broadcast
var implicitRequest = new Intent("ACTION_FROM_THIS_MANUAL");
implicitRequest.PutExtra("extra_key", "extra_value");
context.SendBroadcast(implicitRequest);

// Explicit broadcast
var explicitRequest = new Intent("ACTION_FROM_THIS_MANUAL");
explicitRequest.SetPackage("TARGET_PACKAGE_FROM_THIS_MANUAL");
explicitRequest.PutExtra("extra_key", true);
context.SendBroadcast(explicitRequest);
```
---

### StartUp 설정 저장 및 적용

새 연동에는 다음 방식을 권장합니다.

- **설정을 모아 적용할 때**는 `config.save`로 설정을 각각 저장하고, 준비가 끝나면 `config.apply`를 한 번 보냅니다. SDK에서는 Kotlin의 `saveStartUpConfig` / `applyStartUpConfig` 또는 C#의 `SaveStartUpConfig` / `ApplyStartUpConfig`를 사용합니다.
- **개별 시스템 작업을 요청할 때**는 해당 기능이 지원하는 `system` 브로드캐스트에 `setting`과 필요한 Bundle 값을 담아 보냅니다.

**레거시 호환**이 필요한 기존 연동에서는 `config`를 사용합니다.

이 매뉴얼은 **M3SDK 2.5.0** 기준입니다. 저장 및 적용 API를 쓰려면 **StartUp V6.10.0 이상**이 필요합니다. StartUp 버전이 낮거나 확인할 수 없으면 SDK는 strict mode 설정과 관계없이 전송 전에 `UnsatisfiedVersionException`을 발생시킵니다. 개별 기능의 지원 여부는 단말 모델과 StartUp 버전에 따릅니다.

아래 예제에서는 미디어 음량 4와 열린 Wi-Fi 알림 끄기를 저장합니다. 저장 직후에는 단말 값이 유지되고, 적용을 한 번 요청하면 두 설정이 반영됩니다. 뒤의 기능별 저장 예제에서 Android의 `sdk`와 Xamarin의 `config`는 이와 같은 방식으로 가져옵니다.

StartUp V6.10.0에서 기존 적용 명령 `config.fin`과 새 적용 명령 `config.apply`는 같은 적용 경로를 사용합니다. 적용할 때 앱 화면, OEMConfig, 다른 SDK 호출자가 저장한 작업도 함께 실행될 수 있습니다. 다시 적용하면 저장 목록을 다시 실행합니다. 단말 설정에서 실제 적용 결과를 확인합니다.

```csharp
using Android.App;
using Android.OS;
using M3Sdk.Xamarin;

using (IM3Sdk sdk = M3Mobile.Create(Application.Context))
using (var volume = new Bundle())
using (var notification = new Bundle())
{
    var config = ((M3Sdk.Xamarin.M3Sdk)sdk).StartUpConfig;

    volume.PutInt("volume_media", 4);
    config.SaveStartUpConfig("volume", volume);

    notification.PutInt("value", 0);
    config.SaveStartUpConfig("wifi_open_noti", notification);

    config.ApplyStartUpConfig();
}
```

**브로드캐스트 요청** (`config.save` → `config.apply`, 저장 후 적용)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Action**: `com.android.server.startupservice.config.apply`
*   **Target package**: `com.m3.startup`

아래 요청을 순서대로 대상 패키지 `com.m3.startup`에 전송합니다. 처음 두 요청은 값을 저장합니다. 마지막 요청에서 저장된 설정을 적용합니다.

| 순서 | Action | Extra |
| --- | --- | --- |
| 1. 미디어 볼륨 저장 | `com.android.server.startupservice.config.save` | `setting` (String) = `volume`, `volume_media` (Int) = `4` |
| 2. Wi-Fi 알림 설정 저장 | `com.android.server.startupservice.config.save` | `setting` (String) = `wifi_open_noti`, `value` (Int) = `0` |
| 3. 저장한 설정 일괄 적용 | `com.android.server.startupservice.config.apply` | 없음 |

## API

### Airplane Mode API

장치의 비행기 모드를 제어합니다.

#### 비행기 모드 켜기

비행기 모드를 켭니다.

*   **필요 StartUp 버전**: `6.3.7` 이상

```csharp
m3.TurnOnAirplaneMode();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `airplane` |
| `airplane` | `Boolean` | O | `true` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("etc_airplane", 1);
    config.SaveStartUpConfig("etc", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `etc` |
| `etc_airplane` | `Int` | O | `0` 끄기, `1` 켜기 |

#### 비행기 모드 끄기

비행기 모드를 끕니다.

*   **필요 StartUp 버전**: `6.3.7` 이상

```csharp
m3.TurnOffAirplaneMode();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `airplane` |
| `airplane` | `Boolean` | O | `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

[비행기 모드 켜기](#비행기-모드-켜기)에서 비행기 모드를 끄도록 저장하는 방법도 확인할 수 있습니다.

---

### App API

애플리케이션을 설치하거나 특정 패키지를 활성화/비활성화하고, 앱 실행 및 화면 고정을 제어합니다.

#### 로컬 APK 설치

로컬 파일 경로에서 APK를 설치합니다. 기존 1인자 overload는 원래 동작을 유지합니다.
추가 overload로 동일 `versionCode` APK 재설치와 설치 성공 후 대상 앱 실행을 선택할 수 있습니다.

*   **필요 StartUp 버전**:
    *   경로만 전달: `6.2.14` 이상
    *   `allowSameVersionUpdate`: `6.8.1` 이상
    *   `launchAfterInstall`: `6.8.2` 이상
*   **매개변수**:
    *   `filePath` (string): 설치할 .apk 파일의 절대 경로입니다.
    *   `allowSameVersionUpdate` (bool): APK `versionCode`가 설치된 앱과 같을 때 재설치합니다.
    *   `launchAfterInstall` (bool): 설치에 성공한 경우에만 설치된 앱을 실행합니다.

```csharp
m3.InstallLocalApk(filePath);
m3.InstallLocalApk(filePath, allowSameVersionUpdate: true);
m3.InstallLocalApk(
    filePath,
    allowSameVersionUpdate: true,
    launchAfterInstall: true);
```

StartUp 6.8.1에서 동일 버전 재설치만 필요하면 2인자 overload를 사용합니다.
3인자 overload는 `launchAfterInstall`이 `false`여도 항상 StartUp 6.8.2 이상이 필요합니다.

**브로드캐스트 요청** (`system`)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `apk_install` |
| `type` | `Int` | O | `0` |
| `path` | `String` | O | APK 절대 경로 |
| `allow_same_version_update` | `Boolean` | X | 동일 versionCode 재설치 여부 |
| `launch_after_install` | `Boolean` | X | 설치 성공 후 실행 여부 |

두 선택 extra는 생략하면 `false`로 처리합니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 원격 APK 설치

원격 URL에서 APK를 다운로드하여 설치합니다. 로컬 APK 설치와 동일하게 동일 버전 재설치와
설치 후 실행 옵션을 제공합니다.

*   **필요 StartUp 버전**:
    *   URL만 전달: `6.2.14` 이상
    *   `allowSameVersionUpdate`: `6.8.1` 이상
    *   `launchAfterInstall`: `6.8.2` 이상
*   **매개변수**:
    *   `url` (string): APK 파일의 URL입니다.
    *   `allowSameVersionUpdate` (bool): APK `versionCode`가 설치된 앱과 같을 때 재설치합니다.
    *   `launchAfterInstall` (bool): 설치에 성공한 경우에만 설치된 앱을 실행합니다.

```csharp
m3.InstallRemoteApk(url);
m3.InstallRemoteApk(url, allowSameVersionUpdate: true);
m3.InstallRemoteApk(
    url,
    allowSameVersionUpdate: true,
    launchAfterInstall: true);
```

APK 설치 요청은 단방향 broadcast입니다. 정상 반환은 M3SDK가 요청을 보냈다는 의미이며,
다운로드·설치·실행 성공을 보장하지 않습니다. StartUp은 `PackageInstaller`가 성공을 반환하고
설치된 package name을 제공한 경우에만 앱을 실행합니다. 다운로드나 설치 실패, package name 누락,
동일 버전 설치 생략 시에는 앱을 실행하지 않습니다. StartUp 알림과 로그, 설치된 패키지 및
실행 화면을 확인하세요.

**브로드캐스트 요청** (`system`)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `apk_install` |
| `type` | `Int` | O | `1` |
| `url` | `String` | O | APK 다운로드 URL |
| `allow_same_version_update` | `Boolean` | X | 동일 versionCode 재설치 여부 |
| `launch_after_install` | `Boolean` | X | 설치 성공 후 실행 여부 |

두 선택 extra는 생략하면 `false`로 처리합니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 애플리케이션 활성화

지정된 애플리케이션 패키지를 활성화합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **매개변수**:
    *   `packageName` (string): 활성화할 애플리케이션의 패키지 이름입니다.

```csharp
m3.EnableApp(packageName);
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `application` |
| `package_name` | `String` | O | 대상 앱 패키지 |
| `enable` | `Boolean` | O | `true` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 애플리케이션 비활성화

지정된 애플리케이션 패키지를 비활성화합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **매개변수**:
    *   `packageName` (string): 비활성화할 애플리케이션의 패키지 이름입니다.

```csharp
m3.DisableApp(packageName);
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `application` |
| `package_name` | `String` | O | 대상 앱 패키지 |
| `enable` | `Boolean` | O | `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 애플리케이션 실행

지정된 애플리케이션 패키지를 활성화한 뒤 실행합니다.

*   **필요 StartUp 버전**: `6.8.0` 이상
*   **매개변수**:
    *   `packageName` (string): 활성화하고 실행할 애플리케이션의 패키지 이름입니다.
*   **참고**:
    *   이 API는 앱을 실행하기 전에 패키지를 자동으로 활성화합니다. `EnableApp`을 먼저 호출할 필요가 없습니다.
    *   `EnableApp`은 패키지 활성화만 수행하며 앱을 실행하지 않습니다.

```csharp
m3.RunApp(packageName);
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `application` |
| `package_name` | `String` | O | 대상 앱 패키지 |
| `enable` | `Boolean` | O | `true` |
| `auto_run` | `Boolean` | O | `true` |
| `pin_app` | `Boolean` | O | `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 애플리케이션 실행 및 고정

지정된 애플리케이션 패키지를 활성화한 뒤 실행하고 화면에 고정합니다.

*   **필요 StartUp 버전**: `6.8.0` 이상
*   **매개변수**:
    *   `packageName` (string): 활성화, 실행, 고정할 애플리케이션의 패키지 이름입니다.
*   **사용 전제**:
    *   OS/StartUp 환경에서 Screen Pinning 기능이 활성화되어 있어야 합니다.
*   **참고**:
    *   이 API는 앱을 실행하고 고정하기 전에 패키지를 자동으로 활성화합니다. `EnableApp`을 먼저 호출할 필요가 없습니다.
    *   StartUp 6.8.0은 앱 고정 해제용 SDK API 또는 broadcast API를 제공하지 않습니다. 고정된 앱에서 수동으로 빠져나오려면 홈 버튼을 10회 연속으로 누르세요.

```csharp
m3.RunAndPinApp(packageName);
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `application` |
| `package_name` | `String` | O | 대상 앱 패키지 |
| `enable` | `Boolean` | O | `true` |
| `auto_run` | `Boolean` | O | `true` |
| `pin_app` | `Boolean` | O | `true` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.



---

### Device API

볼륨, 디스플레이, 진동 등 다양한 장치 설정을 제어합니다.

#### 미디어 볼륨 설정

미디어 볼륨을 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **범위**: 0 ~ 15
*   **매개변수**:
    *   `value` (int): 설정할 볼륨 레벨입니다.

```csharp
m3.SetMediaVolume(value);
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `volume` |
| `volume_media` | `Int` | O | SDK에 전달한 볼륨 값 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

해당 음량만 저장합니다. 함께 저장하지 않은 음량은 적용 시점의 단말 값을 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("volume_media", 4);
    config.SaveStartUpConfig("volume", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `volume` |
| `volume_media` | `Int` | O | 해당 음량 단계. 예: `4` |

#### 벨소리 볼륨 설정

벨소리 볼륨을 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **범위**:
    *   0 ~ 15: 모델 `SL10`, `SL10K`, `SL20`, `SL20K`, `SL20P`, `SL25`, `PC10`
    *   0 ~ 7: 그 외 모든 모델
*   **매개변수**:
    *   `value` (int): 설정할 볼륨 레벨입니다.

```csharp
m3.SetRingtoneVolume(value);
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `volume` |
| `volume_ringtone` | `Int` | O | SDK에 전달한 볼륨 값 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

해당 음량만 저장합니다. 함께 저장하지 않은 음량은 적용 시점의 단말 값을 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("volume_ringtone", 3);
    config.SaveStartUpConfig("volume", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `volume` |
| `volume_ringtone` | `Int` | O | 해당 음량 단계. 예: `3` |

#### 알림 볼륨 설정

알림 볼륨을 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **범위**: `SetRingtoneVolume`과 동일
*   **매개변수**:
    *   `value` (int): 설정할 볼륨 레벨입니다.

```csharp
m3.SetNotificationVolume(value);
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `volume` |
| `volume_notification` | `Int` | O | SDK에 전달한 볼륨 값 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

해당 음량만 저장합니다. 함께 저장하지 않은 음량은 적용 시점의 단말 값을 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("volume_notification", 3);
    config.SaveStartUpConfig("volume", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `volume` |
| `volume_notification` | `Int` | O | 해당 음량 단계. 예: `3` |

#### 알람 볼륨 설정

알람 볼륨을 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **범위**:
    *   0 ~ 15: 모델 `SL10`, `SL10K`, `SL20`, `SL20K`, `SL20P`, `PC10`
    *   0 ~ 7: 그 외 모든 모델
*   **매개변수**:
    *   `value` (int): 설정할 볼륨 레벨입니다.

```csharp
m3.SetAlarmVolume(value);
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `volume` |
| `volume_alarm` | `Int` | O | SDK에 전달한 볼륨 값 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

해당 음량만 저장합니다. 함께 저장하지 않은 음량은 적용 시점의 단말 값을 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("volume_alarm", 4);
    config.SaveStartUpConfig("volume", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `volume` |
| `volume_alarm` | `Int` | O | 해당 음량 단계. 예: `4` |

#### 진동 모드 활성화

진동 모드를 활성화합니다. 이 기능을 사용하면 벨소리와 알림 볼륨이 0으로 설정됩니다.

*   **필요 StartUp 버전**: `6.2.14` 이상

```csharp
m3.EnableVibrationMode();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `volume` |
| `volume_vibrator` | `Boolean` | O | `true` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutBoolean("volume_vibrator", true);
    config.SaveStartUpConfig("volume", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `volume` |
| `volume_vibrator` | `Boolean` | O | `true` 켜기, `false` 끄기 |

#### 진동 모드 비활성화

진동 모드를 비활성화합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상

```csharp
m3.DisableVibrationMode();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `volume` |
| `volume_vibrator` | `Boolean` | O | `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

[진동 모드 활성화](#진동-모드-활성화)에서 진동을 끄도록 저장하는 방법도 확인할 수 있습니다.

#### 디스플레이 설정

디스플레이 설정을 구성합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **매개변수**:
    *   `displaySetting` (DisplaySetting): 디스플레이 설정 정보를 담은 객체입니다.

```csharp
using System;
using M3Sdk.Xamarin.Startup;

var displaySetting = new DisplaySetting(
    enableAutoBrightness: false,
    brightness: 180,
    enableAutoRotate: true,
    rotateForce: RotateForce.Automatic,
    enableScreenLock: true,
    sleepMode: SleepMode.Minutes5,
    policyControl: PolicyControl.Default,
    showBatteryPercentage: true,
    screenSaverMode: ScreenSaverMode.Never,
    screenSaverComponent: "");

m3.SetDisplaySetting(displaySetting);
```

`DisplaySetting`에서 사용하는 주요 enum은 다음과 같습니다.

*   `SleepMode`: `Seconds15`, `Seconds30`, `Minutes1`, `Minutes2`, `Minutes5`, `Minutes10`, `Minutes30`, `Never`
*   `RotateForce`: `Default`, `Automatic`, `Landscape`, `LandscapeReverse`, `LandscapeSensor`, `Portrait`, `PortraitReverse`, `PortraitSensor`
*   `PolicyControl`: `HideStatusBar`, `HideNavigationBar`, `HideSystemBar`, `Default`
*   `ScreenSaverMode`: `WhileCharging`, `WhileDocked`, `WhileChargingOrDocked`, `Never`

`DisplaySetting`은 `EnableAutoBrightness`, `Brightness`, `EnableAutoRotate`, `RotateForce`, `EnableScreenLock`, `SleepMode`, `PolicyControl`, `ShowBatteryPercentage`, `ScreenSaverMode`, `ScreenSaverComponent` 속성을 제공합니다.

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `display` |
| `display_auto_brightness` | `Boolean` | X | 자동 밝기 |
| `display_brightness_step` | `Int` | X | `1..255` |
| `display_auto_rotate` | `Boolean` | X | 자동 회전 |
| `display_rotate_force` | `Int` | X | `0..7` |
| `display_disable_screen_lock` | `Boolean` | X | 화면 잠금 비활성화 여부 |
| `display_sleep` | `Int` | X | 화면 꺼짐 시간(ms) 또는 `2147483647` |
| `display_policy_control` | `Int` | X | `1..4` |
| `display_battery_percentage` | `Int` | X | 표시 `1`, 숨김 `2` |
| `display_screensaver_mode` | `Int` | X | `0..3` |
| `display_screensaver_component` | `String` | X | component name |

`setting` 외 extra는 변경할 항목만 보냅니다. 생략한 항목은 현재 시스템 값을 유지합니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

변경할 필드를 하나 이상 보내면 적용 시점의 디스플레이 설정에 합쳐집니다. 저장 요청에는 회전 키 `display_rotate_degree`를 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("display_sleep", 30000);
    config.SaveStartUpConfig("display", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `display` |
| `display_auto_brightness` | `Boolean` | X | 자동 밝기 |
| `display_brightness_step` | `Int` | X | 밝기 단계 `1..255` |
| `display_auto_rotate` | `Boolean` | X | 자동 회전 |
| `display_rotate_degree` | `Int` | X | 센서 회전 `0` 유지, `1` 사용, `2` 사용 안 함 |
| `display_disable_screen_lock` | `Boolean` | X | 화면 잠금 사용 안 함 |
| `display_sleep` | `Int` | X | 화면 꺼짐 시간(ms). `30000`은 30초 |
| `display_policy_control` | `Int` | X | 시스템 UI 표시 정책 `1..4` |
| `display_navigation_bar` | `Int` | X | `0` 유지, `1` 표시, `2` 숨김 |
| `display_battery_percentage` | `Int` | X | `1` 표시, `2` 숨김 |
| `display_screensaver_mode` | `Int` | X | 화면 보호기 모드 `0..3` |
| `display_screensaver_component` | `String` | X | 화면 보호기 컴포넌트 이름 |

#### 시리얼 번호 조회

장치의 시리얼 번호를 조회합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **반환값**: 시리얼 번호 문자열입니다.

```csharp
using System;
using System.Threading;
using M3Sdk.Xamarin;

CancellationToken cancellationToken = CancellationToken.None;

// Task
string serialNumber = await m3.GetSerialNumberAsync();
string serialNumberWithCancel = await m3.GetSerialNumberAsync(cancellationToken);

// Callback
IM3Cancelable request = m3.GetSerialNumber((result, error) =>
{
    if (error != null)
        return;

    string serialNumberFromCallback = result;
});
```

**브로드캐스트 요청** (`system`)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `get_serial` |

*   **Response action**: `com.android.server.startupservice.system.response`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `get_serial` | `String` | 시리얼 번호 |

> 일반 MDM 웹 콘솔은 응답 Broadcast를 수신하지 못할 수 있습니다. 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션을 사용하세요.


#### 상태 표시줄 확장 잠금

상태 표시줄 확장을 잠급니다. 잠긴 경우 사용자는 상태 표시줄을 아래로 내려 알림이나 빠른 설정을 볼 수 없습니다.

*   **필요 StartUp 버전**: `6.4.12` 이상

```csharp
m3.LockStatusBarExpansion();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `status_bar` |
| `prevent` | `Boolean` | O | `true` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 상태 표시줄 확장 잠금 해제

상태 표시줄 확장을 잠금 해제합니다.

*   **필요 StartUp 버전**: `6.4.12` 이상

```csharp
m3.UnlockStatusBarExpansion();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `status_bar` |
| `prevent` | `Boolean` | O | `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### Bluetooth MAC 주소 조회

장치의 Bluetooth MAC 주소를 조회합니다.

*   **지원 모델**: 전체 모델
*   **필요 StartUp 버전**: `6.5.31` 이상 (UL30), `6.5.35` 이상 (기타 모델)
*   **반환값**: Bluetooth MAC 주소 문자열입니다 (형식: XX:XX:XX:XX:XX:XX).

```csharp
using System;
using System.Threading;
using M3Sdk.Xamarin;

CancellationToken cancellationToken = CancellationToken.None;

// Task
string bluetoothMac = await m3.GetBluetoothMacAsync();
string bluetoothMacWithCancel = await m3.GetBluetoothMacAsync(cancellationToken);

// Callback
IM3Cancelable request = m3.GetBluetoothMac((result, error) =>
{
    if (error != null)
        return;

    string bluetoothMacFromCallback = result;
});
```

**브로드캐스트 요청** (`system`)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `get_bluetooth_mac` |

*   **Response action**: `com.android.server.startupservice.system.response`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `get_bluetooth_mac` | `String` | Bluetooth MAC 주소 |

> 일반 MDM 웹 콘솔은 응답 Broadcast를 수신하지 못할 수 있습니다. 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션을 사용하세요.

#### 위치 설정

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

StartUp의 Android 10 이상용 화면은 `0`과 `3`을 제공합니다. 즉시 적용하려면 StartUp V6.10.0에서 `system`과 `setting=location`을 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("location_mode", 3);
    config.SaveStartUpConfig("location", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `location` |
| `location_mode` | `Int` | O | `0` 끄기, `1` 기기만, `2` 배터리 절약, `3` 높은 정확도 |

#### 기본 홈 앱 설정

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

설치된 홈 앱의 컴포넌트 이름으로 예제 값을 바꿉니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("launcher_default", "com.example.home/.HomeActivity");
    config.SaveStartUpConfig("launcher", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `launcher` |
| `launcher_default` | `String` | O | `package/activity` 형식의 홈 앱 컴포넌트 |

#### 키보드 표시 및 지정 입력기

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

변경할 필드를 하나 이상 보냅니다. `keyboard_default`는 지정 목록을 저장합니다. 화면 키보드 표시 모드는 입력기 앱의 활성화 상태와 별개로 동작합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutBoolean("keyboard_virtual", true);
    config.SaveStartUpConfig("keyboard", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `keyboard` |
| `keyboard_virtual` | `Boolean` | X | 물리 키보드 연결 중 화면 키보드 표시 설정 |
| `keyboard_soft_keyboard_visibility` | `Int` | X | `0` 유지, `1` 자동 표시, `2` 숨김 |
| `keyboard_notification_control` | `Int` | X | 표시 모드의 기존 호환 키. 새 표시 키가 있으면 새 키 우선 |
| `keyboard_default` | `String[]` | X | 저장할 지정 입력기 목록 |

#### Bluetooth 상태 설정

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

단말에서 지원하는 Bluetooth 상태 값을 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("etc_bluetooth", 1);
    config.SaveStartUpConfig("etc", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `etc` |
| `etc_bluetooth` | `Int` | O | `0` 유지, `1` 켜기, `2` 끄기 |

#### 터치 모드 설정

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

예제의 `1000`은 해당 입력값을 지원하는 모델에서 사용합니다. 단말 모델별 지원값을 확인합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("etc_touch_mode", 1000);
    config.SaveStartUpConfig("etc", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `etc` |
| `etc_touch_mode` | `Int` | O | 단말의 터치 모드 설정값 |

#### 설치 및 초기 설정 옵션

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

변경할 옵션만 보냅니다. 설치와 설정 마법사 관련 동작은 단말 정책과 OS에 따릅니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutBoolean("etc_setup_after_reboot", true);
    config.SaveStartUpConfig("etc", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `etc` |
| `etc_unknown` | `Boolean` | X | 출처를 알 수 없는 앱 설치 관련 시스템 설정 |
| `etc_setup_after_reboot` | `Boolean` | X | 재부팅 후 StartUp 설정 실행 여부 |
| `etc_bypass_setup_wizard` | `Boolean` | X | 설정 마법사 건너뛰기 옵션 |

---

### Language API

시스템 언어 설정을 제어합니다.

#### 언어 설정

장치의 시스템 언어와 국가를 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **매개변수**:
    *   `language` (string): 언어 코드 (예: "en", "ko").
    *   `country` (string): 국가 코드 (예: "US", "KR").

```csharp
m3.SetLanguage("ko", "KR");
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `language` |
| `language_value` | `String` | O | `language-country` 형식, 예: `ko-KR` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("language_value", "ko-KR");
    config.SaveStartUpConfig("language", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `language` |
| `language_value` | `String` | O | 언어-국가 코드. 예: `ko-KR` |

---

### Network API

모바일 네트워크 설정을 구성합니다.

#### APN 설정

APN(Access Point Name) 구성을 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **매개변수**:
    *   `apn` (Apn): 네트워크 설정 정보를 담고 있는 `Apn` 객체입니다. `Apn.CreateBuilder()`를 사용하여 생성할 수 있습니다.

```csharp
using M3Sdk.Xamarin.Startup;

var apn = Apn.CreateBuilder()
    .SetName("M3")
    .SetUrl("internet")
    .SetMcc("450")
    .SetMnc("08")
    .SetType("default")
    .Build();

m3.SetApn(apn);
```

`Apn`은 생성자 또는 `Apn.Builder`로 생성할 수 있으며, 기본 속성은 `Name`, `Url`, `Mcc`, `Mnc`, `Type`입니다. 선택 값으로 `Proxy`, `Port`, `User`, `Password`, `Server`, `Mmsc`, `MmsProxy`, `MmsPort`, `AuthType`, `Protocol`, `Roaming`, `Mvno`, `MvnoValue`를 설정할 수 있습니다. 빌더 메서드는 `SetName`, `SetUrl`, `SetMcc`, `SetMnc`, `SetType`, `SetProxy`, `SetPort`, `SetUser`, `SetPassword`, `SetServer`, `SetMmsc`, `SetMmsProxy`, `SetMmsPort`, `SetAuthType`, `SetProtocol`, `SetRoaming`, `SetMvno`, `SetMvnoValue`, `Build`입니다.

**브로드캐스트 요청** (`config`, 레거시, 저장 후 `config.fin`에서 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

<a id="startup-apn-fields"></a>

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `apn` |
| `apn_name` | `String` | O | APN 이름 |
| `apn_url` | `String` | O | APN URL |
| `apn_mcc` | `String` | O | MCC |
| `apn_mnc` | `String` | O | MNC |
| `apn_type` | `String` | O | APN type |
| `apn_proxy` | `String` | X | Proxy |
| `apn_port` | `String` | X | Port |
| `apn_user` | `String` | X | User |
| `apn_password` | `String` | X | Password |
| `apn_server` | `String` | X | Server |
| `apn_mmsc` | `String` | X | MMSC |
| `apn_mms_proxy` | `String` | X | MMS proxy |
| `apn_mms_port` | `String` | X | MMS port |
| `apn_auth_type` | `Int` | X | Auth type |
| `apn_protocol` | `Int` | X | Protocol |
| `apn_roaming` | `Int` | X | Roaming protocol |
| `apn_mvno` | `Int` | X | MVNO type |
| `apn_mvno_value` | `String` | X | MVNO value |

선택 `String` extra는 생략하면 `null`, 선택 `Int` extra는 생략하면 `0`으로 처리합니다.

설정 요청 직후 `com.android.server.startupservice.config.fin` Broadcast를 추가로 보내야 합니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

예제의 값은 통신사가 제공한 정보로 바꿉니다. 서로 다른 APN 요청을 여러 건 저장할 수 있습니다. 즉시 적용하려면 StartUp V6.10.0에서 `system`과 `setting=apn`을 사용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("apn_name", "Example APN");
    extras.PutString("apn_url", "internet");
    extras.PutString("apn_mcc", "450");
    extras.PutString("apn_mnc", "08");
    extras.PutString("apn_type", "default");
    config.SaveStartUpConfig("apn", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `apn` |

APN 필드의 키, 타입과 필수 여부는 위의 [APN 입력표](#startup-apn-fields)를 참고합니다.

#### NFC 활성화

NFC(Near Field Communication)를 활성화합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **필요 Android 버전**: Android 11 (R) 이상

```csharp
m3.EnableNfc();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `nfc` |
| `nfc_on` | `Boolean` | O | `true` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

변경할 필드를 하나 이상 보냅니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutBoolean("nfc_on", true);
    config.SaveStartUpConfig("nfc", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `nfc` |
| `nfc_on` | `Boolean` | X | `true` 켜기, `false` 끄기 |
| `nfc_beam` | `Boolean` | X | 지원 단말의 Android Beam 상태 |

#### NFC 비활성화

NFC(Near Field Communication)를 비활성화합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **필요 Android 버전**: Android 11 (R) 이상

```csharp
m3.DisableNfc();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `nfc` |
| `nfc_on` | `Boolean` | O | `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

[NFC 활성화](#nfc-활성화)에서 NFC를 끄도록 저장하는 방법도 확인할 수 있습니다.

---

### Permission API

애플리케이션의 런타임 권한을 부여하거나 취소합니다.

#### 권한 부여

대상 애플리케이션 패키지에 특정 런타임 권한을 부여합니다.

*   **필요 StartUp 버전**: `6.4.17` 이상
*   **매개변수**:
    *   `packageName` (string): 애플리케이션의 패키지 이름입니다.
    *   `permission` (string): 부여할 권한의 전체 이름입니다 (예: `android.permission.CAMERA`).

```csharp
m3.GrantPermission("com.example.app", "android.permission.CAMERA");
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `permission` |
| `package` | `String` | O | 대상 앱 패키지 |
| `permission` | `String` | O | Android permission |
| `permission_mode` | `Int` | O | `1` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 권한 취소

대상 애플리케이션 패키지에서 특정 런타임 권한을 취소합니다.

*   **필요 StartUp 버전**: `6.4.17` 이상
*   **매개변수**:
    *   `packageName` (string): 애플리케이션의 패키지 이름입니다.
    *   `permission` (string): 취소할 권한의 전체 이름입니다.

```csharp
m3.RevokePermission("com.example.app", "android.permission.CAMERA");
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `permission` |
| `package` | `String` | O | 대상 앱 패키지 |
| `permission` | `String` | O | Android permission |
| `permission_mode` | `Int` | O | `2` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### <a id="allow-project-media"></a>애플리케이션 PROJECT_MEDIA 허용

설치된 화면 캡처 애플리케이션에 Android `PROJECT_MEDIA` AppOps를 허용합니다. 호출자가
패키지명을 전달하므로 DroidVNC-NG에 한정되지 않습니다.

*   **필요 StartUp 버전**: `6.8.4` 이상
*   **지원 모델**: 현재 `SM24`에서 `Success`를 반환하며, 다른 모델은 `UnsupportedDevice`를 반환합니다.
*   **매개변수**: `packageName`은 이미 설치된 애플리케이션의 정확한 패키지명입니다.

```csharp
ProjectMediaResult result = await m3.AllowProjectMediaAsync(
    "net.christianbeier.droidvnc_ng");

if (result.IsSuccess)
    Android.Util.Log.Info("ProjectMedia", "PROJECT_MEDIA 허용 완료");
else
    Android.Util.Log.Error("ProjectMedia", result.Status + ": " + result.ErrorMessage);
```

callback 방식도 제공합니다.

```csharp
IM3Cancelable request = m3.AllowProjectMedia(packageName, (result, error) =>
{
    if (error != null)
        Android.Util.Log.Error("ProjectMedia", error.ToString());
    else
        Android.Util.Log.Info("ProjectMedia", result.Status + " (" + (int)result.Status + ")");
});
```

`ProjectMediaResult`는 StartUp의 기능 처리 결과입니다. 실패한 Task 또는 callback의 `error`는
Broadcast 실패나 응답 시간 초과 같은 통신 실패이며 `ProjectMediaStatus`가 없습니다. 알 수 없는
응답 코드는 `ApplyFailed`로 정규화하고 원본 코드를 `ErrorMessage`에 기록합니다.

| 코드 | `ProjectMediaStatus` | 의미 | 대응 방법 |
|---:|---|---|---|
| 0 | `Success` | StartUp이 허용을 적용하고 `MODE_ALLOWED`까지 확인했습니다. | 화면 캡처 앱을 실행하거나 연결합니다. |
| 1 | `UnsupportedDevice` | 현재 모델에서 지원하지 않습니다. | SM24 또는 해당 모델을 명시적으로 지원하는 StartUp을 사용합니다. |
| 2 | `TargetNotInstalled` | 요청한 패키지가 설치되어 있지 않습니다. | 앱을 설치하고 정확한 패키지명으로 재시도합니다. |
| 3 | `InvalidTarget` | 패키지명이 비어 있거나 패키지와 UID가 일치하지 않습니다. | 패키지명과 조회된 UID를 확인합니다. |
| 4 | `PermissionDenied` | 현재 시스템 권한으로 StartUp이 AppOps를 제어할 수 없습니다. | 펌웨어 서명, shared UID, AppOps 권한을 확인합니다. |
| 5 | `AppOpUnavailable` | 필요한 AppOps API를 사용할 수 없습니다. | Android Framework와 StartUp 호환성을 확인합니다. |
| 6 | `ApplyFailed` | 적용 실패 또는 조회 결과가 `MODE_ALLOWED`가 아닙니다. | StartUp 로그와 패키지, UID, AppOps 상태를 확인합니다. |

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: `com.m3.startup`

| Extra | Type | Required | Value |
|---|---|---|---|
| `setting` | `String` | O | `project_media` |
| `project_media_package` | `String` | O | 설치된 대상 패키지명 |
| `project_media_messenger` | `Messenger` | O | 결과를 받을 Messenger |

결과는 `project_media_messenger`를 통해 반환됩니다. `Message.what`에는
`ProjectMediaStatus` 코드가 전달되며, `project_media_error_message`에는 실패 상세 내용이
전달될 수 있습니다.

#### MediaProjection 화면 녹화 표시 예외 설정

선택한 패키지가 MediaProjection을 사용할 때 SM24 상태 표시줄의 화면 녹화 표시를 숨깁니다.
이 기능은 녹화 권한을 부여하는 `AllowProjectMediaAsync()`와 별개입니다.

*   **필요 StartUp 버전**: `6.8.7` 이상
*   **지원 모델**: `SM24`
*   **처리 방식**: 단방향 요청입니다. StartUp이 공백과 중복을 제거한 목록을 저장하고 앱 재시작과 기기 재부팅 후 복원합니다.

```csharp
// 기존 목록 전체 대체
m3.SetMediaProjectionIndicatorExemptPackages(
    "net.christianbeier.droidvnc_ng",
    "com.example.recorder");

// 기존 목록에 추가 또는 일부 삭제
m3.AddMediaProjectionIndicatorExemptPackages("com.example.support");
m3.RemoveMediaProjectionIndicatorExemptPackages("com.example.recorder");

// 전체 삭제
m3.ClearMediaProjectionIndicatorExemptPackages();
```

`SetMediaProjectionIndicatorExemptPackages()`에 패키지를 전달하지 않으면 전체 목록을 비웁니다.
처리 응답은 반환되지 않습니다. 설정 요청은 즉시 전달되지만, 진행 중인 MediaProjection
세션의 상태 표시줄 화면 녹화 표시는 즉시 갱신되지 않을 수 있습니다. 확실하게 반영하려면
진행 중인 세션을 종료하고 다시 시작하십시오. SM24에서는 알림창을 열었다 닫아도 표시가
갱신될 수 있습니다. 기기 재부팅은 필요하지 않습니다.

| 동작 | 기존 목록 처리 |
|---|---|
| `SetMediaProjectionIndicatorExemptPackages` | 전달 목록으로 대체 |
| `AddMediaProjectionIndicatorExemptPackages` | 전달 목록을 뒤에 추가하고 중복 제거 |
| `RemoveMediaProjectionIndicatorExemptPackages` | 전달 패키지만 삭제 |
| `ClearMediaProjectionIndicatorExemptPackages` | 전체 삭제 |

**브로드캐스트 요청** (`system`, 저장 후 바로 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `media_projection_exempt_packages` |
| `mode` | `String` | X | `replace`, `append`, `remove`, `clear`; 생략하면 `replace` |
| `packages` | `String` 또는 `ArrayList<String>` | 조건부 | `replace`, `append`, `remove` 대상. `clear`에서는 생략 |

> 단방향 요청입니다. Broadcast 전송 성공은 StartUp의 저장 및 시스템 속성 적용 성공을 보장하지 않습니다.

---

### Quick Tile API

시스템 UI의 빠른 설정 타일(Quick Settings tiles)을 사용자 지정합니다.

#### 빠른 설정 타일 지정

표시할 빠른 설정 타일을 설정합니다.

*   **필요 StartUp 버전**: `6.4.1` 이상
*   **매개변수**:
    *   `quickTiles` (params QuickTile[]): 추가할 하나 이상의 `QuickTile` 객체입니다.

```csharp
using M3Sdk.Xamarin.Startup;

m3.SetQuickTiles(
    new QuickTile(QuickTileId.Wifi, "Wi-Fi"),
    new QuickTile(QuickTileId.Bluetooth, "Bluetooth"),
    new QuickTile(QuickTileId.Flashlight, "Flashlight"));
```

`QuickTile`은 `Id`, `Name` 속성을 제공합니다. `QuickTileId`는 `Wifi`, `Bluetooth`, `Flashlight`, `DoNotDisturb`, `AutoRotation`, `BatterySaver`, `AirplaneMode`, `NightLight`, `ScreenRecord`, `QrCodeScanner`, `Alarm`, `DeviceControls`, `Wallet`, `ScreenCast`, `Location`, `Hotspot`, `ColorInversion`, `DataSaver`, `DarkTheme`을 제공합니다.

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `quick_tile` |
| `quick_tile_action` | `String` | O | `add` |
| `quick_tile_items` | `String` | O | JSON 배열 문자열 |

설정 요청 직후 `com.android.server.startupservice.config.fin` Broadcast를 추가로 보내야 합니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

개별 타일을 지정할 때는 단말에 있는 타일 ID를 사용합니다. `DEFAULT`는 기본 구성으로 되돌립니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("quick_tile_action", "SHOW_ALL");
    config.SaveStartUpConfig("quick_tile", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `quick_tile` |
| `quick_tile_action` | `String` | O | `SHOW_ALL`, `HIDE_ALL`, `SHOW_INDIVIDUAL`, `HIDE_INDIVIDUAL`, `DEFAULT` |
| `quick_tile_items` | `String` | 조건부 | 개별 타일 지정 시 타일 `id`가 있는 JSON 배열 문자열 |

#### 빠른 설정 타일 초기화

빠른 설정 타일 구성을 기본 상태로 재설정합니다.

*   **필요 StartUp 버전**: `6.4.1` 이상

```csharp
m3.ResetQuickTile();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `quick_tile` |
| `quick_tile_action` | `String` | O | `reset` |
| `quick_tile_items` | `String` | O | `[]` |

설정 요청 직후 `com.android.server.startupservice.config.fin` Broadcast를 추가로 보내야 합니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

[빠른 설정 타일 지정](#빠른-설정-타일-지정)에서 기본 타일 구성으로 돌아가도록 저장하는 방법도 확인할 수 있습니다.

---

### Scanner API

바코드 스캐너를 제어하고 스캔 환경을 설정합니다.

#### 스캔 시작

스캔 프로세스를 시작합니다.

*   **필요 ScanEmul 버전**: `2.13.0` 이상

```csharp
m3.StartScan();
```

**브로드캐스트 요청**

*   **Action**: `android.intent.action.M3SCANNER_BUTTON_DOWN`
*   **Target package**: 지정하지 않음 (implicit broadcast)
*   **Extra**: 없음

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 스캔 중지

스캔 프로세스를 중지합니다.

*   **필요 ScanEmul 버전**: `2.13.0` 이상

```csharp
m3.StopScan();
```

**브로드캐스트 요청**

*   **Action**: `android.intent.action.M3SCANNER_BUTTON_UP`
*   **Target package**: 지정하지 않음 (implicit broadcast)
*   **Extra**: 없음

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 스캐너 상태 조회

스캐너의 현재 상태를 조회합니다.

*   **필요 ScanEmul 버전**: `2.13.0` 이상
*   **반환값**: 상태를 나타내는 정수값입니다.
    *   `1`: 열기 실패
    *   `2`: 닫기 실패
    *   `4`: 열기 성공
    *   `8`: 닫기 성공

```csharp
using System.Threading;
using M3Sdk.Xamarin;

CancellationToken cancellationToken = CancellationToken.None;

// Task
int status = await m3.GetScannerStatusAsync();
int statusWithCancel = await m3.GetScannerStatusAsync(cancellationToken);

// Callback
IM3Cancelable request = m3.GetScannerStatus((result, error) =>
{
    if (error != null)
        return;

    int scannerStatus = result;
});
```

**브로드캐스트 요청**

*   **Action**: `com.android.server.scannerservice.m3onoff.ison`
*   **Target package**: 지정하지 않음 (implicit broadcast)
*   **Extra**: 없음

*   **Response action**: `scanemul.action.status`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `scanemul.extra.status` | `Int` | `1`, `2`, `4`, `8` |

> 일반 MDM 웹 콘솔은 응답 Broadcast를 수신하지 못할 수 있습니다. 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션을 사용하세요.


#### 스캐너 타입 조회

스캐너 하드웨어 타입을 조회합니다.

*   **필요 ScanEmul 버전**: `2.13.0` 이상
*   **반환값**: 스캐너 타입 문자열입니다.

```csharp
using System.Threading;
using M3Sdk.Xamarin;

CancellationToken cancellationToken = CancellationToken.None;

// Task
string scannerType = await m3.GetScannerTypeAsync();
string scannerTypeWithCancel = await m3.GetScannerTypeAsync(cancellationToken);

// Callback
IM3Cancelable request = m3.GetScannerType((result, error) =>
{
    if (error != null)
        return;

    string scannerTypeFromCallback = result;
});
```

**브로드캐스트 요청**

*   **Action**: `com.android.server.scannerservice.m3onoff.ison`
*   **Target package**: 지정하지 않음 (implicit broadcast)
*   **Extra**: 없음

*   **Response action**: `scanemul.action.status`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `m3scanner_module_type` | `String` | 스캐너 모듈 타입 |

> 일반 MDM 웹 콘솔은 응답 Broadcast를 수신하지 못할 수 있습니다. 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션을 사용하세요.


#### 스캔 결과 리스너 (Scan Result Listener)

스캔 결과를 수신하기 위한 리스너를 등록하거나 해제합니다.

*   **필요 ScanEmul 버전**: `4.11.0` 이상
*   **매개변수**:
    *   `listener` (IOnScanResultListener 또는 Action<ScanResult>): 스캔 결과를 수신할 리스너입니다.
*   **이벤트 데이터**: `ScanResultEventArgs`
*   **인터페이스 콜백 메서드**: `OnScanResult`
*   **수신 데이터**:
    *   `ScanResult.Barcode`: 디코딩된 바코드 데이터입니다.
    *   `ScanResult.Type`: 스캐너 코드 타입입니다.
    *   `ScanResult.RawData`: 원본 스캐너 데이터 바이트입니다.

```csharp
using System;
using M3Sdk.Xamarin.ScanEmul;

// Event
m3.ScanResultReceived += (sender, args) =>
{
    ScanResult result = args.Result;
    string barcode = result.Barcode;
    string type = result.Type;
};

// Action 등록. 반환된 IDisposable을 Dispose하면 등록이 해제됩니다.
IDisposable registration = m3.RegisterOnScanResultListener(result =>
{
    string barcode = result.Barcode;
});

registration.Dispose();
```

인터페이스 기반 리스너도 사용할 수 있습니다.

```csharp
m3.RegisterOnScanResultListener(listener);
m3.UnregisterOnScanResultListener(listener);
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. ScanEmul message connection으로 결과를 수신하므로 SDK 또는 수신 애플리케이션이 필요합니다.


#### GS1 파싱 결과 리스너 (GS1 Parsed Listener)

스캔된 바코드를 GS1 형식으로 파싱한 결과를 수신하기 위한 리스너를 등록하거나 해제합니다.

*   **필요 ScanEmul 버전**: `4.11.0` 이상
*   **매개변수**:
    *   `listener` (IOnGS1ParsedListener 또는 Action<IList<GS1ParsedData>>): GS1 파싱 결과를 수신할 리스너입니다.
*   **이벤트 데이터**: `GS1ParsedEventArgs`
*   **인터페이스 콜백 메서드**: `OnGS1Parsed`
*   **수신 데이터**:
    *   `GS1ParsedData.Ai`: Application Identifier입니다.
    *   `GS1ParsedData.Data`: 파싱된 데이터 값입니다.
    *   `GS1ParsedData.Description`: Application Identifier 설명입니다.

```csharp
using System;
using System.Collections.Generic;
using M3Sdk.Xamarin.ScanEmul;

// Event
m3.GS1ParsedReceived += (sender, args) =>
{
    IList<GS1ParsedData> result = args.Result;
};

// Action 등록
IDisposable registration = m3.RegisterOnGS1ParsedListener(result =>
{
    foreach (GS1ParsedData item in result)
    {
        string ai = item.Ai;
        string data = item.Data;
    }
});

registration.Dispose();
```

인터페이스 기반 리스너도 사용할 수 있습니다.

```csharp
m3.RegisterOnGS1ParsedListener(listener);
m3.UnregisterOnGS1ParsedListener(listener);
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. ScanEmul message connection으로 결과를 수신하므로 SDK 또는 수신 애플리케이션이 필요합니다.


#### 디지털 링크 파싱 결과 리스너 (Digital Link Parsed Listener)

스캔된 바코드에서 디지털 링크를 파싱한 결과를 수신하기 위한 리스너를 등록하거나 해제합니다.

*   **필요 ScanEmul 버전**: `4.11.0` 이상
*   **매개변수**:
    *   `listener` (IOnDigitalLinkParsedListener 또는 Action<IList<DigitalLinkParsedData>>): 디지털 링크 파싱 결과를 수신할 리스너입니다.
*   **이벤트 데이터**: `DigitalLinkParsedEventArgs`
*   **인터페이스 콜백 메서드**: `OnDigitalLinkParsed`
*   **수신 데이터**:
    *   `DigitalLinkParsedData.Ai`: Application Identifier입니다.
    *   `DigitalLinkParsedData.Data`: 파싱된 데이터 값입니다.
    *   `DigitalLinkParsedData.Description`: Application Identifier 설명입니다.

```csharp
using System;
using System.Collections.Generic;
using M3Sdk.Xamarin.ScanEmul;

// Event
m3.DigitalLinkParsedReceived += (sender, args) =>
{
    IList<DigitalLinkParsedData> result = args.Result;
};

// Action 등록
IDisposable registration = m3.RegisterOnDigitalLinkParsedListener(result =>
{
    foreach (DigitalLinkParsedData item in result)
    {
        string ai = item.Ai;
        string data = item.Data;
    }
});

registration.Dispose();
```

인터페이스 기반 리스너도 사용할 수 있습니다.

```csharp
m3.RegisterOnDigitalLinkParsedListener(listener);
m3.UnregisterOnDigitalLinkParsedListener(listener);
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. ScanEmul message connection으로 결과를 수신하므로 SDK 또는 수신 애플리케이션이 필요합니다.


#### 스캐너 설정 (Scanner Settings)

다양한 스캐너 옵션을 구성합니다. 이 설정은 현재 활성화된 프로필에 적용됩니다.

*   **필요 ScanEmul 버전**: `2.11.0` 이상

##### 피드백 (Feedback)

```csharp
using M3Sdk.Xamarin.ScanEmul;

// 사운드
m3.SetScanSound(ScanSound.Beep);
// Enum: None, Beep, DingDong

// 진동
m3.EnableScanVibration();
m3.DisableScanVibration();

// LED
m3.EnableScanLed();
m3.DisableScanLed();
m3.SetScanLedTime(timeMillis); // 범위: 1 ~ 1000
```

**브로드캐스트 요청**

*   **Action**: `com.android.server.scannerservice.settingchange`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| 작업 | `setting` | Extra | 타입 | 값 |
|---|---|---|---|---|
| 사운드 | `sound` | `sound_mode` | `Int` | 없음 `0`, BEEP `1`, DING_DONG `2` |
| 진동 | `vibration` | `vibration_value` | `Int` | 비활성화 `0`, 활성화 `1` |
| LED | `led` | `led_value` | `Int` | 비활성화 `0`, 활성화 `1` |
| LED 시간 | `led_time` | `led_time_value` | `Int` | `1..1000` ms |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


##### 스캔 모드 (Scanning Mode)

```csharp
using System.Threading;
using M3Sdk.Xamarin;
using M3Sdk.Xamarin.ScanEmul;

CancellationToken cancellationToken = CancellationToken.None;

m3.SetScannerReadMode(ReadMode.Multiple);
// Enum: AimingAndRelease, Async, Continue, Multiple, Presentation, Sync

// Task
ReadMode readMode = await m3.GetScannerReadModeAsync();
ReadMode readModeWithCancel = await m3.GetScannerReadModeAsync(cancellationToken);

// Callback
IM3Cancelable request = m3.GetScannerReadMode((result, error) =>
{
    if (error != null)
        return;

    ReadMode mode = result;
});
```

**브로드캐스트 요청**

*   **Action**: `com.android.server.scannerservice.settingchange`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| 작업 | `setting` | Extra | 타입 | 값 |
|---|---|---|---|---|
| 읽기 모드 SET | `read_mode` | `read_mode_value` | `Int` | ASYNC `0`, SYNC `1`, CONTINUE `2`, MULTIPLE `3`, PRESENTATION `4`, AIMING_AND_RELEASE `5` |

*   **Response action**: `com.android.server.scannerservice.setting`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `m3scanner_read_mode` | `Int` | 현재 읽기 모드 `0..5` |

> SET 요청은 단방향입니다. GET 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션이 필요하며 일반 MDM 웹 콘솔에서는 결과를 받을 수 없을 수 있습니다.

GET은 Action `com.android.server.scannerservice.getsetting`를 extra 없이 전송합니다.


##### 출력 구성 (Output Configuration)

```csharp
using M3Sdk.Xamarin.ScanEmul;

// 출력 모드
m3.SetScanResultOutputMode(OutputMode.CopyAndPaste);
// Enum: CommitText, CopyAndPaste, CopyToClipboard, KeyEmulation

// 포맷팅
m3.SetScanResultPrefix("Prefix");
m3.SetScanResultPostfix("Postfix");
m3.SetScanResultEndCharacter(EndCharacter.Enter);
// Enum: Enter, KeyboardEnter, KeyboardSpace, KeyboardTab, None, Space, Tab
```

조회 API는 `Task` 방식과 콜백 방식을 모두 제공합니다.

```csharp
using System.Threading;
using M3Sdk.Xamarin;
using M3Sdk.Xamarin.ScanEmul;

CancellationToken cancellationToken = CancellationToken.None;

// Task
OutputMode outputMode = await m3.GetScanResultOutputModeAsync();
OutputMode outputModeWithCancel = await m3.GetScanResultOutputModeAsync(cancellationToken);

string prefix = await m3.GetScanResultPrefixAsync();
string prefixWithCancel = await m3.GetScanResultPrefixAsync(cancellationToken);

string postfix = await m3.GetScanResultPostfixAsync();
string postfixWithCancel = await m3.GetScanResultPostfixAsync(cancellationToken);

EndCharacter endCharacter = await m3.GetScanResultEndCharacterAsync();
EndCharacter endCharacterWithCancel = await m3.GetScanResultEndCharacterAsync(cancellationToken);

// Callback
IM3Cancelable outputModeRequest = m3.GetScanResultOutputMode((result, error) => { });
IM3Cancelable prefixRequest = m3.GetScanResultPrefix((result, error) => { });
IM3Cancelable postfixRequest = m3.GetScanResultPostfix((result, error) => { });
IM3Cancelable endCharacterRequest = m3.GetScanResultEndCharacter((result, error) => { });
```

**브로드캐스트 요청**

*   **Action**: `com.android.server.scannerservice.settingchange`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| 작업 | `setting` | Extra | 타입 | 값 |
|---|---|---|---|---|
| 출력 모드 SET | `output_mode` | `output_mode_value` | `Int` | COPY_AND_PASTE `0`, KEY_EMULATION `1`, COPY_TO_CLIPBOARD `2`, COMMIT_TEXT `3` |
| Prefix SET | `prefix` | `prefix_value` | `String` | Prefix 문자열 |
| Postfix SET | `postfix` | `postfix_value` | `String` | Postfix 문자열 |
| 종료 문자 SET | `end_char` | `end_char_value` | `Int` | ENTER `0`, SPACE `1`, TAB `2`, KEYBOARD_ENTER `3`, KEYBOARD_SPACE `4`, KEYBOARD_TAB `5`, NONE `6` |

*   **Response action**: `com.android.server.scannerservice.setting`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `m3scanner_output_mode` | `Int` | 현재 출력 모드 |
| `m3scanner_prefix` | `String` | 현재 prefix |
| `m3scanner_postfix` | `String` | 현재 postfix |
| `m3scanner_endchar` | `Int` | 현재 종료 문자 |

> SET 요청은 단방향입니다. GET 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션이 필요하며 일반 MDM 웹 콘솔에서는 결과를 받을 수 없을 수 있습니다.

GET은 Action `com.android.server.scannerservice.getsetting`를 extra 없이 전송합니다.


##### 프로필 상태 (Profile Status)

현재 스캐너 프로필이 활성화되어 있는지 확인합니다.

```csharp
using System.Threading;
using M3Sdk.Xamarin;

CancellationToken cancellationToken = CancellationToken.None;

// Task
bool enabled = await m3.IsScannerProfileEnabledAsync();
bool enabledWithCancel = await m3.IsScannerProfileEnabledAsync(cancellationToken);

// Callback
IM3Cancelable request = m3.IsScannerProfileEnabled((result, error) =>
{
    if (error != null)
        return;

    bool isEnabled = result;
});
```

**브로드캐스트 요청**

*   **Action**: `com.android.server.scannerservice.getsetting`
*   **Target package**: 지정하지 않음 (implicit broadcast)
*   **Extra**: 없음

*   **Response action**: `com.android.server.scannerservice.setting`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `is_enable` | `Boolean` | 현재 프로필 활성화 여부 |

> 일반 MDM 웹 콘솔은 응답 Broadcast를 수신하지 못할 수 있습니다. 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션을 사용하세요.


#### 플로팅 스캐너 버튼 UI

지원 기기에서 ScanEmul 기본 스캐너 버튼의 이미지, 투명도, 크기를 설정하거나 현재 값을 조회합니다.

*   **지원 모델**: 전체 모델 (`WD10` 제외, `WD10`에는 ScanEmul 앱이 없음)
*   **필요 ScanEmul 버전**: `4.15.1` 이상 (`SM24`는 `4.14.10` 이상)

```csharp
var options = new ScannerButtonUiOptions(
    imagePath: "/sdcard/Download/ScanEmul_Floating_Button_Images/target.png",
    opacityPercent: 80,
    size: ScannerButtonUiSize.Large);

ScannerButtonUiVerificationResult result =
    await m3.SetAndVerifyScannerButtonUiAsync(options);
```

**브로드캐스트 요청**

*   **Action**: `com.android.server.scannerservice.settingchange`
*   **Target package**: `net.m3mobile.app.scanemul`

| 작업 | `setting` | Extra | 타입 | 값 |
|---|---|---|---|---|
| SET | `scanner_button_ui` | `request_id` | `String` | 응답 연결용 ID, 생략 가능 |
| SET | `scanner_button_ui` | `scanner_button_image_path` | `String` | 이미지 절대 경로, 빈 문자열은 기본 이미지, 선택 |
| SET | `scanner_button_ui` | `scanner_button_opacity_percent` | `Int` | `20..100`, 선택 |
| SET | `scanner_button_ui` | `scanner_button_size` | `String` | `extra_small`, `small`, `medium`, `large`, `extra_large`, 선택 |

*   **Response action**: `com.android.server.scannerservice.setting`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `setting` | `String` | `scanner_button_ui` |
| `request_id` | `String` | 요청 ID |
| `success` | `Boolean` | 저장 성공 여부 |
| `status` | `String` | ScanEmul 처리 상태 |
| `runtime_applied` | `Boolean` | 실행 중 UI 반영 여부 |
| `scanner_button_image_path` | `String` | 저장된 이미지 경로 |
| `scanner_button_opacity_percent` | `Int` | 저장된 투명도 |
| `scanner_button_size` | `String` | 저장된 크기 |

ScanEmul은 SET과 GET 모두 response Broadcast를 보냅니다. 일반 MDM 웹 콘솔은 이 응답을 받을 수 없을 수 있으므로, 전송만 성공한 경우 실제 UI 반영을 별도로 확인해야 합니다.

GET 요청은 다음 계약을 사용합니다.

*   **Action**: `com.android.server.scannerservice.getsetting`
*   **Target package**: `net.m3mobile.app.scanemul`

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `scanner_button_ui` |
| `request_id` | `String` | X | 응답 연결용 ID |

`request_id`를 생략하면 응답에도 연결 ID가 포함되지 않습니다. SET에서는 이미지 경로, 투명도, 크기 중 하나 이상을 보내야 하며, 생략한 UI 항목은 현재 값을 유지합니다. ScanEmul `4.15.1` 이상이 필요하며, `SM24`는 `4.14.10` 이상이 필요합니다.

응답을 직접 처리하는 애플리케이션은 다음 response action을 동적 receiver로 등록하고 `request_id`를 비교해야 합니다.

```csharp
string requestId = Guid.NewGuid().ToString();
var receiver = new ScannerButtonUiReceiver(requestId);
var filter = new IntentFilter("com.android.server.scannerservice.setting");
if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
    context.RegisterReceiver(receiver, filter, ReceiverFlags.Exported);
else
    context.RegisterReceiver(receiver, filter);

var request = new Intent("com.android.server.scannerservice.getsetting")
    .SetPackage("net.m3mobile.app.scanemul")
    .PutExtra("setting", "scanner_button_ui")
    .PutExtra("request_id", requestId);
context.SendOrderedBroadcast(request, null);

// 응답이 오지 않는 경우 timeout 처리에서 receiver를 해제해야 합니다.
```

수신 클래스:

```csharp
sealed class ScannerButtonUiReceiver : BroadcastReceiver
{
    private readonly string requestId;

    public ScannerButtonUiReceiver(string requestId)
    {
        this.requestId = requestId;
    }

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (intent?.GetStringExtra("setting") != "scanner_button_ui")
            return;
        if (intent.GetStringExtra("request_id") != requestId)
            return;

        bool success = intent.GetBooleanExtra("success", false);
        string? status = intent.GetStringExtra("status");
        bool runtimeApplied = intent.GetBooleanExtra("runtime_applied", false);
        context?.UnregisterReceiver(this);
    }
}
```


---
### KeyTool API

KeyTool 앱을 통해 물리 키 설정을 제어합니다. 평면 SDK facade와 `KeyTool` API 그룹에서
동일한 메서드를 사용할 수 있습니다.

> **단방향 요청:** KeyTool broadcast는 처리 결과를 응답하지 않습니다. 메서드가 정상 반환되어도
> 실제 설정 변경을 보장하지 않습니다. 호출 후 물리 키 또는 Wake-Up 동작을 직접 확인해야 합니다.
> 필요한 패키지가 없으면 SDK가 `KeyToolAppUnavailableException`을 발생시킵니다.
> `com.m3.keytoolsl20` 기반 API는 Strict Mode와 관계없이 최소 버전도 검사하며, 버전 미달이면
> 메서드명, 모델, 패키지, 현재 버전, 필요 버전을 포함한 `UnsatisfiedVersionException`을 발생시킵니다.

| SDK 기능 | 모델 | 패키지 | 최소 버전 |
|---|---|---|---|
| Function 키 모드 | `SL20K` | `com.m3.keytoolsl20` | `1.2.6` |
| 키 기능 설정 | `SL20`, `SL20K`, `SL20P`, `SL25`, `WD10` | `com.m3.keytoolsl20` | `1.2.6` |
| 키 기능 설정 | `SM24` | `com.m3.keytoolsl20` | `1.3.8` |
| 키 기능 설정 | `SM25` | `com.m3.keytoolsl20` | `1.3.16` |
| 키 기능 설정 + Wake-Up | `SM24` | `com.m3.keytoolsl20` | `1.3.8` |
| Home/Recent 제어 | `SM24`, `SM25` | `com.m3.keytoolsl20` | `1.4.1` |
| Back 제어 | `SM24` | `com.m3.keytoolsl20` | `1.4.3` |
| 스캔 키 Wake-Up | `SL20P` | `net.m3.keytool` | 버전 미확정, 패키지만 검사 |
| 스캔 키 Wake-Up | `SM24` | `com.m3.keytoolsl20` | `1.3.8` |

SM24의 스캔 키 Wake-Up 최소 버전은 `1.3.8`이며, 서비스 연결 안정화가 포함된 `1.3.9`
이상을 현장 배포 버전으로 권장합니다. `1.4.1_alpha`, `1.3.4F`, `1.4.0AD` 같은 제품별
suffix는 각 숫자 구간 앞쪽의 숫자만 비교합니다.

#### Function 키 모드 제어

*   **지원 모델**: `SL20K`
*   **필요 패키지**: `com.m3.keytoolsl20` 버전 `1.2.6` 이상

```csharp
using Android.App;
using M3Sdk.Xamarin;

using (IM3Sdk m3 = M3Mobile.Create(Application.Context))
{
    m3.EnableFn();
    m3.DisableFn();
    m3.LockFn();

    // 그룹 형태도 사용할 수 있습니다.
    m3.KeyTool.EnableFn();
}
```

**브로드캐스트 요청**

*   **Action**: `com.m3.keytoolsl20.ACTION_CONTROL_FN_STATE`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `fn_state` | `Int` | O | 비활성화 `0`, 활성화 `1`, 잠금 `2` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

SL20K에서 KeyTool SL20 `1.2.6` 이상이 필요합니다.


#### 키 기능 설정

물리 키 이름에 KeyTool 기능 이름을 할당합니다.

*   **지원 모델**: `SL20`, `SL20K`, `SL20P`, `SL25`, `WD10`, `SM24`, `SM25`
*   **필요 패키지**: `com.m3.keytoolsl20` (`SL20`/`SL20K`/`SL20P`/`SL25`/`WD10`은
    `1.2.6`, `SM24`는 `1.3.8`, `SM25`는 `1.3.16` 이상)

```csharp
try
{
    m3.SetKeyFunction("Left Scan", "Volume Up");
    // REQUEST_SENT_UNVERIFIED: 장치의 물리 키를 직접 확인합니다.
}
catch (Exception error)
{
    Android.Util.Log.Error("M3SDK", error.ToString());
}
```

현재 KeyTool 표기인 `Volume Up`, `Volume Down`을 사용합니다. KeyTool 1.4.1은 이전 버전이
저장한 `Volume up`, `Volume down` 값도 읽을 때 현재 표기로 정규화합니다.

SM24에서는 3인자 오버로드로 키 매핑과 Wake-Up 상태를 하나의 `ACTION_SET_KEY` 요청에
포함할 수 있습니다.

```csharp
m3.SetKeyFunction(
    "Left Scan",
    "Scan",
    true);
```

이 요청은 `key_title`, `key_function`, `key_wakeup`을 함께 전송합니다. KeyTool은 매핑을
적용한 뒤 Wake-Up을 순서대로 적용하며, 두 작업을 하나의 트랜잭션으로 롤백하지 않습니다.
따라서 정상 반환은 두 설정의 실제 적용 성공을 보장하지 않습니다.

**브로드캐스트 요청**

*   **Action**: `com.m3.keytoolsl20.ACTION_SET_KEY`
*   **Target package**: `com.m3.keytoolsl20`
*   **전송 방식**: ordered broadcast

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `key_title` | `String` | O | KeyTool 키 제목 |
| `key_function` | `String` | O | KeyTool 기능 제목 |
| `key_wakeup` | `Boolean` | X | SM24에서 같은 요청으로 Wake-Up도 변경할 때 사용 |

`key_wakeup`을 생략하면 기존 Wake-Up 설정을 변경하지 않습니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

최소 KeyTool SL20 버전은 SL20/SL20K/SL20P/SL25/WD10 `1.2.6`, SM24 `1.3.8`, SM25 `1.3.16`입니다. `key_wakeup`을 함께 보내는 overload는 SM24와 `1.3.8` 이상이 필요합니다.


#### Home 및 Recent 버튼 제어

*   **지원 모델**: `SM24`, `SM25`
*   **필요 패키지**: `com.m3.keytoolsl20` 버전 `1.4.1` 이상

```csharp
m3.EnableHomeButton();
m3.DisableHomeButton();
m3.EnableRecentButton();
m3.DisableRecentButton();

// 그룹 형태도 사용할 수 있습니다.
m3.KeyTool.DisableRecentButton();
```

단방향 요청이므로 각 호출 후 실제 내비게이션 버튼 동작을 확인해야 합니다.

**브로드캐스트 요청**

*   **Action**: `com.m3.keytoolsl20.ACTION_SET_KEY`
*   **Target package**: `com.m3.keytoolsl20`

| 작업 | `key_title` (`String`, 필수) | `key_function` (`String`, 필수) |
|---|---|---|
| Home 활성화 | `Home` | `Default` |
| Home 비활성화 | `Home` | `Disable` |
| Recent 활성화 | `Recent` | `Default` |
| Recent 비활성화 | `Recent` | `Disable` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

ordered broadcast로 전송하며 KeyTool SL20 `1.4.1` 이상이 필요합니다.


#### Back 버튼 제어 (SM24)

* **지원 모델**: `SM24` 전용. `SM25`는 지원하지 않습니다.
* **필요 패키지**: `com.m3.keytoolsl20` 버전 `1.4.3` 이상

```csharp
m3.EnableBackButton();
m3.DisableBackButton();
```

활성화는 `Default`, 비활성화는 `Disable`을 전달합니다. SDK strict mode가 꺼져 있어도
Back 전용 API의 모델·KeyTool 버전 검사는 수행됩니다. 단방향 요청이므로 정상 반환은
전송만 의미하며 실제 화면 Back 버튼의 동작까지 보장하지 않습니다.

**브로드캐스트 요청**

* **Action**: `com.m3.keytoolsl20.ACTION_SET_KEY`
* **Target package**: `com.m3.keytoolsl20`
* **Delivery**: ordered broadcast

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `key_title` | `String` | O | `Back` |
| `key_function` | `String` | O | `Default` 또는 `Disable` |

`key_wakeup`은 넣지 않습니다. 수신하려면 KeyTool 접근성 서비스가 활성화되어 있어야 합니다.
설정은 저장되며 서비스 재시작·재부팅 시 복원됩니다. 기존 설정에 Back 값이 없으면 활성 상태입니다.
SM25는 Back 요청을 거부하고 저장된 Back 값을 내비게이션 제어에 적용하지 않습니다.

기존 일반 키 설정 API에 `Back`을 지정해도 SM24/SM25에서는 같은 모델·버전 제한을 적용합니다.
다른 모델의 기존 물리 Back 키 매핑은 유지됩니다. 화면 버튼·제스처·키보드 표시 상태에 따른
실제 동작은 별도 확인해야 하며, ADB `input keyevent 4`를 화면 버튼 차단 판정에 사용하지 마십시오.


#### 스캔 키 Wake-Up 제어

`SL20P` 또는 `SM24`의 왼쪽/오른쪽 스캔 키로 장치를 깨울 수 있는지 제어합니다.

*   **지원 모델**: `SL20P`, `SM24`
*   **SL20P 프로토콜**: `net.m3.keytool`의 기존 `WAKEUP_CONTROL_LEFT` 또는
    `WAKEUP_CONTROL_RIGHT` explicit broadcast
*   **SM24 프로토콜**: `com.m3.keytoolsl20` 버전 `1.3.8` 이상의 `ACTION_SET_KEY`
    explicit broadcast (`1.3.9` 이상 권장)

프로토콜은 설치된 패키지의 우선순위가 아니라 현재 모델로 결정됩니다. SM24는
`net.m3.keytool`이 설치되어 있어도 deprecated `WAKEUP_CONTROL_*`를 사용하지 않으며,
SL20P는 `com.m3.keytoolsl20`이 설치되어 있어도 기존 Legacy 동작을 유지합니다.

```csharp
m3.EnableLeftScanWakeUp();
m3.DisableLeftScanWakeUp();
m3.EnableRightScanWakeUp();
m3.DisableRightScanWakeUp();
```

배포 패키지 샘플은 설치된 KeyTool 패키지 버전을 표시하며, 단방향 호출을 성공이 아닌
`REQUEST_SENT_UNVERIFIED` 상태로 표시합니다.

**SL20P 왼쪽**

**브로드캐스트 요청**

*   **Action**: `net.m3.keytool.WAKEUP_CONTROL_LEFT`
*   **Target package**: `net.m3.keytool`

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `wakeup_enable` | `Boolean` | O | `true` 또는 `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

SL20P 왼쪽 스캔 키에만 사용합니다.

**SL20P 오른쪽**

**브로드캐스트 요청**

*   **Action**: `net.m3.keytool.WAKEUP_CONTROL_RIGHT`
*   **Target package**: `net.m3.keytool`

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `wakeup_enable` | `Boolean` | O | `true` 또는 `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

SL20P 오른쪽 스캔 키에만 사용합니다.

**SM24**

**브로드캐스트 요청**

*   **Action**: `com.m3.keytoolsl20.ACTION_SET_KEY`
*   **Target package**: `com.m3.keytoolsl20`
*   **전송 방식**: ordered broadcast

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `key_title` | `String` | O | `Left Scan` 또는 `Right Scan` |
| `key_wakeup` | `Boolean` | O | `true` 또는 `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

SM24에서만 사용합니다. KeyTool SL20 `1.3.8` 이상이 필요하고 `1.3.9` 이상을 권장합니다. Wake-Up만 변경할 때 `key_function`을 보내지 않습니다.


---

### AppCenter Kiosk API

AppCenter 키오스크 관리자 기능을 단방향 explicit broadcast로 제어합니다.
평면 SDK facade와 `AppCenter` API 그룹에서 동일한 메서드를 사용할 수 있습니다.

> **단방향 요청:** AppCenter broadcast는 처리 결과를 응답하지 않습니다. 정상 반환은
> Android가 요청을 받았다는 의미일 뿐 AppCenter 적용 성공을 보장하지 않습니다.
> AppCenter `2.2.0` 이상이 설치되어 있고 broadcast를 수신 가능한 상태여야 합니다.
> SDK는 Strict Mode 설정과 관계없이 AppCenter 설치 여부와 버전을 검증합니다.

#### 키오스크 관리자 비밀번호 변경

*   **필요 AppCenter 버전**: `2.2.0` 이상
*   **매개변수**:
    *   `currentPassword`: 현재 관리자 비밀번호입니다. 빈 문자열은 거부됩니다.
    *   `newPassword`: 새 관리자 비밀번호입니다. 길이는 4~20자만 허용됩니다.

SDK는 두 비밀번호 값을 trim하지 않습니다. 현재 비밀번호가 잘못되면 AppCenter가 요청을
무시할 수 있으며, SDK는 실제 적용 결과를 확인할 수 없습니다.

```csharp
m3.ChangeKioskAdminPassword(currentPassword, newPassword);

// 그룹 형태도 사용할 수 있습니다.
m3.AppCenter.ChangeKioskAdminPassword(currentPassword, newPassword);
```

**브로드캐스트 요청**

*   **Action**: `com.m3.appcenter.ACTION_CHANGE_PASSWORD`
*   **Target package**: `com.m3.appcenter`

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `com.m3.appcenter.EXTRA_CURRENT_PASSWORD` | `String` | O | 현재 관리자 비밀번호 |
| `com.m3.appcenter.EXTRA_NEW_PASSWORD` | `String` | O | 새 비밀번호, 4~20자 |
| `com.m3.appcenter.EXTRA_ENCRYPTION_ENABLED` | `Boolean` | O | `true` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

AppCenter `2.2.0` 이상이 필요합니다.


#### 화면 OFF 시 관리자 모드 유지

*   **필요 AppCenter 버전**: `2.2.0` 이상
*   **매개변수**:
    *   `enabled`: `true`이면 화면 OFF 후 관리자 모드를 유지합니다. `false`이면 기존처럼
        사용자 모드로 돌아가며 관리자 로그인이 다시 필요할 수 있습니다.

재부팅 후 관리자 모드는 유지되지 않습니다.

```csharp
m3.SetKeepAdminModeOnSleep(true);
m3.SetKeepAdminModeOnSleep(false);

// 그룹 형태도 사용할 수 있습니다.
m3.AppCenter.SetKeepAdminModeOnSleep(true);
```

**브로드캐스트 요청**

*   **Action**: `com.m3.appcenter.ACTION_SET_KEEP_ADMIN_MODE_ON_SLEEP`
*   **Target package**: `com.m3.appcenter`

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `com.m3.appcenter.EXTRA_KEEP_ADMIN_MODE_ON_SLEEP` | `Int` | O | 유지 `1`, 해제 `0` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

AppCenter `2.2.0` 이상이 필요합니다.


---


### StartUp Setting API

StartUp SDK 자체의 설정을 관리합니다.

#### StartUp 설정 초기화

StartUp 설정을 기본값으로 초기화합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상

```csharp
m3.ResetStartUpSetting();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 설정 초기화)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `option` |
| `option_reset` | `Boolean` | O | `true` |

설정 요청 직후 `com.android.server.startupservice.config.fin` Broadcast를 추가로 보내야 합니다.

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

`true`를 저장하면 앞서 저장한 새 요청 목록을 비우고 다음 적용에서 전체 초기화를 실행합니다. 초기화 예약 뒤에 저장한 작업은 그 적용에서 실행됩니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutBoolean("option_reset", true);
    config.SaveStartUpConfig("option", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `option` |
| `option_reset` | `Boolean` | O | `true` 초기화 예약, `false` 예약 추가 안 함 |

---

### 파일 다운로드 API

#### 파일 다운로드

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

예제 URL을 실제 파일 주소로 바꿉니다. 파일은 적용할 때 다운로드합니다. 서로 다른 파일 요청을 여러 건 저장할 수 있습니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("file_url", "https://example.com/config.json");
    extras.PutBoolean("file_rename", true);
    extras.PutString("file_rename_value", "settings.json");
    config.SaveStartUpConfig("file_download", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `file_download` |
| `file_url` | `String` | O | 다운로드할 파일 URL |
| `file_path` | `String` | X | 저장 디렉터리. 생략하면 StartUp의 기본 디렉터리 |
| `file_rename` | `Boolean` | X | `true`이면 이름을 바꿔 저장 |
| `file_rename_value` | `String` | 조건부 | 이름을 바꿀 때 사용할 파일명 |

---

### OTA 업데이트 (Broadcast)

#### URL로 OS 업데이트 요청 (Broadcast)

StartUp이 URL에서 OTA ZIP 파일을 다운로드한 뒤 M3OTA에 설치를 요청합니다.
이 항목은 StartUp이 제공하는 Broadcast 사용법이며, SDK 메서드 추가가 아닙니다.

* **필요 StartUp 버전**: `6.5.32` 이상
* **필요 앱**: 단말기에 맞는 M3OTA (`com.m3.m3ota`)

> **M3OTA V11.2.7 호환 제한**: 이 URL 방식은 다운로드 후 설치를 시작할 수 없습니다. StartUp은 `.zip`을 뺀 파일명을 전달하지만 M3OTA V11.2.7은 그 이름을 그대로 사용합니다. 예를 들어 `update.zip`을 다운로드해도 `/sdcard/Download/update`를 찾으므로 파일을 찾지 못해 요청이 중단됩니다. URL 파일명 변경만으로는 해결되지 않습니다. [로컬 OTA 파일 요청](#로컬-ota-파일로-os-업데이트-요청-m3ota-broadcast)의 V11.2.7 예시처럼, 다운로드한 ZIP 파일명 전체를 `file_name`에 넣어 M3OTA에 별도로 요청하세요.

**브로드캐스트 요청** (`system`)

* **Action**: `com.android.server.startupservice.system`
* **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `ota_url` |
| `value` | `String` | O | 다운로드 가능한 OTA ZIP 파일의 전체 URL |

```shell
adb shell am broadcast -a com.android.server.startupservice.system -p com.m3.startup --es setting ota_url --es value "https://example.com/OS/OTA/update.zip"
```

```csharp
var request = new Android.Content.Intent("com.android.server.startupservice.system");
request.SetPackage("com.m3.startup");
request.PutExtra("setting", "ota_url");
request.PutExtra("value", "https://example.com/OS/OTA/update.zip");
context.SendBroadcast(request);
```

예제 URL은 실제 배포 URL로 바꿉니다. URL 마지막 경로에 `.zip` 파일명을 포함하고,
대상 모델·Android 버전·현재 OS에 맞는 패키지를 사용합니다. 다운로드 후 StartUp은
`com.m3.intent.action.UPDATE_PACKAGES` Broadcast를 `com.m3.m3ota`로 보내며,
`file_name`에는 `.zip` 확장자를 뺀 파일명을 전달합니다.

이 시스템 명령은 별도의 `config.fin` Broadcast 없이 실행됩니다.
파일 다운로드 완료나 Broadcast 전송 성공은 OS 설치 완료를 뜻하지 않습니다.
설치 가능 여부와 배터리 제한, 재부팅 동작은 탑재된 M3OTA 버전 및 기기의 OS에 따릅니다.
M3OTA가 적용하는 배터리 제한은 StartUp의 다운로드 시작 조건과 구분합니다.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

예제 URL을 장치에 맞는 OTA 파일 주소로 바꿉니다. 적용할 때 URL 업데이트를 요청합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("value", "https://example.com/update.zip");
    config.SaveStartUpConfig("ota_url", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `ota_url` |
| `value` | `String` | O | OS 업데이트 파일 URL |

#### 로컬 OTA 파일로 OS 업데이트 요청 (M3OTA Broadcast)

M3OTA는 단말기에 저장된 OTA ZIP 파일의 설치 요청 Broadcast를 받습니다.
기존 M3OTA Broadcast 사용법이며 SDK 메서드 추가가 아닙니다.

* **필요 앱**: 대상 단말기에서 실행 중인 M3OTA (`com.m3.m3ota`)
* **파일 위치**: 아래 예시에서는 `/sdcard/Download/update.zip`

확인된 OS 탑재 M3OTA 버전에서는 V11.2.7만 `update.zip`, 나머지는 `update`를 `file_name`에 전달합니다. OS 릴리즈 후 앱을 별도로 업데이트했다면 현재 설치된 버전을 기준으로 하세요.

**브로드캐스트 요청**

* **Action**: `com.m3.intent.action.UPDATE_PACKAGES`
* **Target package**: `com.m3.m3ota`
* **Extra**: `file_name` (`String`, 필수). 현재 설치된 M3OTA 버전에 따라 위 기준의 값을 사용합니다.

V11.2.7을 제외한 확인 버전에서는 확장자 `.zip`을 **빼고** 전달합니다. 수신 코드가 확장자를 붙입니다.

```shell
adb shell am broadcast -a com.m3.intent.action.UPDATE_PACKAGES -p com.m3.m3ota --es file_name "update"
```

```csharp
var request = new Android.Content.Intent("com.m3.intent.action.UPDATE_PACKAGES");
request.SetPackage("com.m3.m3ota");
request.PutExtra("file_name", "update");
context.SendBroadcast(request);
```

M3OTA `V11.2.7`의 수신 코드는 파일명을 그대로 사용하므로 `update.zip`을 전달합니다.

```shell
adb shell am broadcast -a com.m3.intent.action.UPDATE_PACKAGES -p com.m3.m3ota --es file_name "update.zip"
```

M3OTA `V11.2.7`에서는 위의 파일명 전체를 전달하는 요청을 사용하세요. StartUp URL 방식의 파일명 전달은 [URL 요청의 호환 제한](#url로-os-업데이트-요청-broadcast)을 확인하세요. 앱을 별도로 업데이트했다면 현재 설치된 버전을 확인하세요. 파일명 형식만으로 OTA 패키지의 설치 가능 여부를 판단할 수는 없습니다.

대상 모델·Android 버전·현재 OS에 맞는 OTA ZIP 파일을 사용합니다. 이 Broadcast는 `/sdcard/Download/` 아래 파일을 읽으며 파일을 다운로드하지 않습니다. Full/경량 패키지 설치 가능 여부와 재부팅 동작은
단말기에 탑재된 M3OTA 버전과 OS에 따라 다릅니다. Broadcast 전송 성공은 설치
성공을 뜻하지 않습니다. 확인된 V2 단말에서는 M3OTA `V2.2.3`부터, 확인된
V11 단말에서는 `V11.2.6`부터 이 경로에도 배터리 제한이 적용됩니다. 자세한
기기별 조건은 [M3OTA 매뉴얼](https://m3-mobile.atlassian.net/wiki/spaces/M3APPMANUAL/pages/82608131/M3+OTA+KR)을 확인합니다.


---

### Time API

시스템 시간, 시간대 및 NTP 서버 설정을 구성합니다.

#### 날짜 및 시간 설정

장치의 날짜와 시간을 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **매개변수**:
    *   `dateTime` (DateTime): 설정할 날짜와 시간 객체입니다.
    *   `dateTime` (DateTimeOffset): 설정할 날짜와 시간 오프셋 객체입니다.
    *   `year`, `month`, `day`, `hour`, `minute`, `second` (int): 개별 날짜/시간 값입니다.

```csharp
using System;

m3.SetDateTime(DateTime.Now);
m3.SetDateTime(DateTimeOffset.Now);
m3.SetDateTime(2026, 5, 27, 10, 30, 0);
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `datetime` |
| `date` | `String` | O | `yyyy-MM-dd` |
| `time` | `String` | O | `HH:mm:ss` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### NTP 서버 설정

자동 시간 동기화를 위한 NTP 서버를 설정합니다. 이 설정은 다음 재부팅 후 적용됩니다.

*   **필요 StartUp 버전**: `6.4.9` 이상
*   **매개변수**:
    *   `host` (string): NTP 서버의 호스트 이름 또는 IP 주소입니다.

```csharp
m3.SetNtpServer("time.android.com");
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `ntp` |
| `ntp_server` | `String` | O | NTP host |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 시간대 설정

시스템의 기본 시간대를 설정합니다.

*   **필요 StartUp 버전**: `6.5.9` 이상
*   **매개변수**:
    *   `timezone` (string): 시간대 식별자입니다 (예: "Asia/Seoul", "America/New_York").

```csharp
m3.SetTimeZone("Asia/Seoul");
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `timezone` |
| `timezone` | `String` | O | IANA timezone ID |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### NTP 서버 조회

현재 설정된 NTP 서버 주소를 조회합니다.

*   **지원 모델**: `US20`, `US30`
*   **반환값**: NTP 서버 주소 문자열입니다.

```csharp
string ntpServer = m3.GetNtpServer();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.


#### NTP 동기화 간격 조회

현재 설정된 NTP 동기화 간격을 조회합니다.

*   **지원 모델**: `US20`, `US30`
*   **반환값**: 밀리초(ms) 단위의 NTP 동기화 간격(int)입니다.

```csharp
int ntpInterval = m3.GetNtpInterval();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.


#### 시간대 조회

시스템의 현재 기본 시간대를 조회합니다.

*   **반환값**: 시간대 식별자 문자열입니다.

```csharp
string timeZone = m3.GetTimeZone();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.


---

### Usb API

장치의 USB 연결 모드를 구성합니다.

#### USB 모드를 MTP로 설정

USB 연결 모드를 MTP(Media Transfer Protocol)로 설정합니다.

*   **지원 모델**: `US20`, `US30`
*   **필요 StartUp 버전**: `6.5.10` 이상

```csharp
m3.SetUsbModeMtp();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `usb_setting` |
| `usb_mode` | `String` | O | `mtp` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### USB 모드를 RNDIS로 설정

USB 연결 모드를 RNDIS(USB 테더링)로 설정합니다.

*   **지원 모델**: `US20`, `US30`
*   **필요 StartUp 버전**: `6.5.10` 이상

```csharp
m3.SetUsbModeRndis();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `usb_setting` |
| `usb_mode` | `String` | O | `rndis` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### USB 모드를 MIDI로 설정

USB 연결 모드를 MIDI로 설정합니다.

*   **지원 모델**: `US20`, `US30`
*   **필요 StartUp 버전**: `6.5.10` 이상

```csharp
m3.SetUsbModeMidi();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `usb_setting` |
| `usb_mode` | `String` | O | `midi` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### USB 모드를 PTP로 설정

USB 연결 모드를 PTP(Picture Transfer Protocol)로 설정합니다.

*   **지원 모델**: `US20`, `US30`
*   **필요 StartUp 버전**: `6.5.10` 이상

```csharp
m3.SetUsbModePtp();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `usb_setting` |
| `usb_mode` | `String` | O | `ptp` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### USB 데이터 비활성화 (충전 전용)

USB 데이터 연결을 비활성화합니다 (충전 전용).

*   **지원 모델**: `US20`, `US30`
*   **필요 StartUp 버전**: `6.5.10` 이상

```csharp
m3.SetUsbModeNone();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `usb_setting` |
| `usb_mode` | `String` | O | `none` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### <a id="sd-usb-storage-mounting"></a>SD 카드·USB 저장장치 마운트 차단 설정

USB 연결 모드와 독립적으로 SD 카드·USB 저장장치의 마운트를 차단하거나 허용합니다.

*   **지원 모델**: 모든 모델
*   **필요 StartUp 버전**: `6.9.0` 이상
*   **blocked**: `true`이면 마운트를 차단하고 현재 마운트된 대상 장치를 언마운트합니다. `false`이면 차단을 해제하고 연결된 대상 장치 중 마운트되지 않은 장치의 마운트를 시도합니다.
*   **resultAction**: 선택적인 결과 브로드캐스트 Action입니다. `null` 또는 빈 문자열이면 전달하지 않습니다.

```csharp
m3.SetSdUsbStorageMountingBlocked(true);
m3.SetSdUsbStorageMountingBlocked(false);

// 결과를 받을 리시버를 먼저 등록한 후 호출합니다.
m3.SetSdUsbStorageMountingBlocked(true, "com.example.USB_RESULT");

// StartUp API 그룹을 통해서도 호출할 수 있습니다.
m3.StartUp.SetSdUsbStorageMountingBlocked(true);
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `usb_setting` |
| `block_sd_usb_storage_mounting` | `Boolean` | 마운트 설정 변경 시 | `true`: 차단, `false`: 허용 |
| `usb_result_action` | `String` | X | 결과를 수신할 Action |

`block_sd_usb_storage_mounting`은 문자열이 아닌 Boolean으로 전달해야 하며, 생략하면 기존 마운트 설정을 유지합니다.
이 API는 `usb_mode`를 전달하지 않으므로 USB 연결 모드는 유지됩니다. 기존 USB 모드 설정 API는 마운트 설정을 변경하지 않습니다.
StartUp 6.9.0 규격에서는 `usb_mode` 생략·빈 문자열·`unchanged`가 USB 연결 모드 유지에 해당합니다.
직접 Broadcast로 두 설정을 함께 변경할 때만 같은 Intent에 `usb_mode`를 추가합니다.

`usb_result_action`을 지정하면 해당 Action으로 다음 결과를 비동기 수신합니다.

| 결과 Extra | 타입 | 설명 |
|---|---|---|
| `usb_success` | `Boolean` | StartUp이 보고한 처리 성공 여부 |
| `usb_error_message` | `String` | 실패 시 오류 메시지 |

요청 전에 리시버를 등록해야 합니다. SDK는 결과 리시버를 자동 등록하거나 결과를 기다리지 않습니다.
브로드캐스트 전송 완료 자체는 설정 적용 성공을 의미하지 않으며, 응답 미수신을 성공으로 판단하지 마세요.
현재 USB 모드 조회 API는 PC 연결 모드 조회이며 SD/USB 저장장치 마운트 상태 조회가 아닙니다.

StartUp 6.9.0의 Broadcast 수신 경로는 요청용 USB 설정을 활성화하므로 화면의
`Enable USB Settings`(`Use for USB`) 체크를 먼저 켤 필요가 없습니다.
이 호출이 화면 체크 값이나 저장된 작업 설정을 함께 갱신하는 것은 아닙니다.
처리는 작업 큐에서 수행되므로 결과가 지연될 수 있습니다.
정책 변경 후 볼륨 처리가 실패하면 이미 바뀐 정책이 유지될 수 있습니다.
즉, `usb_success=false`가 이전 상태로의 복원을 의미하지 않습니다.
직접 Broadcast로 모드와 마운트를 함께 변경하는 경우에도 중간 실패 시 앞선 변경의 자동 복원을 보장하지 않습니다.

#### 현재 USB 모드 조회

현재 USB 연결 모드를 조회합니다.

*   **반환값**: 현재 활성화된 USB 모드를 나타내는 문자열 목록입니다. 활성화된 모드가 없으면 빈 목록을 반환합니다.

```csharp
using System.Collections.Generic;

IList<string> usbModes = m3.GetCurrentUsbModes();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.


---

### Wifi API

Wi-Fi 설정 및 구성을 제어합니다.

#### Wi-Fi MAC 주소 조회

장치의 Wi-Fi MAC 주소를 조회합니다.

*   **필요 StartUp 버전**: `6.4.11` 이상
*   **반환값**: Wi-Fi MAC 주소 문자열입니다.

```csharp
using System.Threading;
using M3Sdk.Xamarin;

CancellationToken cancellationToken = CancellationToken.None;

// Task
string wifiMac = await m3.GetWifiMacAsync();
string wifiMacWithCancel = await m3.GetWifiMacAsync(cancellationToken);

// Callback
IM3Cancelable request = m3.GetWifiMac((result, error) =>
{
    if (error != null)
        return;

    string wifiMacFromCallback = result;
});
```

**브로드캐스트 요청** (`system`)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `get_wifi_mac` |

*   **Response action**: `com.android.server.startupservice.system.response`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `get_wifi_mac` | `String` | Wi-Fi MAC 주소 |

> 일반 MDM 웹 콘솔은 응답 Broadcast를 수신하지 못할 수 있습니다. 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션을 사용하세요.


#### Factory Wi-Fi MAC 주소 조회

장치의 factory Wi-Fi MAC 주소를 조회합니다. 이 API는 `GetWifiMacAsync()`와 다릅니다. StartUp의 factory MAC API를 사용하므로, 장치가 Wi-Fi AP에 연결된 이력이 없어도 device factory Wi-Fi MAC을 조회할 수 있습니다.

Wi-Fi AP에 연결되어 있을 필요는 없지만, Wi-Fi는 켜져 있어야 합니다. Wi-Fi가 꺼져 있으면 StartUp에서 factory Wi-Fi MAC을 반환하지 못할 수 있습니다.

*   **필요 StartUp 버전**: `6.7.3` 이상
*   **반환값**: `FactoryWifiMacResult`

```csharp
using Android.Content;
using System.Threading;
using M3Sdk.Xamarin;
using M3Sdk.Xamarin.Startup;

CancellationToken cancellationToken = CancellationToken.None;

// Task
FactoryWifiMacResult result = await m3.GetFactoryWifiMacAsync();
FactoryWifiMacResult resultWithCancel = await m3.GetFactoryWifiMacAsync(cancellationToken);

if (result.IsSuccess)
{
    string factoryWifiMac = result.MacAddress;
}
else
{
    string error = result.ErrorMessage;
}

// Callback
IM3Cancelable request = m3.GetFactoryWifiMac((callbackResult, error) =>
{
    if (error != null)
        return;

    if (callbackResult.IsSuccess)
    {
        string factoryWifiMacFromCallback = callbackResult.MacAddress;
    }
});
```

**브로드캐스트 요청** (`system`)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `get_factory_wifi_mac` |

*   **Response action**: `com.android.server.startupservice.system.response`

| 응답 Extra | 타입 | 값 |
|---|---|---|
| `get_factory_wifi_mac` | `String` | Factory Wi-Fi MAC 주소 |
| `get_factory_wifi_mac_success` | `Boolean` | 조회 성공 여부 |
| `get_factory_wifi_mac_error_message` | `String` | 실패 상세 |

> 일반 MDM 웹 콘솔은 응답 Broadcast를 수신하지 못할 수 있습니다. 결과가 필요하면 응답 action을 수신하는 Android 애플리케이션을 사용하세요.


#### Wi-Fi 활성화 상태 설정

장치의 Wi-Fi를 활성화하거나 비활성화합니다.

이 API는 StartUp에서 처리합니다. Android 10 이상에서는 일반 Android 앱이 Wi-Fi를 직접 제어할 수 없으므로, StartUp이 system 또는 privileged app으로 배포되어 있어야 합니다.

*   **필요 StartUp 버전**: `6.8.5` 이상 (`SM24`는 `6.8.3` 이상)
*   **지원 모델**: `SM20`, `SL20`, `SL20P`, `SL20K`, `US20`, `US30`, `UL20` (`UL20F/W/WF` 포함), `UL30`, `SM24`, `SM25`, `PC10`, `WD10`
*   **매개변수**:
    *   `enabled` (bool): `true`이면 Wi-Fi 활성화, `false`이면 Wi-Fi 비활성화

```csharp
m3.SetWifiEnabled(true);
m3.SetWifiEnabled(false);
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_enabled` |
| `enabled` | `Boolean` | O | `true` 또는 `false` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 캡티브 포털 감지 (Captive Portal Detection)

장치가 캡티브 포털(공용 Wi-Fi 로그인 페이지)을 감지할지 여부를 제어합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **미지원 모델**: `SL20`

```csharp
m3.EnableCaptivePortalDetection();
m3.DisableCaptivePortalDetection();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `captive_portal` |
| `value` | `Int` | O | 활성화 `1`, 비활성화 `0` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("value", 1);
    config.SaveStartUpConfig("captive_portal", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `captive_portal` |
| `value` | `Int` | O | `0` 끄기, `1` 켜기 |

#### 주파수 대역 제어 (Frequency Band Control)

Wi-Fi 주파수 대역 사용을 제한합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **미지원 모델**: `SM15`, `SL10`, `SL10K`

```csharp
m3.AllowAllWifiFrequencyBand();          // 모든 대역 허용
m3.AllowOnly2_4GHzWifiFrequencyBand();   // 2.4GHz 대역만 허용
m3.AllowOnly5GHzWifiFrequencyBand();     // 5GHz 대역만 허용
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_freq_band` |
| `value` | `Int` | O | 전체 `0`, 2.4 GHz `1`, 5 GHz `2` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("value", 0);
    config.SaveStartUpConfig("wifi_freq_band", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_freq_band` |
| `value` | `Int` | O | `0` 전체, `1` 2.4 GHz, `2` 5 GHz |

#### Wi-Fi 국가 코드 설정

Wi-Fi 국가 코드를 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **미지원 모델**: `SL10`, `SL10K`
*   **매개변수**:
    *   `countryCode` (string): ISO 3166-1 alpha-2 국가 코드 (예: "US", "KR").

```csharp
m3.SetWifiCountry("KR");
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_country_code` |
| `value` | `String` | O | 2자리 국가 코드 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("value", "KR");
    config.SaveStartUpConfig("wifi_country_code", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_country_code` |
| `value` | `String` | O | 두 글자 국가 코드. 예: `KR` |

#### 개방형 네트워크 알림 (Open Network Notification)

사용 가능한 개방형 Wi-Fi 네트워크가 있을 때 알림을 받을지 여부를 제어합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상

```csharp
m3.EnableOpenNetworkNotification();
m3.DisableOpenNetworkNotification();
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_open_noti` |
| `value` | `Int` | O | 활성화 `1`, 비활성화 `0` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("value", 0);
    config.SaveStartUpConfig("wifi_open_noti", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_open_noti` |
| `value` | `Int` | O | `0` 끄기, `1` 켜기 |

#### 로밍 구성 (Roaming Configuration)

Wi-Fi 로밍 파라미터를 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **미지원 모델**: `SL10`, `SL10K`

##### 로밍 트리거 설정

로밍 스캔을 시작할 신호 강도(RSSI) 임계값을 설정합니다.

*   **인덱스(Index)**:
    *   `0`: -80dBm
    *   `1`: -75dBm
    *   `2`: -70dBm
    *   `3`: -65dBm
    *   `4`: -60dBm

```csharp
m3.SetRoamingTrigger(index);
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_roam_trigger` |
| `value` | `String` | O | SDK index의 문자열 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

###### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

SL20, SL20K, SL20P는 모델에 맞는 값을 직접 받습니다. 예제는 인덱스를 쓰는 모델을 기준으로 합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("value", "1");
    config.SaveStartUpConfig("wifi_roam_trigger", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_roam_trigger` |
| `value` | `String` | O | 모델에 맞는 로밍 트리거 설정값을 문자열로 전달 |

##### 로밍 델타 설정

새로운 AP로 로밍하기 위해 필요한 최소 신호 차이를 설정합니다.

*   **인덱스(Index)**:
    *   `0`: 30dB
    *   `1`: 25dB
    *   `2`: 20dB
    *   `3`: 15dB
    *   `4`: 10dB
    *   `5`: 5dB
    *   `6`: 0dB

```csharp
m3.SetRoamingDelta(index);
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_roam_delta` |
| `value` | `String` | O | SDK index의 문자열 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

###### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

SL20, SL20K, SL20P는 모델에 맞는 값을 직접 받습니다. 예제는 인덱스를 쓰는 모델을 기준으로 합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("value", "2");
    config.SaveStartUpConfig("wifi_roam_delta", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_roam_delta` |
| `value` | `String` | O | 모델에 맞는 로밍 델타 설정값을 문자열로 전달 |

##### 로밍 주기 설정

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

인덱스를 쓰는 모델에서 `"6"`은 30초입니다. SL20, SL20K, SL20P는 모델에 맞는 값을 직접 받습니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutString("value", "6");
    config.SaveStartUpConfig("wifi_roam_period", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_roam_period` |
| `value` | `String` | O | 모델에 맞는 로밍 주기를 문자열로 전달 |

#### Wi-Fi 절전 정책 (Wi-Fi Sleep Policy)

Wi-Fi가 언제 절전 모드로 들어갈지 제어합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상

```csharp
m3.SetWifiSleepPolicyNever();         // 항상 켜짐 (절전 안 함)
m3.SetWifiSleepPolicyPluggedOnly();   // 충전 중일 때만 켜짐
m3.SetWifiSleepPolicyAlways();        // 화면이 꺼지면 절전 모드 허용
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_sleep` |
| `value` | `Int` | O | 안 함 `0`, 충전 중만 `1`, 항상 `2` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("value", 0);
    config.SaveStartUpConfig("wifi_sleep", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_sleep` |
| `value` | `Int` | O | `0` 안 함, `1` 충전 중만, `2` 항상 |

#### Wi-Fi 안정성 (Wi-Fi Stability)

Wi-Fi 성능을 최적화합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **참고**: Android 13 이상에서는 지원되지 않습니다.

```csharp
m3.SetWifiStabilityNormal(); // 균형 모드
m3.SetWifiStabilityHigh();   // 성능 중심 (배터리 소모 증가)
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_stability` |
| `value` | `Int` | O | 일반 `1`, 높음 `2` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutInt("value", 1);
    config.SaveStartUpConfig("wifi_stability", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_stability` |
| `value` | `Int` | O | `1` 일반, `2` 높음 |

#### Wi-Fi 채널 설정

사용할 Wi-Fi 채널을 설정합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **미지원 모델**: `SM15`, `SL10`, `SL10K`
*   **매개변수**:
    *   `channels` (params int[]): 활성화할 채널 목록 (예: 1, 6, 11, 36).

```csharp
m3.SetWifiChannel(1, 6, 11, 36);
```

**브로드캐스트 요청** (`config`, 레거시, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.config`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `wifi_channel` |
| `value` | `String[]` | O | 채널 번호 문자열 배열 |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

##### 저장 후 적용

저장을 마치면 [StartUp 설정 저장 및 적용](#startup-설정-저장-및-적용)을 참고해 한 번에 적용합니다.

```csharp
using (var extras = new Bundle())
{
    extras.PutStringArray("value", new[] { "1", "6", "11" });
    config.SaveStartUpConfig("wifi_channel", extras);
}
```

**브로드캐스트 요청** (`config.save`, 저장만)

*   **Action**: `com.android.server.startupservice.config.save`
*   **Target package**: `com.m3.startup`

| Extra | 타입 | 필수 | 값 |
| --- | --- | --- | --- |
| `setting` | `String` | O | `wifi_channel` |
| `value` | `String[]` | O | 채널 번호의 문자열 배열 |

#### 네트워크 관리 (Network Management)

##### 액세스 포인트 설정

Wi-Fi 액세스 포인트(AP)를 구성합니다.

*   **필요 StartUp 버전**: `6.2.14` 이상
*   **매개변수**:
    *   `accessPoint` (AccessPoint): 설정할 Wi-Fi 액세스 포인트 객체입니다. `AccessPoint.CreateBuilder()`를 사용하여 생성할 수 있습니다.

```csharp
using M3Sdk.Xamarin.Startup;

var accessPoint = AccessPoint.CreateBuilder()
    .SetSsid("M3-WiFi")
    .SetSecurity("WPA2")
    .SetPassword("password")
    .SetHiddenSsid(false)
    .Build();

m3.SetAccessPoint(accessPoint);
```

`AccessPoint`는 생성자 또는 `AccessPoint.Builder`로 생성할 수 있으며, 필수 속성은 `Ssid`, `Security`입니다. 선택 값으로 `Password`, `EnableStatic`, `IpAddress`, `Mask`, `Gateway`, `Dns`, `MacRandom`, `HiddenSsid`를 설정할 수 있습니다. 빌더 메서드는 `SetSsid`, `SetSecurity`, `SetPassword`, `SetEnableStatic`, `SetIpAddress`, `SetMask`, `SetGateway`, `SetDns`, `SetMacRandom`, `SetHiddenSsid`, `Build`입니다.

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `access_point` |
| `ssid` | `String` | O | SSID |
| `security` | `Int` | O | 없음 `0`, WEP `1`, WPA/WPA2 PSK `2`, 802.1x EAP `3` |
| `password` | `String` | X | Password |
| `static_enable` | `Boolean` | X | 정적 IP 사용 여부 |
| `ip_address` | `String` | X | IP address |
| `mask` | `String` | X | Subnet mask |
| `gateway` | `String` | X | Gateway |
| `dns` | `String` | X | DNS |
| `mac_random` | `Int` | X | 랜덤 MAC `0`(기본값), 기기 MAC `1` |
| `hidden_ssid` | `Boolean` | X | Hidden SSID |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.

직접 Broadcast의 `security`와 `mac_random`은 StartUp receiver의 wire type인 `Int`를 사용합니다.
선택값을 생략하면 `static_enable=false`, `mac_random=0`, `hidden_ssid=false`로 처리하며 나머지 선택 `String` extra는 `null`로 처리합니다.


##### 저장된 Wi-Fi 네트워크 초기화

저장된 모든 Wi-Fi 네트워크를 제거합니다.

*   **필요 StartUp 버전**: `6.4.11` 이상

```csharp
m3.ClearSavedWifiNetworks();
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `remove_all_wifi` |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


##### Wi-Fi 네트워크 제거

특정 Wi-Fi 네트워크를 제거합니다.

*   **필요 StartUp 버전**: `6.4.11` 이상
*   **매개변수**:
    *   `ssid` (string): 제거할 네트워크의 SSID입니다.

```csharp
m3.RemoveWifiNetwork("M3-WiFi");
```

**브로드캐스트 요청** (`system`, StartUp 저장 없이 적용)

*   **Action**: `com.android.server.startupservice.system`
*   **Target package**: 지정하지 않음 (implicit broadcast)

| Extra | 타입 | 필수 | 값 |
|---|---|---|---|
| `setting` | `String` | O | `remove_wifi_by_ssid` |
| `ssid` | `String` | O | 제거할 SSID |

> 단방향 요청입니다. Broadcast 전송은 실제 설정 적용 성공을 보장하지 않습니다. MDM에서 적용 상태를 별도로 확인하세요.


#### 기기별 Wi-Fi 설정 (Device Specific Wi-Fi Settings)

다음 함수들은 특정 기기 모델에서만 지원됩니다.

##### 로밍 임계값 조회

현재 설정된 Wi-Fi 로밍 임계값을 조회합니다.

*   **지원 모델**: `US20`, `US30`
*   **반환값**: 음수 `int` 값의 로밍 임계값입니다.

```csharp
int roamingThreshold = m3.GetRoamingThreshold();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.


##### 로밍 델타값 조회

현재 설정된 Wi-Fi 로밍 델타값을 조회합니다.

*   **지원 모델**: `US20`, `US30`
*   **반환값**: `int` 형태의 로밍 델타값입니다.

```csharp
int roamingDelta = m3.GetRoamingDelta();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.


##### Wi-Fi 주파수 대역 조회

현재 선호하는 Wi-Fi 주파수 대역 설정을 조회합니다.

*   **지원 모델**: `US20`, `US30`
*   **반환값**: 주파수 대역을 나타내는 `int` 값입니다:
    *   `0`: 자동 (Automatic)
    *   `1`: 2.4 GHz 전용
    *   `2`: 5 GHz 전용

```csharp
int frequencyBand = m3.GetWifiFrequencyBand();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.


##### Wi-Fi 국가 코드 조회

현재 설정된 Wi-Fi 국가 코드를 조회합니다.

*   **지원 모델**: `US20`, `US30`
*   **반환값**: `string` 형태의 국가 코드입니다. 설정값이 없으면 빈 문자열을 반환합니다.

```csharp
string countryCode = m3.GetWifiCountryCode();
```

**브로드캐스트 요청**

직접 명령 Broadcast를 지원하지 않습니다. 이 API는 Android 시스템 설정 또는 sticky system Broadcast를 직접 읽으며 명령 Broadcast를 보내지 않습니다.
