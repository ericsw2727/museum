# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다. 한 번에 한 명씩 맡고, `main`에 반영된 인계 내용을 기준으로 이어받는다.

- 담당자:
- 카드: 32-1 지금 빌드와 자동 검사 결과 기록
- 브랜치: qa/32-1
- 끝난 것: 31-1 [시험 PR #7](https://github.com/ericsw2727/museum/pull/7)에서 PR 양식, CODEOWNERS, 신규 미디어 Git LFS, [완료 기록](DONE.md)을 추가했다. `505e04c`에서 PR의 네 항목과 변경 파일 5개를 확인했다.
- 하던 것: 없음. 32-1은 시작 전이다.
- 다음 할 일: 최신 `main`에서 [32장](../Design/32-tests-and-build.md)을 읽고 `qa/32-1` 브랜치를 만들어 담당자와 시험 순서를 이 파일에 적는다.
- 막힌 것: 32-1 시작을 막는 항목 없음.
- 검사: 32-1 빌드와 자동 검사는 안 함.

## 31-1 인계 기록

- `ae1907e` PR 양식의 네 제목과 '안 함' 안내 확인. `ff0b678` 공동 리뷰어 세 명의 쓰기 권한 확인. GitHub CODEOWNERS 검사 오류 0건.
- `153428d`에서 `git check-attr filter diff merge text`로 신규 경로 83개(26개 확장자)에 LFS 적용, 기존 미디어 83개와 대조군 10개에 미적용 확인. `git diff --exit-code 0fe029b -- Assets Docs/Screenshots Tools` 통과.
- 별도 저장소에서 `git add`, `git lfs ls-files`, `git checkout-index`로 PNG, WAV, FBX만 포인터로 저장하고 6개 파일 모두 원본과 동일하게 복원했다. `git lfs fsck --pointers --objects` 통과.
- `2fed283` 완료 기록 표의 세 열과 31장 링크 확인. `git diff --check origin/main...HEAD` 통과. `gh pr view 7`로 대상 브랜치와 변경 범위를 확인했다.
- LFS 원격 전송 시험은 안 함. 임시 저장소 간 전송 시험은 실행 정책으로 차단됐다. GitHub LFS 용량과 비용 확인은 안 함. 사용량 조회 결과는 `gh: Not Found (HTTP 404)`로, 저장소 소유자의 확인이 필요하다.
- 기본 브랜치에 설정이 없던 첫 PR이라 양식 자동 채움과 자동 리뷰 요청 시험은 안 함. 별도 리뷰 요청 없이 인계한다. Unity 빌드와 플레이 시험은 안 함.
