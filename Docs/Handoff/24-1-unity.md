# 24-1 어셈블리 검증 기록

[PR #10](https://github.com/ericsw2727/museum/pull/10)의 최종 커밋 [`c85dfb1`](https://github.com/ericsw2727/museum/commit/c85dfb1c2c8b2210aeb10edefb47a96e6bd362c4)을 2026-12-30에 Windows에서 확인했다. 황유민의 기존 구현과 Roslyn 시험 기록은 아래에 보존했다. 유성원이 Unity 6000.6.3f1에서 추가로 확인한 결과는 다음과 같다.

| 순서 | 검사 | 종료 코드 | 확인한 결과 |
|---|---|---:|---|
| 1 | EditMode | 0 | `Museum.Tests.EditMode` 5건 모두 통과. 실패와 건너뜀 0건 |
| 2 | 임시 Probe.cs 추가 후 컴파일 | 1 | `Probe.cs(1,75): error CS0246`에서 `UnityEngine`을 찾지 못함. 의도한 차단 |
| 3 | Probe.cs와 .meta를 Assets 밖으로 옮기고 재컴파일 | 0 | 컴파일 복구 |
| 4 | Windows 빌드 | 0 | `MUSEUM_BUILD_OK`, 새 `Windows/MuseumRestoration.exe` 생성 |
| 5 | DX11 창 모드 자동 완주 | 0 | `MUSEUM_SMOKE_OK`, PASS 558줄, 유물 261개와 청소 211곳 완료 후 재개관. 스크린샷 69개 |

원본과 격리한 별도 프로젝트로 시험했다. `git archive c85dfb1 -- Assets Packages ProjectSettings Tools`를 빈 폴더에 풀고 그 안에 `Builds`를 만든다. 아래 `$editor`는 설치된 Unity.exe 경로이고 `$copy`는 복사본 절대 경로다. EditMode에는 `-quit`을 붙이지 않는다.

```powershell
# 각 단계는 앞 단계의 프로세스가 종료된 뒤 실행한다.
& $editor -batchmode -nographics -projectPath $copy -runTests -testPlatform EditMode -assemblyNames Museum.Tests.EditMode -testResults "$copy/Builds/EditMode.xml" -logFile "$copy/Builds/EditMode.log" | Out-Null
# 아래 Probe.cs 추가 후, 제거 후 각각 실행하고 로그 이름은 Probe, Recovery로 구분한다.
& $editor -batchmode -nographics -quit -projectPath $copy -logFile "$copy/Builds/Probe.log" | Out-Null
powershell -NoProfile -ExecutionPolicy Bypass -File "$copy/Tools/BuildGallery.ps1"
powershell -NoProfile -ExecutionPolicy Bypass -File "$copy/Tools/TestGallery.ps1"
```

빌드와 완주는 새 복사본에서 한 번 실행했다. [32-1의 세 회차](32-1-windows.md)와 별개다. 원본 로그, 생성된 플레이어, 임시 결함 파일은 Git에 포함하지 않는다.

## 24-1 작업 순서

1. [x] Core와 Common을 독립 어셈블리로 만들고 각각 컴파일한다.
2. [x] 기존 자동 완주 코드는 그대로 두고 EditMode 단위 시험을 연결한다. `MuseumGame`의 partial 선언 20개가 모두 기존 어셈블리에 남는다.
3. [x] Core에서 UnityEngine 참조를 거부하는지 Roslyn으로 검사하고 Unity 재현 절차를 남긴다.

### 24-1 검사 기록

- Unity 6000.6.3f1 배포본의 Test Framework 1.8.0 및 NUnit 2.1.0 패키지 명세와 잠금 파일을 대조했다. 새 파일의 .meta 누락과 GUID 중복은 없었다.
- 배포본의 참조 DLL과 .NET Standard 2.1을 사용해 Roslyn으로 Core, Common, 기존 런타임 55개, 에디터 3개, EditMode 시험 1개 파일을 각각 해당 어셈블리로 컴파일했다. 생성된 Core와 Common DLL은 모두 `netstandard`만 참조했다. 에디터 및 NUnit 참조를 뺀 런타임 컴파일도 통과했다.
- 별도 폴더에서 같은 Core 소스에 `typeof(UnityEngine.Vector3)`를 추가했다. 엔진 DLL을 참조하면 종료 코드 0, asmdef의 `noEngineReferences`에 따라 엔진 DLL을 제외하면 CS0246 한 건과 종료 코드 1을 확인했다. 이 검사는 Unity가 참조를 구성하는 과정까지 검증하지 않는다.

### 복사본에서 재현하는 순서

1. 프로젝트 복사본에서 Unity 6000.6.3f1을 열고 Test Runner의 EditMode 탭에서 `Museum.Tests.EditMode`를 실행한다. [시험 5건](../../Assets/_Project/Code/Tests/EditMode/AssemblyBoundaryTests.cs)은 Core와 Common의 에디터 및 플레이어 참조 4건과 시험 어셈블리의 플레이어 제외 1건이다.
2. 복사본의 `Assets/_Project/Code/Core/Probe.cs`에 아래 한 줄을 저장한다. 이 파일에서 UnityEngine을 찾지 못해 CS0246이 발생하는지 확인한다. Project 창에서 Probe.cs를 삭제하고 컴파일 오류가 사라지는지 확인한다.

   ```csharp
   internal static class Probe { internal static System.Type Value => typeof(UnityEngine.Vector3); }
   ```

3. [32-1 재현 절차](32-1-windows.md#재현-절차)를 `c85dfb1`에 적용해 Windows 빌드와 자동 완주 결과를 기록한다.
