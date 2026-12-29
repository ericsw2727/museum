# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다. 한 번에 한 명씩 맡고, `main`에 반영된 인계 내용을 기준으로 이어받는다.

- 담당자: 황유민
- 카드: [24-1 `Core`, `Common`, 단위 시험의 asmdef](../Design/24-code-structure.md#9-작업-카드와-완료-조건)
- 브랜치: client/24-1
- 끝난 것: 32-1 [PR #8](https://github.com/ericsw2727/museum/pull/8)에서 [Windows 빌드와 자동 검사 기록](32-1-windows.md)을, 22-2 [PR #9](https://github.com/ericsw2727/museum/pull/9)에서 [에셋 출처 목록](../Assets/SOURCES.csv)과 [대조 절차](../Assets/README.md#누락과-중복-확인)를 추가했다.
- 하던 것: `715429c`에서 Core와 Common을 분리했다. 이번 단계에서 `Tests/EditMode`만 에디터 전용 시험 어셈블리로 지정했다.
- 다음 할 일: 참조 제약을 확인하는 시험을 추가하고 UnityEngine 참조가 있는 코드와 없는 코드를 대조한다.
- 막힌 것: 이 PC에서 Unity 6000.6.3f1 에디터를 찾지 못했다.
- 검사: Unity 6000.6.3f1 내장 Test Framework 1.8.0 및 NUnit 2.1.0의 패키지 명세와 잠금 파일을 대조했다. 에디터 배포본의 참조 DLL과 .NET Standard 2.1로 Core, Common, 기존 런타임 55개 및 에디터 3개 파일의 Roslyn 컴파일을 확인했다.

## 24-1 작업 순서

1. [x] Core와 Common을 독립 어셈블리로 만들고 각각 컴파일한다.
2. [x] 기존 자동 완주 코드는 그대로 두고 EditMode 단위 시험을 연결한다. `MuseumGame`의 partial 선언 20개가 모두 기존 어셈블리에 남는다.
3. [ ] Core에서 UnityEngine 참조를 거부하는지 검사하고 재현 절차를 남긴다.

## 32-1 인계 기록

- 재시험은 에디터 경로만 바꾼 빌드 스크립트 사본으로 진행했다. `Tools/BuildGallery.ps1`은 `C:\Program Files\Unity\Hub\Editor\6000.6.3f1`에 Unity가 있어야 동작한다.
- 20시 10분 시도는 Unity 라이선스 초기화 시간 초과 뒤 `0xE0000001`로 끝났다. Windows 사용자 세션에서 다시 실행한 뒤에는 재현되지 않았다.
- 시험은 모두 같은 PC에서 회차마다 새 폴더로 진행했다. 별도의 PC에서는 시험 안 함.

## 22-2 인계 기록

1. [x] 원화 11개의 제작 기록과 PNG 생성 정보, 아이콘 8개와 효과음 25개의 생성 코드, 게임용 주아체 버전과 OFL을 확인했다.
2. [x] 캡처 18개와 기획서용 그림 21개의 원본을 대조했다. 폰트 두 파일과 OFL 사본 세 개가 각각 동일하다.
3. [x] 메모리에서 누락, 중복, 대소문자 변경, 근거 파일 누락, 잘못된 추가 경로를 각각 넣어 다섯 경우 모두 검사가 실패하는지 확인했다.

원화 11개의 생성 당시 이용 조건 증빙은 저장소에 없다. 출시 전 제작 계정에서 확인한다.
