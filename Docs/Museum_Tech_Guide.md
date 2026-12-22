# Museum Restoration 테크니컬 가이드

| 항목 | 내용 |
|---|---|
| 문서 상태 | Draft, 팀 리뷰 전 |
| 타깃 플랫폼 | Steam (Windows) |
| 기술 우선순위 | 보안, 최적화 |
| 엔진 | Unity 6000.6.3f1 |

이 문서는 프로젝트의 아키텍처, 디자인 패턴, 브랜치 전략, 코드 리뷰 기준을 정의한다. 아래 구조는 목표 아키텍처다. 기존 스크립트는 기능별 디렉터리로 이전했으며, 씬과 `Resources` 이전, 클래스 분리, asmdef 적용은 아직 진행하지 않았다.

## 1. 현재 코드베이스 이슈

| 이슈 | 영향 |
|---|---|
| `MuseumGame`이 입력, 게임 로직, UI, 컷신, 테스트를 모두 가진 God Class | 병렬 작업이 어렵고 사이드 이펙트 범위가 큼 |
| 밸런스 수치 하드코딩 | 기획자가 직접 튜닝할 수 없음 |
| 전시물과 레벨 대부분을 런타임에 프로시저럴 생성 | 아트, 레벨 디자이너가 에디터에서 작업하기 어려움 |
| 세이브 시스템 없음 | 출시 필수 기능 누락 |
| Assembly Definition, CI 없음 | 의존성 통제와 빌드 검증이 수동 |

전면 재작성은 하지 않는다. 기존 스모크 테스트를 회귀 테스트로 활용하면서 점진적으로 리팩터링한다.

## 2. 기술 스택

| 영역 | 채택안 | 상태 |
|---|---|---|
| 렌더 파이프라인 | Built-in 유지, URP 전환은 비용 검토 후 결정 | 논의 필요 |
| 입력 | Input System (키 리바인딩, 게임패드) | 제안 |
| UI | `OnGUI`에서 uGUI 또는 UI Toolkit으로 마이그레이션 | 제안 |
| 게임 데이터 | ScriptableObject | 제안 |
| 스크립팅 백엔드 | 개발 빌드 Mono, 릴리스 빌드 IL2CPP | 제안 |
| Steam 연동 | Steamworks.NET (도전과제, Steam Cloud, 로비) | 제안 |
| 네트워크 | Netcode for GameObjects, Listen Server | 멀티플레이 확정 시 |
| 테스트, CI | Unity Test Framework, GitHub Actions | 제안 |

랭킹, 유료 재화, 경쟁전이 스펙에 포함되면 Listen Server 대신 Dedicated Server와 백엔드를 검토한다.

## 3. 디렉터리 구조

Unity는 `Assets` 하위의 스크립트와 리소스를 임포트한다. 따라서 소스 코드와 아트 리소스 모두 `Assets` 안에 두고 하위 디렉터리로 구분한다.

```text
museum/
  Assets/_Project/
    Code/
      App/              엔트리 포인트, Composition Root
      Core/             도메인 로직 (순수 C#, UnityEngine 비의존)
      Common/           공용 유틸리티, 베이스 타입
      Gameplay/         캐릭터, 인터랙션, 청소, 퍼즐
      World/            레벨, 전시물 생성
      UI/               HUD, 메뉴, 미니맵
      Save/             직렬화, 세이브 마이그레이션
      Platform/Steam/   Steamworks 어댑터
      Network/          리플리케이션, 세션 (멀티플레이 확정 시)
      Editor/           에디터 툴, 빌드 스크립트
      Tests/            EditMode, PlayMode 테스트
    Art/                Models, Textures, Materials, Animations, VFX
    Audio/              SFX, BGM
    Data/               ScriptableObject 에셋
    Prefabs/
    Scenes/
  Packages/
  ProjectSettings/
  Docs/                 GDD, TDD, ADR
  Tools/                빌드, 자동화 스크립트
  Server/               Dedicated Server 확정 시
```

### 의존성 규칙

| 어셈블리 | 참조 가능 대상 |
|---|---|
| `Core`, `Common` | 없음 |
| `Gameplay`, `World` | `Core`, `Common` |
| `UI`, `Network` | `Core`, `Common`, `Gameplay` |
| `Save`, `Platform` | `Core`, `Common` |
| `App` | 모든 런타임 어셈블리 |

- 디렉터리마다 Assembly Definition(asmdef)을 두어 의존성 방향을 컴파일 단계에서 강제한다.
- 순환 참조는 허용하지 않는다.
- 재화, 강화, 퍼즐 판정은 `Core`를 단일 진실 공급원(SSOT)으로 삼는다.
- `MuseumGame`은 partial class이므로 클래스를 먼저 분리해야 asmdef를 나눌 수 있다.

### 코드 오너십

| 파트 | 담당 디렉터리 |
|---|---|
| 게임 디자인 | `Docs`, `Data` |
| 아트, 테크니컬 아트 | `Art`, `Prefabs` |
| 사운드 | `Audio` |
| 레벨 디자인 | `Scenes`, `Prefabs` |
| 클라이언트 | `Code` (`Network` 제외) |
| 서버, 네트워크 | `Code/Network`, `Server`, `Code/Core` 공동 리뷰 |
| QA, 빌드 엔지니어링 | `Code/Tests`, `Code/Editor`, `Tools` |

## 4. 디자인 패턴

패턴은 해결할 문제가 있을 때만 적용한다. 패턴별 디렉터리는 만들지 않고 해당 피처의 디렉터리에 구현한다. 둘 이상의 피처가 공유하는 베이스 타입만 `Common`에 둔다.

### 4.1 구조 개선용 패턴

이 패턴들은 유지보수성과 테스트 용이성을 위한 것이며, 그 자체로 성능을 높이지는 않는다.

| 패턴 | 적용 대상 | 위치 | 도입 이유 |
|---|---|---|---|
| State | 튜토리얼, 지진, 복원, 재개관 플로우 | `Gameplay/Flow` | `Lesson` enum 분기를 상태별 클래스로 분리 |
| Command | 집기, 끼우기, 청소, 강화 요청 | `Core/Commands` | 요청과 검증을 분리하고 서버 권위 구조로 확장 |
| Observer | 조각 결합, 재화 변경 이벤트 | `Core` 발행, `UI`와 사운드 구독 | 로직과 연출의 결합도 감소 |
| Strategy | 빗자루, 걸레 등 도구별 동작 | `Gameplay/Cleaning` | 도구 추가 시 기존 코드 수정 최소화 |
| Adapter | Steamworks API | `Platform/Steam` | 서드파티 SDK 의존성 격리, 테스트 시 목 객체로 대체 |
| Factory | 전시물, 조각 생성 | `World` | 생성 로직 일원화 |

### 4.2 최적화용 패턴

프로파일링으로 병목을 확인한 뒤 적용한다.

| 패턴 | 적용 대상 | 기대 효과 |
|---|---|---|
| Spatial Partition | 룸 단위로 조각, 전시물 업데이트 제한 | CPU 업데이트 비용 감소 |
| Dirty Flag | 재화, 진행도 HUD 갱신 | 불필요한 UI 리빌드 감소 |
| Object Pool | 반복 생성되는 VFX, 사운드 | GC Alloc, 프레임 스파이크 감소 |
| Flyweight | 메시, 머티리얼 공유 | 메모리 사용량 감소 (일부 적용됨) |
| Lazy Initialization | 퍼즐 가이드 콜라이더 | 초기 로딩 비용 감소 (적용됨) |

### 4.3 Command 적용 예시

```csharp
public readonly struct FitPieceCommand
{
    public readonly int PlayerId;
    public readonly int PieceId;
    public readonly int SlotId;

    public FitPieceCommand(int playerId, int pieceId, int slotId)
    {
        PlayerId = playerId;
        PieceId = pieceId;
        SlotId = slotId;
    }
}
```

클라이언트는 결과가 아닌 요청만 보낸다. 보유 여부, 거리, 슬롯 일치, 중복 요청을 검증한 뒤 상태와 보상을 확정한다. 싱글플레이는 로컬에서, 멀티플레이는 호스트나 서버에서 같은 검증 로직을 실행한다.

### 4.4 지양할 설계

| 항목 | 이유 |
|---|---|
| Singleton 남용 | 전역 상태와 숨은 의존성 증가 |
| 전역 Event Bus | 이벤트 흐름 추적과 디버깅이 어려움 |
| DI 프레임워크 선도입 | 현재 규모에서는 `App`의 수동 의존성 주입으로 충분 |
| ECS, DOTS 선도입 | 러닝 커브와 전환 비용이 큼, 프로파일링 근거가 있을 때 검토 |
| 오버엔지니어링 | 구현체가 하나뿐인 인터페이스를 관성적으로 만들지 않음 |

## 5. 최적화 기준

- 최적화 전후를 Unity Profiler로 측정하고 PR에 수치를 첨부한다.
- 최소 사양, 타깃 FPS, 로딩 시간, 메모리 버짓은 킥오프에서 확정한다.
- 60 FPS가 타깃이면 프레임 버짓은 16.6ms다.

우선 프로파일링할 대상은 다음과 같다. 코드 리뷰로 추린 후보이며 아직 측정하지 않았다.

1. 조각 853개의 개별 오브젝트, 드로우 콜, 매 프레임 순회
2. 런타임 메시 절단에 따른 초기 로딩 시간
3. `OnGUI` 기반 HUD의 CPU 비용

## 6. 보안 기준

- 클라이언트 입력값, 세이브 데이터, 네트워크 패킷은 신뢰하지 않고 검증한다.
- 세이브 파일은 버전, 값 범위, 무결성을 검사하고 백업본을 유지한다.
- `BinaryFormatter`는 사용하지 않는다.
- 멀티플레이는 서버 권위(Server Authoritative) 모델을 따르고 RPC에 유효성 검사와 Rate Limit을 적용한다.
- Listen Server는 호스트의 치팅을 막을 수 없으므로 랭킹이나 유료 재화에 사용하지 않는다.
- API 키, 인증서, Steam 빌드 계정 정보는 커밋하지 않고 CI Secrets로 관리한다.
- IL2CPP는 리버스 엔지니어링 난도를 높일 뿐 보안 경계로 간주하지 않는다.

## 7. 브랜치 전략

Trunk-Based Development를 기반으로 한다. `main`을 트렁크로 두고 수명이 짧은 피처 브랜치를 사용한다. 직군별 장기 브랜치는 머지 컨플릭트와 통합 지연을 만들기 때문에 운영하지 않는다.

### 브랜치 네이밍

형식은 `파트/작업-내용`이며 소문자 kebab-case를 사용한다.

| Prefix | 용도 | 예시 |
|---|---|---|
| `design/` | 기획 문서, 밸런싱 | `design/upgrade-balance` |
| `client/` | 게임플레이, UI, 세이브 | `client/save-load` |
| `server/` | 네트워크, 백엔드 | `server/room-join` |
| `art/` | 모델, 텍스처, VFX | `art/whale-hall` |
| `audio/` | SFX, BGM | `audio/sweep-sound` |
| `qa/` | 테스트 코드, 자동화 | `qa/puzzle-tests` |
| `build/` | CI/CD, 빌드 설정 | `build/steam-upload` |
| `fix/` | 버그 픽스 | `fix/restart-confirm` |
| `hotfix/` | 라이브 긴급 수정 | `hotfix/save-crash` |
| `release/` | 릴리스 안정화 | `release/1.0` |

### 워크플로

1. 이슈를 생성하고 담당자를 지정한다.
2. 최신 `main`에서 브랜치를 생성한다.
3. 작업 후 Draft PR을 올려 진행 상황을 공유한다.
4. CI를 통과하고 코드 오너 1명 이상의 승인을 받는다.
5. `main`에 Squash Merge하고 브랜치를 삭제한다.

브랜치는 2~3일 안에 머지하는 것을 목표로 한다. 규모가 큰 피처는 PR을 나누고, 미완성 기능은 Feature Flag로 비활성화한다.

### 릴리스와 핫픽스

- `main`에서 `release/x.y`를 분기하고 코드 프리즈 이후에는 버그 픽스만 반영한다.
- 릴리스 커밋에 `v1.0.0` 형식의 SemVer 태그를 붙인다.
- 핫픽스는 라이브 버전 태그에서 분기하고, 수정 내용을 `main`에도 반영한다.
- Steam에는 비공개 베타 브랜치로 먼저 배포하고 QA 통과 후 `default` 브랜치로 승격한다.

### 저장소 설정

- `main`에 Branch Protection을 적용하고 Direct Push, Force Push를 차단한다.
- `CODEOWNERS`로 디렉터리별 리뷰어를 자동 지정한다.
- 대용량 바이너리는 Git LFS로 관리한다.
- 씬과 프리팹은 동시에 수정하지 않도록 작업 전에 담당자를 공유한다.

## 8. PR 체크리스트

- [ ] 컴파일 에러와 신규 콘솔 에러가 없다.
- [ ] 관련 테스트를 추가하거나 갱신했고 회귀 테스트를 통과했다.
- [ ] `.meta` 파일이 누락되지 않았다.
- [ ] asmdef 의존성 규칙을 위반하지 않았다.
- [ ] 외부 입력값에 대한 유효성 검사가 있다.
- [ ] 시크릿이 포함되지 않았다.
- [ ] 성능에 영향이 있다면 프로파일링 결과를 첨부했다.
- [ ] 생성형 AI 에셋을 추가했다면 출처를 기록했다. Steam 콘텐츠 설문 대응에 필요하다.

## 9. 마이그레이션 로드맵

| 단계 | 작업 | 완료 조건 |
|---|---|---|
| 1 | 베이스라인 확보 | 지정 Unity 버전에서 빌드, 스모크 테스트 통과, 성능 측정 |
| 2 | 저장소 설정 | Branch Protection, CODEOWNERS, PR 템플릿, LFS, CI 적용 |
| 3 | `Core` 분리 | 재화, 강화, 진행도 유닛 테스트 통과 |
| 4 | `MuseumGame` 분리 | UI, 플로우, 게임플레이 asmdef 적용 |
| 5 | 세이브 시스템 | 저장, 복구, 손상 파일 처리 검증 |
| 6 | 버티컬 슬라이스 | 전시실 하나를 전 파트가 출시 품질로 완성 |

파일 이동은 Unity 에디터에서 진행해 GUID 참조를 유지한다. `Resources` 에셋은 로드 경로에 의존하므로 로딩 코드와 함께 옮긴다.

## 10. 의사결정 필요 항목

기획서(GDD)에서 아래 항목이 확정되어야 아키텍처를 확정할 수 있다.

- [ ] 싱글플레이, 협동, 경쟁 여부와 최대 동시 접속 인원
- [ ] 랭킹, 유료 재화 여부
- [ ] 세이브 범위와 Steam Cloud 지원 여부
- [ ] 최소 사양, 타깃 FPS, Steam Deck 지원 여부
- [ ] 세션 길이와 출시 콘텐츠 범위
- [ ] 파트별 인원과 코드 오너

확정된 기술 결정은 ADR(Architecture Decision Record)로 `Docs`에 기록한다.
