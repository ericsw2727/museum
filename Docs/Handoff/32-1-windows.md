# 32-1 Windows 빌드와 자동 검사 기록

**재시험 3회 모두 Windows 빌드와 게임 자동 검사를 통과했다.** 결과는 [재시험 결과](#재시험-결과)에 있다.

**최초 3회는 Unity를 실행하는 단계에서 중단됐다.** 빌드 스크립트는 종료 코드 1을 반환했다. Unity 컴파일과 게임 자동 검사는 안 함. 최초 결과만으로는 게임 코드의 빌드 성공 여부를 판단할 수 없다.

## 최초 시험 환경

- 기준은 [31-1 병합 커밋 `6fd1ebe`](https://github.com/ericsw2727/museum/commit/6fd1ebe265793ed9a62d6abe751f91462df48f70)이다. 세 회차 모두 이 커밋을 사용한다.
- Windows 11 Pro 10.0.26300, PowerShell 7.7.0, Intel Iris Xe Graphics. 시험일은 2026-12-29이며 시각은 한국 시간이다.
- [ProjectVersion.txt](../../ProjectSettings/ProjectVersion.txt)에는 Unity `6000.6.3f1 (45d8eee7de74)`이 지정돼 있다. [BuildGallery.ps1](../../Tools/BuildGallery.ps1#L29)의 실행 경로를 `Test-Path`로 검사한 결과는 `False`다.
- 같은 PC에서 회차마다 새 폴더를 사용했다. `git archive`로 꺼낸 파일 563개의 목록과 압축 무결성을 확인했다. 시작 전 `Library`와 `Builds`가 없었다.

## 최초 결과

| 회차 | 시작 | 스크립트 실행 시간 | 복사본 대조 | 빌드 스크립트 (종료 코드) | Unity 컴파일 | 게임 자동 검사 |
|---|---|---:|---|---|---|---|
| 1 | 18:24:30 | 6.67초 | 522/522 일치 | 실패 (1) | 안 함 | 안 함 |
| 2 | 18:26:03 | 6.08초 | 522/522 일치 | 실패 (1) | 안 함 | 안 함 |
| 3 | 18:26:32 | 5.93초 | 522/522 일치 | 실패 (1) | 안 함 | 안 함 |

매회 `Builds/GalleryCheck`의 `Assets`, `Packages`, `ProjectSettings` 파일을 원본과 바이트 단위로 대조했다. `GalleryBuild.log`와 `Windows/MuseumRestoration.exe`가 생성되지 않아 [TestGallery.ps1](../../Tools/TestGallery.ps1)을 실행하지 않았다. `GalleryTest.log`도 없다.

## 재현 절차

1. 빈 폴더에 `git archive --format=zip 6fd1ebe -- Assets Packages ProjectSettings Tools`의 결과를 풀고 그 폴더에서 아래 명령을 실행한다.
2. `pwsh -NoProfile -NonInteractive -File Tools/BuildGallery.ps1`의 종료 코드 0, `Builds/GalleryBuild.log`의 `MUSEUM_BUILD_OK`, 새 `Builds/Windows/MuseumRestoration.exe`를 모두 확인한다.
3. 빌드가 성공한 경우에만 `pwsh -NoProfile -NonInteractive -File Tools/TestGallery.ps1`을 실행한다. 게임 창을 표시한 상태에서 종료 코드 0과 `Builds/GalleryTest.log`의 `MUSEUM_SMOKE_OK`를 확인한다.
4. 다음 회차는 다른 빈 폴더에서 시작한다. 설치 경로가 준비된 뒤 재시험할 때도 최초 실패 기록을 보존한다.

## 빌드 스크립트 오류

로컬 저장소의 절대 경로만 `<repo>`로 줄였다.

### 1회차

~~~text
Start-Process: <repo>\Docs\Handoff\qa32-run1-_9p7u5o2\Tools\BuildGallery.ps1:29
Line |
  29 |  $result = Start-Process -FilePath $editor -ArgumentList $argsUnity -W …
     |            ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
     | This command cannot be run due to the error: An error occurred trying to start process 'C:\Program
     | Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe' with working directory
     | '<repo>\Docs\Handoff\qa32-run1-_9p7u5o2'. 지정된 파일을 찾을 수 없습니다.
~~~

### 2회차

~~~text
Start-Process: <repo>\Docs\Handoff\qa32-run2-5lcnc8b3\Tools\BuildGallery.ps1:29
Line |
  29 |  $result = Start-Process -FilePath $editor -ArgumentList $argsUnity -W …
     |            ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
     | This command cannot be run due to the error: An error occurred trying to start process 'C:\Program
     | Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe' with working directory
     | '<repo>\Docs\Handoff\qa32-run2-5lcnc8b3'. 지정된 파일을 찾을 수 없습니다.
~~~

### 3회차

~~~text
Start-Process: <repo>\Docs\Handoff\qa32-run3-zpe25fdb\Tools\BuildGallery.ps1:29
Line |
  29 |  $result = Start-Process -FilePath $editor -ArgumentList $argsUnity -W …
     |            ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
     | This command cannot be run due to the error: An error occurred trying to start process 'C:\Program
     | Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe' with working directory
     | '<repo>\Docs\Handoff\qa32-run3-zpe25fdb'. 지정된 파일을 찾을 수 없습니다.
~~~

## 설치 후 재시험 환경

- 실제 에디터는 `C:\Program Files\Unity 6000.6.3f1\Editor\Unity.exe`에 설치됐다. Windows 제품 버전과 Unity 실행 로그 모두 프로젝트 버전 `6000.6.3f1 (45d8eee7de74)`과 일치했다.
- [빌드 스크립트 4행](../../Tools/BuildGallery.ps1#L4)의 Hub 경로가 비어 있어 각 시험 폴더에 `Tools/BuildGallery.Local.ps1`을 만들었다. 원본의 `$editor` 경로만 위 설치 경로로 바꿨다. 빌드 옵션, 게임 코드, 검사 스크립트는 그대로 뒀다.
- 기준 커밋은 `6fd1ebe`다. 재현 절차 2단계에서 `pwsh -NoProfile -NonInteractive -File Tools/BuildGallery.Local.ps1`을 실행한다. 나머지는 위 절차를 따른다.

### 20시 10분 실행 환경 점검

20:10:43에 빌드를 시작해 97.76초 뒤 종료 코드 `-536870911` (`0xE0000001`)로 끝났다. 복사된 프로젝트 파일 522개가 기준과 일치했다. 에디터가 시작된 뒤 라이선스 초기화 시간이 초과됐고, Mono의 `wakeup_pipes_init`과 Unity의 `BuildReportRestService.RunServer`가 호출 스택에 남았다. `MUSEUM_BUILD_OK`와 실행 파일이 없어 게임 자동 검사는 안 함.

같은 명령 실행 환경에서 로컬 TCP 연결을 따로 시험해 `10013 AccessDenied`를 확인했다. 이 결과만으로 라이선스의 유효 여부나 충돌 원인을 단정할 수 없다. 이 시도의 로그는 별도로 보존한다.

~~~text
[Licensing::Module] Error: Timed-out after 60.00s, waiting for Licensing to initialize
Initialize engine version: 6000.6.3f1 (45d8eee7de74)
Crash!!!
[Licensing::Module] Error: Licensing initialization failed after 74.84s
[Licensing::Module] Error: The connection with the Unity Licensing Client has been lost. Attempting to reconnect.
~~~

## 재시험 결과

2026-12-29 20:25부터 Windows 사용자 세션에서 진행했다. 기준 커밋 `6fd1ebe`의 압축본을 회차마다 새 폴더에 풀었다. 빌드 전에 입력 파일 563개의 SHA-256이 기준과 일치하고 `Library`와 `Builds`가 없는지 스크립트로 검사했다. 최초 시험과 같은 PC이며, 별도의 PC에서는 시험 안 함.

| 회차 | 시작 | 빌드 시간 | 빌드 (종료 코드) | 검사 시간 | 게임 자동 검사 (종료 코드) | `PASS` 줄 | 화면 캡처 |
|---|---|---:|---|---:|---|---:|---:|
| 1 | 20:25:07 | 56.30초 | 성공 (0) | 26.51초 | 통과 (0) | 558 | 69 |
| 2 | 20:26:32 | 36.06초 | 성공 (0) | 26.31초 | 통과 (0) | 558 | 69 |
| 3 | 20:27:36 | 35.32초 | 성공 (0) | 26.30초 | 통과 (0) | 558 | 69 |

- 매회 `GalleryBuild.log`의 `MUSEUM_BUILD_OK`, 새 `MuseumRestoration.exe`, `GalleryTest.log`의 `MUSEUM_SMOKE_OK`를 확인했다.
- 빌드 로그에 `error CS`, `Shader error`, `BuildFailed`가 없다. 세 회차의 `PASS` 줄은 내용과 순서가 같다.
- 빌드에는 에디터 경로만 바꾼 `Tools/BuildGallery.Local.ps1`을 사용했다. 저장소의 `Tools/BuildGallery.ps1`은 Hub 경로를 그대로 가리키므로 Unity를 다른 위치에 설치한 PC에서는 최초 시험과 같은 오류가 난다.
- 로그와 빌드 결과는 시험한 PC의 `Builds/LocalWork/32-1`에 있으며 저장소에는 올리지 않았다.
