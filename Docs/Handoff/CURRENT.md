# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다.

- 담당자: 설호현
- 카드: 31-1 PR 양식, CODEOWNERS, LFS, `DONE.md`
- 브랜치: build/31-1
- 끝난 것: `b491b20` 담당자 등록, `ae1907e` PR 양식, `ff0b678` 공동 리뷰어, `153428d` 신규 미디어 LFS 적용. 완료 기록 표의 세 열과 링크 확인.
- 하던 것: `Docs/Handoff/DONE.md` 작성 및 검사 완료. 31-1은 병합 전이라 표에 추가하지 않았다.
- 다음 할 일: `build/31-1`에서 `main`으로 시험 PR을 열고 변경 범위와 검사 결과를 확인한다.
- 막힌 것: GitHub 소유자 계정의 LFS 사용량 조회에서 `gh: Not Found (HTTP 404)`가 반환됐다. 현재 계정은 저장소 관리자 권한이 없다.
- 검사: 아래 단계별 결과 참고. 시험 PR 병합은 안 함.

## 31-1 진행 순서

1. [x] PR 양식에 카드 번호, 증거, 시험 결과, 문서 변경을 넣는다.
2. [x] 모든 경로의 공동 리뷰어를 `.github/CODEOWNERS`에 등록한다.
3. [x] 기존 파일과 이력을 유지하고 새 그림, 소리, 모델에 Git LFS를 적용한다.
4. [x] `DONE.md`에 완료 카드, PR, 날짜를 기록할 표를 만든다.
5. [ ] 시험 PR을 올리고 다른 팀원의 검토와 Squash Merge 결과를 확인한다.

## 검사 기록

- 시작 전 `git pull --ff-only origin main` 최신 상태(`0fe029b`), `git status -sb` 변경 없음. `gh api repos/ericsw2727/museum/collaborators`에서 세 명 모두 쓰기 가능.
- 1단계 `Get-Content .github/pull_request_template.md`로 네 제목의 순서와 개수, '안 함' 안내 검사 통과.
- 2단계 `Get-Content .github/CODEOWNERS`와 `gh api repos/ericsw2727/museum/collaborators`로 단일 `*` 규칙의 세 계정과 쓰기 권한 대조 통과. `gh api 'repos/ericsw2727/museum/codeowners/errors?ref=build%2F31-1'` 오류 0건.
- 3단계 `git check-attr filter diff merge text`로 신규 경로 83개(26개 확장자)에 LFS 적용, 기존 미디어 83개와 다른 형식 10개에 미적용 확인. `git diff --exit-code 0fe029b -- Assets Docs/Screenshots Tools` 통과.
- 별도 로컬 저장소에서 `git add`, `git lfs ls-files`, `git checkout-index`로 PNG, WAV, FBX만 포인터로 저장되는지 확인하고 예외 경로 2개와 `.meta`를 포함한 6개의 복원 결과가 원본과 일치했다.
- LFS 원격 전송 시험은 안 함. 임시 저장소 간 전송 시험이 실행 정책으로 차단되어 로컬 복원까지 확인했다. GitHub LFS 저장 용량과 비용 확인은 안 함. 저장소 소유자의 설정 확인이 필요하다.
- 4단계 `Get-Content Docs/Handoff/DONE.md`와 `Test-Path`로 카드, PR, 병합일 세 열과 31장 링크, 완료 기록 0건 확인. `git lfs fsck --pointers --objects` 통과.
