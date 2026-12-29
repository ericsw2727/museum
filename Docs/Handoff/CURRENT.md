# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다. 한 번에 한 명씩 맡고, `main`에 반영된 인계 내용을 기준으로 이어받는다.

- 담당자: 황유민
- 카드: [24-1 `Core`, `Common`, 단위 시험의 asmdef](../Design/24-code-structure.md#9-작업-카드와-완료-조건)
- 브랜치: client/24-1
- 끝난 것: `715429c`에서 Core와 Common을 분리하고 `9009313`에서 EditMode 시험 환경을 구성했다. [기존 완료 기록](DONE.md)은 병합 기준으로 관리한다.
- 하던 것: 24-1의 구현과 Roslyn 검사를 마쳤다. Unity 에디터 검증과 팀 검토는 남아 있다.
- 다음 할 일: Unity 6000.6.3f1에서 아래 재현 절차를 실행해 결과를 남긴다.
- 막힌 것: 이 PC에는 Unity 에디터가 설치되어 있지 않아 EditMode 실행, Windows 빌드 및 자동 완주는 안 함.
- 검사: 기존 게임 코드와 새 시험 코드가 컴파일됐다. Core에서 UnityEngine을 사용하는 대조 시험은 예상대로 CS0246으로 실패했다.

## 24-1 작업 순서

1. [x] Core와 Common을 독립 어셈블리로 만들고 각각 컴파일한다.
2. [x] 기존 자동 완주 코드는 그대로 두고 EditMode 단위 시험을 연결한다. `MuseumGame`의 partial 선언 20개가 모두 기존 어셈블리에 남는다.
3. [x] Core에서 UnityEngine 참조를 거부하는지 Roslyn으로 검사하고 Unity 재현 절차를 남긴다.

### 24-1 검사 기록

- Unity 6000.6.3f1 배포본의 Test Framework 1.8.0 및 NUnit 2.1.0 패키지 명세와 잠금 파일을 대조했다. 새 파일의 .meta 누락과 GUID 중복은 없었다.
- 배포본의 참조 DLL과 .NET Standard 2.1을 사용해 Roslyn으로 Core, Common, 기존 런타임 55개, 에디터 3개, EditMode 시험 1개 파일을 각각 해당 어셈블리로 컴파일했다. 생성된 Core와 Common DLL은 모두 `netstandard`만 참조했다. 에디터 및 NUnit 참조를 뺀 런타임 컴파일도 통과했다.
- 별도 폴더에서 같은 Core 소스에 `typeof(UnityEngine.Vector3)`를 추가했다. 엔진 DLL을 참조하면 종료 코드 0, asmdef의 `noEngineReferences`에 따라 엔진 DLL을 제외하면 CS0246 한 건과 종료 코드 1을 확인했다. 이 검사는 Unity가 참조를 구성하는 과정까지 검증하지 않는다.

### Unity에서 남은 확인

1. 프로젝트 복사본에서 Unity 6000.6.3f1을 열고 Test Runner의 EditMode 탭에서 `Museum.Tests.EditMode`를 실행한다. [시험 5건](../../Assets/_Project/Code/Tests/EditMode/AssemblyBoundaryTests.cs)은 Core와 Common의 에디터 및 플레이어 참조 4건과 시험 어셈블리의 플레이어 제외 1건이다.
2. 복사본의 `Assets/_Project/Code/Core/Probe.cs`에 아래 한 줄을 저장한다. 이 파일에서 UnityEngine을 찾지 못해 CS0246이 발생하는지 확인한다. Project 창에서 Probe.cs를 삭제하고 컴파일 오류가 사라지는지 확인한다.

   ```csharp
   internal static class Probe { internal static System.Type Value => typeof(UnityEngine.Vector3); }
   ```

3. [32-1 재현 절차](32-1-windows.md#재현-절차)를 이 브랜치에 적용해 Windows 빌드와 자동 완주 결과를 기록한다.

## 32-1 인계 기록

- 재시험은 에디터 경로만 바꾼 빌드 스크립트 사본으로 진행했다. `Tools/BuildGallery.ps1`은 `C:\Program Files\Unity\Hub\Editor\6000.6.3f1`에 Unity가 있어야 동작한다.
- 20시 10분 시도는 Unity 라이선스 초기화 시간 초과 뒤 `0xE0000001`로 끝났다. Windows 사용자 세션에서 다시 실행한 뒤에는 재현되지 않았다.
- 시험은 모두 같은 PC에서 회차마다 새 폴더로 진행했다. 별도의 PC에서는 시험 안 함.

## 22-2 인계 기록

1. [x] 원화 11개의 제작 기록과 PNG 생성 정보, 아이콘 8개와 효과음 25개의 생성 코드, 게임용 주아체 버전과 OFL을 확인했다.
2. [x] 캡처 18개와 기획서용 그림 21개의 원본을 대조했다. 폰트 두 파일과 OFL 사본 세 개가 각각 동일하다.
3. [x] 메모리에서 누락, 중복, 대소문자 변경, 근거 파일 누락, 잘못된 추가 경로를 각각 넣어 다섯 경우 모두 검사가 실패하는지 확인했다.

원화 11개의 생성 당시 이용 조건 증빙은 저장소에 없다. 출시 전 제작 계정에서 확인한다.
