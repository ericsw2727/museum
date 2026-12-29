# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다. 한 번에 한 명씩 맡는다.

- 담당자: 설호현
- 카드: [22-2 지금 에셋의 출처 기록](../Design/22-assets.md#9-작업-카드와-완료-조건)
- 브랜치: art/22-2
- 끝난 것: `8c926e2`에서 순서를 등록하고 `67b9802`에서 게임 에셋 45개를 기록했다. [출처 목록](../Assets/SOURCES.csv)에 문서 전용 파일 40개를 추가했다.
- 하던 것: [검사 절차](../Assets/README.md#누락과-중복-확인)로 파일과 목록을 대조한다.
- 다음 할 일: 경로 누락, 중복, 근거 파일 검사를 마치고 32-1 재시험 절차를 인계한다.
- 막힌 것: 32-1의 [초안 PR #8](https://github.com/ericsw2727/museum/pull/8)은 Unity 6000.6.3f1이 없어 재시험 대기 중이다. 이 PC에는 6000.0.28f1만 설치돼 있어 31장 4절에 따라 31-1만 필요한 22-2를 앞당겼다.
- 검사: 원본 후보와 PDF용 그림 21개를 대조했다. Jua 두 파일과 OFL 사본 세 개가 각각 동일하다. Unity 빌드와 플레이 검사는 안 함.

## 22-2 진행 순서

1. [x] 게임 그림 19개, 효과음 25개, 폰트 1개의 출처를 기록한다.
2. [x] 문서와 PDF 제작용 파일의 원본을 대조하고 사용 조건과 날짜의 근거를 정리한다.
3. [ ] 추적 파일과 CSV를 양방향으로 대조하고 다음 작업자가 32-1을 재개할 수 있게 인계한다.

## 31-1 인계 기록

- `ae1907e` PR 양식의 네 제목과 '안 함' 안내 확인. `ff0b678` 공동 리뷰어 세 명의 쓰기 권한 확인. GitHub CODEOWNERS 검사 오류 0건.
- `153428d`에서 `git check-attr filter diff merge text`로 신규 경로 83개(26개 확장자)에 LFS 적용, 기존 미디어 83개와 대조군 10개에 미적용 확인. `git diff --exit-code 0fe029b -- Assets Docs/Screenshots Tools` 통과.
- 별도 저장소에서 `git add`, `git lfs ls-files`, `git checkout-index`로 PNG, WAV, FBX만 포인터로 저장하고 6개 파일 모두 원본과 동일하게 복원했다. `git lfs fsck --pointers --objects` 통과.
- `2fed283` 완료 기록 표의 세 열과 31장 링크 확인. `git diff --check origin/main...HEAD` 통과. `gh pr view 7`로 대상 브랜치와 변경 범위를 확인했다.
- LFS 원격 전송 시험은 안 함. 임시 저장소 간 전송 시험은 실행 정책으로 차단됐다. GitHub LFS 용량과 비용 확인은 안 함. 사용량 조회 결과는 `gh: Not Found (HTTP 404)`로, 저장소 소유자의 확인이 필요하다.
- 기본 브랜치에 설정이 없던 첫 PR이라 양식 자동 채움과 자동 리뷰 요청 시험은 안 함. 별도 리뷰 요청 없이 인계한다. Unity 빌드와 플레이 시험은 안 함.
