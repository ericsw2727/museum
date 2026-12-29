# 24장. 코드 구조와 모듈 경계

## 1. 목적

한 사람이 고친 코드가 다른 기능을 깨뜨리지 않게 나눈다. 방장 PC와 자동 시험이 같은 규칙 코드를 쓰게 한다.

## 2. 현재 상태

- 코드는 약 13,000줄이고 `MuseumGame` 하나가 여러 파일에 나뉜 `partial class`다.
- 입력, 이동, 조준, 청소, 결합, 보상, 화면이 `MuseumGame`의 값을 직접 고친다.
- `Museum.Core`와 `Museum.Common`은 서로 독립적이며 두 어셈블리 모두 엔진 참조를 끈다. 나머지 런타임 코드는 24-5에서 나눈다.
- `Tests/EditMode`에서 컴파일 참조와 플레이어 빌드 대상을 검사한다. `Tests` 바로 아래의 기존 자동 완주 코드는 `MuseumGame`과 같은 어셈블리에 둔다.

## 3. 구조

<!-- fig:modules -->

폴더와 의존 방향은 `Docs/Museum_Tech_Guide.md`를 따른다. 이 문서에 새로 정한 것은 역할과 대표 클래스다.

| 모듈 | 하는 일 | 부를 수 있는 모듈 | 대표 클래스 |
|---|---|---|---|
| `Core` | 규칙과 상태. `UnityEngine` 사용 금지 | 없음 | `CampaignState`, `RestorationState`, `Wallet`, `ShiftFlow` |
| `Common` | 문구 표, 로그, 공용 도구 | 없음 | `TextTable`, `GameLog` |
| `Gameplay` | 입력, 플레이어, 청소와 조립 표시, 소리, 이펙트 | `Core`, `Common` | `PlayerMotor`, `PieceView`, `SoundPlayer` |
| `World` | 건물, 방 올리기, 유물 | `Core`, `Common` | `RoomStreamer`, `ExhibitView` |
| `UI` | 화면 | `Core`, `Common`, `Gameplay` | `HudView`, `BookView` |
| `Save` | 파일 읽기와 쓰기 | `Core`, `Common` | `CampaignFile`, `SlotIndex` |
| `Platform` | Steam 로비, 도전과제, Cloud | `Core`, `Common` | `SteamLobby`, `SteamAchievements` |
| `Network` | 메시지, 방장과 참가자 | `Core`, `Common`, `Gameplay` | `HostSession`, `GuestSession` |
| `App` | 시작 순서와 연결 | 전부 | `Bootstrap` |

`Network`는 `Platform`을 직접 부르지 않는다. 통신 약속 `ITransport`를 `Core/Session`에 두고 `Platform/Steam/SteamTransport.cs`가 구현한다. `App`이 둘을 연결한다.

## 4. 규칙

- 게임 상태의 원본은 `CampaignState` 하나다. 화면 오브젝트는 원본을 갖지 않는다.
- 상태를 바꾸는 길은 명령 하나뿐이다. 화면, 키보드, 네트워크가 모두 같은 명령을 만든다.
- `Core`는 시각과 난수를 인자로 받는다. `DateTime.Now`와 `Random`을 직접 부르지 않는다.
- 전역 변수와 `static` 상태를 새로 만들지 않는다. 값이 바뀌지 않는 표만 예외다.
- 이벤트를 등록하면 같은 파일에서 해제한다.
- 매 프레임 실행하는 함수에서 메모리를 새로 만들지 않는다.
- 파일 하나는 400줄 이하로 한다. 넘으면 역할을 나눈다. `제안`

## 5. 명령이 처리되는 순서

<!-- fig:command -->

| 순서 | 위치 | 하는 일 |
|---:|---|---|
| 1 | `Gameplay` | 입력으로 명령을 만든다. 예: `FitPieceCommand` |
| 2 | `Network` | 참가자면 방장에게 보낸다. 혼자이거나 방장이면 바로 3으로 간다 |
| 3 | `Core` | 검사하고 상태를 바꾼다. `Revision`이 1 늘어난다 |
| 4 | `Core` | 바뀐 내용을 이벤트로 알린다. 예: `PieceFitted` |
| 5 | `Network` | 방장이면 이벤트를 참가자에게 보낸다 |
| 6 | `Gameplay`, `World`, `UI` | 모습, 소리, 화면을 바꾼다 |
| 7 | `Save` | 저장 시점이면 상태를 복사해 저장한다 |

```csharp
public readonly struct FitPieceCommand
{
    public readonly uint RequestId;
    public readonly byte Seat;
    public readonly ushort PieceId;
    public readonly ushort SocketId;   // 끼우려는 자리. PieceId와 같은 번호 체계
}

public interface ICampaign
{
    CampaignState State { get; }
    CommandResult Apply(in FitPieceCommand command, in PlayerFacts facts);
    event Action<CampaignEvent> Changed;
}
```

`PlayerFacts`는 방장이 알고 있는 요청자의 위치, 들고 있는 조각, 지금 방이다. 요청에 적힌 값을 믿지 않는다.

## 6. 상태와 협동 처리

앱 전체 상태는 09장의 `SessionMachine`, 진행 단계는 05장의 `ShiftFlow`, 방의 상태는 14장을 따른다. 셋을 하나로 합치지 않는다. 협동 판정은 25장에서 정한다.

## 7. 예외

| 상황 | 처리 |
|---|---|
| 명령이 거절됨 | 상태를 바꾸지 않고 이유 번호를 돌려준다. 예외를 던지지 않는다 |
| 이벤트를 받은 화면에서 오류 | 기록하고 다른 화면은 계속 처리한다 |
| `Core` 안에서 예상 못 한 오류 | 그 명령을 취소하고 저장하지 않는다. 오류 창을 보여 준다 |

## 8. 지금 코드에서 옮기는 순서

| 순서 | 떼어 낼 것 | 지금 위치 | 옮길 곳 |
|---:|---|---|---|
| 1 | 진행도와 보상 | `Gameplay/Flow/RestorationProgress.cs` | `Core/Restoration`, `Core/Economy` |
| 2 | 강화 | `Gameplay/Flow/UpgradeBook.cs` | `Core/Economy` |
| 3 | 이동과 시점 | `App/MuseumGame.cs`의 `Move`, `CreatePlayer` | `Gameplay/Player` |
| 4 | 조준과 작업 | `MuseumGame.cs`의 `Aim`, `Clean`, `Fit` | `Gameplay/Interaction` |
| 5 | 튜토리얼, 컷신 | `Gameplay/Flow`, `Gameplay/Cinematics` | 같은 폴더의 독립 클래스 |
| 6 | 화면 | `UI/*.cs`의 `partial` | 10장과 11장의 새 파일 |

한 번에 하나씩 옮기고, 옮길 때마다 기존 자동 검사를 실행한다. 옮기면서 규칙이나 숫자를 바꾸지 않는다.

## 9. 작업 카드와 완료 조건

| 카드 | 만드는 것 | 먼저 끝낼 것 | 고칠 곳 | 끝났다는 증거 |
|---|---|---|---|---|
| 24-1 | `Core`, `Common`, 단위 시험의 asmdef | 31-1, 32-1 | `Core`, `Common`, `Tests/EditMode`, `Packages`(Unity Test Framework) | `Core`에서 `UnityEngine`을 쓰면 컴파일 오류 |
| 24-2 | uGUI, TextMesh Pro 추가 | 24-1 | `Packages` | 빈 화면 하나가 빌드에서 보임 |
| 24-3 | 이동, 조준, 작업 분리 | 24-1 | `Gameplay`, `App` | 기존 자동 검사 통과 |
| 24-4 | 월드, 단계, 소리 분리 | 24-3 | `App`, `World`, `Gameplay` | `MuseumGame.cs` 200줄 이하. 자동 검사 통과 |
| 24-5 | 나머지 모듈의 asmdef | 24-4, 06-3, 10-2, 11-3, 14-1 | 모든 모듈 | 표에 없는 의존이 컴파일 오류 |
