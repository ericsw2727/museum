# 상세 기획서

| 항목 | 내용 |
|---|---|
| 문서 상태 | 초안. 34개 장 작성 완료, 팀 검토 전 |
| 코드 기준 | `main` `1fb4d2c` |
| 팀원용 PDF | `Docs/Museum_Detailed_Design_KO.pdf`. 만드는 방법은 [Tools/DesignPdf](../../Tools/DesignPdf/README.md) |
| 이전 기획안 | `Docs/Museum_Game_Design.md` (v0.9) |

AI 에이전트는 이 파일, `Docs/Handoff/CURRENT.md`, 맡은 장의 파일을 읽고 작업한다. 이전 기획안과 내용이 다르면 이 폴더를 따른다.

## 1. 확정된 방향

| 항목 | 내용 |
|---|---|
| 인원 | 혼자 또는 친구 2~4명 협동 |
| 판정 | 방장 PC. 자체 서버와 DB는 두지 않고 도입 조건만 30장에 적는다 |
| 연결 | Steam 친구 초대 |
| 언어 | 한국어, 중국어, 영어 |
| 소통 | 핑만 지원 |
| Steam 기능 | 도전과제와 Steam Cloud 포함 |
| 컷신 | 접속자 전원이 동의할 때만 건너뛴다. 아니면 끝까지 재생한다 |
| 재시작 | R키를 제거하고 Esc 메뉴에서 한다 |
| 강화 비용 | 협동에서는 기존의 2배만 적용한다. 1회 60코인, 임시값 |
| 인원별 밸런스 | 강화 비용 외에는 팀이 나중에 협의한다 |
| 작업 방식 | 한 번에 한 명이 작업하고 다음 사람이 이어받는다 |

## 2. 상태 표시

모든 규칙과 숫자에 상태를 붙인다.

| 표시 | 뜻 | AI가 할 일 |
|---|---|---|
| `현재` | 지금 코드에 있음 | 기준으로 삼는다 |
| `확정` | 팀이 결정함 | 그대로 구현한다 |
| `제안` | 임시값 | 구현하되 바꾸기 쉽게 설정값으로 둔다 |
| `미정` | 결정 전 | 구현하지 않고 멈춰서 묻는다 |

## 3. 목차

| 장 | 제목 | 다루는 내용 | 파일 |
|---|---|---|---|
| | **1부 기준** | | |
| 01 | 게임 개요와 출시 범위 | 대상, 분량, 하지 않을 것 | [01-overview.md](01-overview.md) |
| 02 | 용어, ID, 표기 규칙 | 방, 유물, 조각, 얼룩의 고정 ID | [02-terms-and-ids.md](02-terms-and-ids.md) |
| 03 | 결정 기록과 미정 목록 | 누가 언제 무엇을 정했는지 | [03-decisions.md](03-decisions.md) |
| | **2부 플레이** | | |
| 04 | 핵심 루프와 조작 | 키 배치, 입력 우선순위 | [04-core-loop-and-controls.md](04-core-loop-and-controls.md) |
| 05 | 튜토리얼과 컷신 | 단계, 문, 전원 동의 건너뛰기 | [05-tutorial-and-cutscenes.md](05-tutorial-and-cutscenes.md) |
| 06 | 청소와 조립 | 판정 거리, 시간, 동시 작업 | [06-cleaning-and-assembly.md](06-cleaning-and-assembly.md) |
| 07 | 보상과 강화 | 코인, 60단계, 협동 60코인 | [07-rewards-and-upgrades.md](07-rewards-and-upgrades.md) |
| 08 | 재개관과 그 이후 | 엔딩, 자유 관람, 야간 점검 | [08-reopening-and-after.md](08-reopening-and-after.md) |
| | **3부 화면** | | |
| 09 | 게임 시작과 멀티 로비 | 타이틀, 슬롯, 로비, 초대, 입장 | [09-start-and-lobby.md](09-start-and-lobby.md) |
| 10 | HUD와 핑 | 요소 위치, 표시 조건, 동료 표시 | [10-hud-and-ping.md](10-hud-and-ping.md) |
| 11 | 작업 일지, 지도, 장비 수첩 | Tab, M, U 화면과 협동 중 처리 | [11-ledger-map-book.md](11-ledger-map-book.md) |
| 12 | Esc 메뉴, 설정, 접근성 | 재시작, 그래픽, 음량, 키 변경 | [12-menu-settings-accessibility.md](12-menu-settings-accessibility.md) |
| 13 | 로딩, 알림, 오류 화면 | 진행률, 문구 규칙, 실패 처리 | [13-loading-notices-errors.md](13-loading-notices-errors.md) |
| | **4부 세계** | | |
| 14 | 씬 구성과 로딩 | 씬 목록, 로드와 해제, 흩어진 4인 | [14-scenes-and-streaming.md](14-scenes-and-streaming.md) |
| 15 | 허브: 로비, 대회랑, 계단 | 동선, 시작 위치, 방 입구 | [15-hub.md](15-hub.md) |
| 16 | 전시실 32개 명세 | 방별 치수, 좌표, 유물, 조명 | [16-galleries.md](16-galleries.md) |
| 17 | 플레이어와 동료 캐릭터 | 상태, 카메라, 1인칭 손, 3인칭 동작 | [17-player-and-crew.md](17-player-and-crew.md) |
| 18 | 객체: 유물, 조각, 얼룩, 문 | 데이터 필드, 상태, 충돌체 | [18-objects.md](18-objects.md) |
| | **5부 표현** | | |
| 19 | 렌더링과 조명 | 파이프라인, 그림자, LOD, 품질 등급 | [19-rendering.md](19-rendering.md) |
| 20 | 이펙트와 연출 | 발동 조건, 지속 시간, 동시 개수, 풀링 | [20-effects.md](20-effects.md) |
| 21 | 사운드 | BGM과 효과음 목록, 3D 거리, 믹서 | [21-sound.md](21-sound.md) |
| 22 | 에셋 목록과 제작 규격 | 크기, 피벗, 이름, 출처, 사용 조건 | [22-assets.md](22-assets.md) |
| 23 | 다국어와 폰트 | 문구 표, 한자 폰트, 글자 길이 | [23-localization-and-fonts.md](23-localization-and-fonts.md) |
| | **6부 시스템** | | |
| 24 | 코드 구조와 모듈 경계 | `MuseumGame` 분리, 의존 방향 | [24-code-structure.md](24-code-structure.md) |
| 25 | 네트워크와 동기화 | 메시지, 전송 주기, 재접속 | [25-network.md](25-network.md) |
| 26 | 저장과 Steam Cloud | 파일 구조, 백업, 충돌 선택 | [26-save-and-cloud.md](26-save-and-cloud.md) |
| 27 | Steam 도전과제 | 목록, 달성 조건, 협동 인정 기준 | [27-achievements.md](27-achievements.md) |
| 28 | 보안 | 위협 목록, 요청 검증, 비밀키 | [28-security.md](28-security.md) |
| 29 | 최적화 예산 | FPS, 메모리, 드로우 콜, 통신량 | [29-performance.md](29-performance.md) |
| 30 | 서버, 백엔드, DB 도입 조건 | 도입 시점, 구성도, 비용 항목 | [30-server-backend-db.md](30-server-backend-db.md) |
| | **7부 제작과 출시** | | |
| 31 | 작업 순서와 핸드오프 | 작업 카드, 인계 양식, 브랜치 | [31-work-order-and-handoff.md](31-work-order-and-handoff.md) |
| 32 | 테스트와 빌드 | 자동 테스트, CI, 멀티 시험 환경 | [32-tests-and-build.md](32-tests-and-build.md) |
| 33 | 통계와 개인정보 | 수집 항목, 동의, 크래시 기록 | [33-analytics-and-privacy.md](33-analytics-and-privacy.md) |
| 34 | Steam 등록, 출시, 운영 | AppID, 심사, 업데이트, 복구 | [34-steam-release.md](34-steam-release.md) |

## 4. 장 작성 틀

모든 장은 아래 순서를 지킨다. 해당 없는 칸은 지우지 않고 "해당 없음"과 이유를 적는다.

1. 목적: 플레이어가 무엇을 하게 되는지 한두 문장
2. 현재 상태: 지금 코드의 파일과 줄, 없는 것
3. 화면 또는 구조: 그림, 위치, 크기, 계층
4. 규칙과 수치: 거리, 시간, 비용. 상태 표시 필수
5. 상태와 전이: 무엇이 언제 어떤 상태로 바뀌는지
6. 협동 처리: 누가 판정하고 무엇을 보내는지
7. 예외: 끊김, 동시 입력, 파일 손상
8. 파일과 데이터: 만들고 고칠 파일, 데이터 필드
9. 작업 카드와 완료 조건: 나눈 작업, 시험 방법, 합격 기준

## 5. 핸드오프 (제안)

전체 카드 순서와 자세한 과정은 [31장](31-work-order-and-handoff.md)에 있다.

토큰이 끝나면 AI는 인계 글을 쓸 수 없다. 그래서 작업 단계마다 `Docs/Handoff/CURRENT.md`를 갱신한다.

1. 이어받기: 최신 코드를 받고 `CURRENT.md`의 담당자가 비었는지 확인한다.
2. 담당 표시: 이름과 작업 카드 번호를 적고 푸시한다.
3. 작게 작업: 한 단계가 끝날 때마다 `CURRENT.md`를 고치고 커밋, 푸시한다.
4. 넘기기: 담당자를 비우고 다음 할 일을 한 문장으로 적는다.

```markdown
# CURRENT

- 담당자: (비어 있으면 시작 가능)
- 카드: 09-3 저장 슬롯 화면
- 브랜치: client/slot-screen
- 끝난 것: 커밋 번호, 확인한 결과
- 하던 것: 파일, 함수, 어디까지 했는지
- 다음 할 일: 바로 실행할 수 있는 한 문장
- 막힌 것: 오류 원문, 시도한 방법
- 검사: 명령과 통과 여부. 실행하지 않았으면 "안 함"
```

충돌 방지 규칙

- 담당자가 적혀 있으면 다른 사람은 시작하지 않는다.
- 작업 카드에 적힌 파일만 고친다. 더 필요하면 카드부터 고친다.
- 씬과 프리팹은 한 카드에서 하나만 고친다.
- 푸시하지 않은 작업은 그 사람 PC에만 있다. 갑자기 끊기면 본인이 직접 푸시한 뒤 넘긴다.
- 커밋 제목은 `AGENTS.md`를 따른다. 이름은 작업을 지시한 팀원의 실명이다.

## 6. 처음 요구한 항목이 있는 곳

| 항목 | 장 | 항목 | 장 | 항목 | 장 |
|---|---|---|---|---|---|
| 씬 | 14 | 멀티 UI | 09, 10 | 사운드 | 21 |
| 게임 UI | 10, 11 | 게임 시작 UI | 09 | 최적화 | 29 |
| 플레이어 | 17 | 로딩 UI | 09, 13 | 보안 | 28 |
| 허브 | 15 | 맵 | 15, 16 | DB | 26, 30 |
| 탭 | 11 | 렌더링 | 19 | 백엔드 | 30 |
| 객체 구현 | 18 | 이펙트 | 20 | 서버 구성 | 25, 30 |

## 7. 미정 항목

[03장](03-decisions.md) 3절에 모았다. 미정 항목이 막는 카드는 결정 전에 시작하지 않는다.
