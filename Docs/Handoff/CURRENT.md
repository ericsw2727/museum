# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다.

- 담당자: 설호현
- 카드: 31-1 PR 양식, CODEOWNERS, LFS, `DONE.md`
- 브랜치: build/31-1
- 끝난 것: `main`의 `0fe029b`에서 작업 브랜치를 만들고 공동 리뷰어 세 명의 쓰기 권한을 확인했다.
- 하던 것: 담당자와 작업 순서 등록
- 다음 할 일: `.github/pull_request_template.md`에 31장 8절의 네 항목을 넣는다.
- 막힌 것: 없음
- 검사: `git pull --ff-only origin main` 최신 상태, `git status -sb` 시작 전 변경 없음, `gh api repos/ericsw2727/museum/collaborators` 세 명 모두 쓰기 가능. 시험 PR 병합은 안 함.

## 31-1 진행 순서

1. [ ] PR 양식에 카드 번호, 증거, 시험 결과, 문서 변경을 넣는다.
2. [ ] 모든 경로의 공동 리뷰어를 `.github/CODEOWNERS`에 등록한다.
3. [ ] 기존 파일과 이력을 유지하고 새 그림, 소리, 모델에 Git LFS를 적용한다.
4. [ ] `DONE.md`에 완료 카드, PR, 날짜를 기록할 표를 만든다.
5. [ ] 시험 PR을 올리고 다른 팀원의 검토와 Squash Merge 결과를 확인한다.
