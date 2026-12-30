# 29-1 Windows 성능 측정

[29장](../Design/29-performance.md)의 첫 세 장면을 같은 Windows 플레이어에서 순서대로 실행한다. 목적은 최적화 전 기준값을 확보하는 것이다. 예산 초과 여부는 측정 성공 여부와 따로 검토한다.

## 실행 방법

Unity 6000.6.3f1, Windows 빌드 지원, Git, PowerShell 7이 필요하다. 저장소 루트에서 실행한다. Unity Hub 기본 경로에 설치했다면 `-Editor`를 생략할 수 있다.

```powershell
$editor = 'C:\Program Files\Unity 6000.6.3f1\Editor\Unity.exe'
pwsh -NoProfile -File Docs/Performance/Measure.ps1 -Editor $editor -CheckOnly
pwsh -NoProfile -File Docs/Performance/Measure.ps1 -Editor $editor
```

- 첫 명령은 입력만 확인한다. 두 번째 명령은 현재 `HEAD`의 Assets, Packages, ProjectSettings를 새 폴더에 풀고 빌드한다. 커밋 전 변경과 기존 Library는 사용하지 않는다.
- 다른 사용자 세션에서 실행해야 할 때는 `-PrepareOnly`로 먼저 압축 파일과 커밋, SHA-256을 보관한다. 실행할 세션에서 두 번째 명령에 `-Prepared '준비한 폴더의 절대 경로'`를 붙이면 그 입력을 사용한다.
- 게임 창은 앞에 두고 크기를 바꾸거나 키와 마우스를 조작하지 않는다. 세 장면은 준비 시간까지 약 5분 45초 걸린다. 빌드와 게임 로딩 시간은 별도다.

## 측정 조건

빌드 진입점은 `MuseumAssetBake.BakeAndBuild`이며 Windows x64, `BuildOptions.None`을 유지한다. 별도 복사본의 `Assets/csc.rsp`에만 `MUSEUM_PERF`를 정의한다. 일반 플레이어와 에디터에는 기록기를 포함하지 않는다. 측정용 플레이어는 네트워크에 결과를 보내지 않는다.

Direct3D 11 창 모드에서 1920 × 1080을 요청하고 실제 너비와 높이를 기록한다. 품질은 Medium, 수직 동기화는 끔, 프레임 제한은 해제한다. `-oceanPlay`의 고정 시드 20261218과 튜토리얼 절차를 사용한다. `-museumPerf` 뒤에 빌드 커밋을 전달한다. 각 장면의 처음 5초는 집계에서 제외한다.

| 장면 | 시간 | 경로와 완료 확인 |
|---|---:|---|
| B01 | 60초 | 남쪽 계단을 피하는 대회랑 동쪽 차선(x=4)에서 북쪽 로비부터 남쪽 끝까지 이동한다. 도착 지점 오차는 0.5m 이내다. |
| B02 | 180초 | 10번 방에서 26개 조각을 각각 조준하고 줍고 맞춘다. 조각과 진열장 사이 이동은 기존 자동 검사의 시점 전환으로 대체한다. 조립 애니메이션은 재생하며 청소는 하지 않는다. |
| B03 | 90초 | 1층 서쪽의 02, 03, 04, 05, 10, 11, 12, 13번 방을 연결 문으로 지나간다. 순서와 남쪽 도착 위치를 검사한다. 10번 방은 B02 조립 상태가 유지된다. |

이동에는 캐릭터 충돌체를 사용하고 매 프레임 경계 복구와 조준을 실행한다. B02의 조준 탐색 비용도 결과에 들어간다. 조준 실패 시 오류가 난 조각과 단계를 로그에서 확인한다. 다른 복사본의 [자동 완주 결함](../Handoff/32-2-ci.md)과 구분해서 기록한다.

## 검증과 보관

`Builds/run-날짜-시각/` 안의 `Build.log`에서 `MUSEUM_PREBUILD_OK`와 `MUSEUM_BUILD_OK`, `Player.log`에서 세 장면 완료와 `MUSEUM_PERF_OK`를 확인한다. 실패하거나 중단된 회차의 파일은 그대로 두고 새 회차를 실행한다.

- `Performance/B01.csv`, `B02.csv`, `B03.csv`에 프레임별 경과 시간(ms), 사용 메모리(바이트), 드로우 콜과 삼각형 수를 기록한다. 프레임 시간은 연속된 두 코루틴 재개 사이의 실제 경과 시간이다. 나머지 값은 Unity ProfilerRecorder의 직전 완료 프레임 값이다.
- `Performance/summary.csv`에 장면마다 한 행을 기록한다. 정렬한 프레임 시간에서 올림한 순위(표본 수 × 비율, 1부터 시작)로 P50, P95, P99를 구한다. 메모리는 `Total Used Memory` 최댓값(MiB), `Draw Calls Count`와 `Triangles Count`는 산술평균과 최댓값이다. `completed`는 순서대로 완주 1회, 조립 26개, 통과 8개다.
- 종료 코드, 커밋, 세 행의 완료 수와 표본 수를 확인한다. `background_frames`가 0보다 크거나 해상도가 다르면 같은 조건에서 비교하기 전에 재측정한다. 측정이 끝나면 검증한 요약만 `Docs/Performance/YYYY-MM-DD.csv`로 옮기고 해당 PR에서 링크한다. 같은 날 기록은 덮어쓰지 않는다. 원본과 빌드 폴더는 Git에 올리지 않는다.
