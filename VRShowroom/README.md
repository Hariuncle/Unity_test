# VR Showroom — Unity XR 인터랙티브 쇼룸

Unity + XR Interaction Toolkit 3.x 기반의 VR 콘텐츠입니다. 별도의 3D 모델/에셋 없이
**런타임에 공간 전체를 코드로 생성**하므로, 스크립트만 임포트하면 바로 동작합니다.

## 기능

- 절차적으로 생성되는 쇼룸 공간 (바닥/벽/조명/전시 받침대)
- 컨트롤러로 전시품 **잡기 / 던지기** (물리 + 햅틱 + 하이라이트 피드백)
- 월드 공간 UI 패널의 버튼으로 **환경 테마 전환** (Studio / Sunset / Night)
- Quest(스탠드얼론) 및 PCVR(OpenXR) 양쪽 지원

## 요구 사항

- Unity **2022.3 LTS** 이상
- 패키지 (이미 `Packages/manifest.json`에 명시됨):
  - XR Interaction Toolkit 3.0+
  - XR Plugin Management + OpenXR Plugin
  - Input System
  - TextMeshPro

## 셋업 절차

1. **프로젝트 열기**
   - Unity Hub에서 `VRShowroom` 폴더를 프로젝트로 추가하고 엽니다.
   - 처음 열 때 패키지가 자동으로 복원됩니다.

2. **XR Plugin 활성화**
   - `Edit > Project Settings > XR Plug-in Management`
   - PC 탭과 Android(Quest) 탭 모두에서 **OpenXR** 체크
   - OpenXR 설정에서 사용할 컨트롤러 프로파일 추가
     (예: *Oculus Touch Controller Profile*)

3. **Input System 활성화**
   - `Project Settings > Player > Active Input Handling` → **Input System Package (New)** 또는 **Both**

4. **XR Origin 추가** (씬에 한 번)
   - 빈 씬에서 `GameObject > XR > XR Origin (VR)` 생성
   - 자동으로 `XR Interaction Manager`도 함께 생성됩니다.
   - 컨트롤러에 **Ray Interactor** + **Near-Far** 또는 **Direct Interactor**가 포함됩니다.
   - UI 클릭을 위해 컨트롤러의 Ray Interactor에 `UI` 레이어 상호작용이 켜져 있는지 확인하고,
     씬에 `XR UI Input Module`이 있는 `EventSystem`을 둡니다.

5. **쇼룸 생성기 추가**
   - 빈 GameObject 하나 생성 → 이름을 `Showroom`으로 변경
   - **`ShowroomApp`** 컴포넌트 하나만 부착
   - 이 컴포넌트가 공간 생성 / 환경 테마 / UI 패널을 자동으로 구성·연결합니다.

6. **재생(Play)**
   - 에디터에서 Play하면 빈 씬에 쇼룸이 즉시 생성됩니다.
   - Quest 등 실기기 테스트는 Android 빌드 후 디바이스에 설치하세요.

## 스크립트 구조

| 파일 | 역할 |
|---|---|
| `ShowroomApp.cs` | 단일 진입점. 나머지 컴포넌트를 자동 부착·연결 |
| `ShowroomBootstrapper.cs` | 바닥/벽/조명/받침대/전시품을 절차적으로 생성 |
| `GrabbableObject.cs` | 전시품 잡기·던지기 인터랙션 + 햅틱/하이라이트 |
| `EnvironmentController.cs` | 조명/안개 테마 전환 (Studio/Sunset/Night) |
| `ShowroomUIPanel.cs` | 월드 공간 UI 패널 + 테마 변경 버튼 |

## 커스터마이징

- **공간 크기 / 받침대 수**: `ShowroomBootstrapper`의 인스펙터 값 (`roomSize`, `pedestalCount` 등)
- **테마 추가**: `EnvironmentController.themes` 배열에 `EnvironmentTheme` 항목 추가
  (비워두면 기본 3종이 자동 생성됨)
- **UI 위치**: `ShowroomUIPanel.panelPosition`

## 주의 사항

- 머티리얼은 URP의 `Universal Render Pipeline/Lit`을 우선 사용하고, 없으면 Built-in `Standard`로
  폴백합니다. URP 프로젝트라면 그래픽 설정에 URP Asset이 지정되어 있어야 색상이 올바르게 보입니다.
- 잡기 인터랙션은 컨트롤러에 Direct 또는 Ray Interactor가 있어야 동작합니다 (4번 단계 참조).
