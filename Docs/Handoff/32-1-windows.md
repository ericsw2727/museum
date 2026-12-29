# 32-1 Windows 빌드와 자동 검사 기록

**3회 모두 Unity를 실행하는 단계에서 중단됐다.** 빌드 스크립트는 종료 코드 1을 반환했다. Unity 컴파일과 게임 자동 검사는 안 함. 이 결과로 게임 코드의 빌드 성공 여부를 판단할 수 없다.

## 시험 환경

- 기준은 [31-1 병합 커밋 `6fd1ebe`](https://github.com/ericsw2727/museum/commit/6fd1ebe265793ed9a62d6abe751f91462df48f70)이다. 세 회차 모두 이 커밋을 사용한다.
- Windows 11 Pro 10.0.26300, PowerShell 7.7.0, Intel Iris Xe Graphics. 시험일은 2026-12-29이며 시각은 한국 시간이다.
- [ProjectVersion.txt](../../ProjectSettings/ProjectVersion.txt)에는 Unity `6000.6.3f1 (45d8eee7de74)`이 지정돼 있다. [BuildGallery.ps1](../../Tools/BuildGallery.ps1#L29)의 실행 경로를 `Test-Path`로 검사한 결과는 `False`다.
- 같은 PC에서 회차마다 새 폴더를 사용했다. `git archive`로 꺼낸 파일 563개의 목록과 압축 무결성을 확인했다. 시작 전 `Library`와 `Builds`가 없었다.

## 결과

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
