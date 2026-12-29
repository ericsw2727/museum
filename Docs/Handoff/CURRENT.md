# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다. 한 번에 한 명씩 맡는다.

- 담당자:
- 카드: [22-2 지금 에셋의 출처 기록](../Design/22-assets.md#9-작업-카드와-완료-조건)
- 브랜치: art/22-2 (로컬)
- 끝난 것: `8c926e2` 작업 순서 등록, `67b9802` 게임 에셋 45개 기록, `7b024e3` 문서용 40개와 [대조 절차](../Assets/README.md#누락과-중복-확인) 추가. [출처 목록](../Assets/SOURCES.csv)에 85개 경로가 한 번씩 나온다.
- 하던 것: 로컬 검사를 마쳤다. 원격에 반영하지 않아 PR과 [완료 기록](DONE.md) 등록은 보류했다.
- 다음 할 일: Unity 6000.6.3f1이 준비된 PC에서 [초안 PR #8](https://github.com/ericsw2727/museum/pull/8)의 `qa/32-1` 브랜치를 받아 [재현 절차](https://github.com/ericsw2727/museum/blob/821daf4/Docs/Handoff/32-1-windows.md#재현-절차)에 따라 `6fd1ebe` 기준 빌드와 자동 검사를 세 번 재시도한다.
- 막힌 것: 이 PC에는 Unity 6000.0.28f1만 있어 32-1을 재개하지 못했다. [31장](../Design/31-work-order-and-handoff.md) 4절에 따라 31-1만 필요한 22-2를 먼저 진행했다.
- 검사: `git ls-files`와 `Import-Csv`로 경로 85개 일치, 누락과 중복 0건, 근거 파일 85건 확인. `git diff --check main...HEAD` 통과. Unity 빌드와 플레이 검사는 안 함.

## 22-2 인계 기록

1. [x] 원화 11개의 제작 기록과 PNG 생성 정보, 아이콘 8개와 효과음 25개의 생성 코드, 게임용 주아체 버전과 OFL을 확인했다.
2. [x] 캡처 18개와 기획서용 그림 21개의 원본을 대조했다. 폰트 두 파일과 OFL 사본 세 개가 각각 동일하다.
3. [x] 메모리에서 누락, 중복, 대소문자 변경, 근거 파일 누락, 잘못된 추가 경로를 각각 넣어 다섯 경우 모두 검사가 실패하는지 확인했다.

원화 11개의 생성 당시 이용 조건 증빙은 저장소에 없다. 출시 전 제작 계정에서 확인한다. 22-2를 원격에 반영할 때는 32-1의 최신 진행 상황이 이 파일에 유지되도록 두 브랜치의 인계 내용을 대조한다.

## 31-1 인계 기록

- `ae1907e` PR 양식의 네 제목과 '안 함' 안내 확인. `ff0b678` 공동 리뷰어 세 명의 쓰기 권한 확인. GitHub CODEOWNERS 검사 오류 0건.
- `153428d`에서 `git check-attr filter diff merge text`로 신규 경로 83개(26개 확장자)에 LFS 적용, 기존 미디어 83개와 대조군 10개에 미적용 확인. `git diff --exit-code 0fe029b -- Assets Docs/Screenshots Tools` 통과.
- 별도 저장소에서 `git add`, `git lfs ls-files`, `git checkout-index`로 PNG, WAV, FBX만 포인터로 저장하고 6개 파일 모두 원본과 동일하게 복원했다. `git lfs fsck --pointers --objects` 통과.
- `2fed283` 완료 기록 표의 세 열과 31장 링크 확인. `git diff --check origin/main...HEAD` 통과. `gh pr view 7`로 대상 브랜치와 변경 범위를 확인했다.
- LFS 원격 전송 시험은 안 함. 임시 저장소 간 전송 시험은 실행 정책으로 차단됐다. GitHub LFS 용량과 비용 확인은 안 함. 사용량 조회 결과는 `gh: Not Found (HTTP 404)`로, 저장소 소유자의 확인이 필요하다.
- 기본 브랜치에 설정이 없던 첫 PR이라 양식 자동 채움과 자동 리뷰 요청 시험은 안 함. 별도 리뷰 요청 없이 인계한다. Unity 빌드와 플레이 시험은 안 함.
