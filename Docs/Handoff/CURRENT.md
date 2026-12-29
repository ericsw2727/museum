# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다.

- 담당자: 설호현
- 카드: 31-1 PR 양식, CODEOWNERS, LFS, `DONE.md`
- 브랜치: build/31-1
- 끝난 것: `b491b20` 담당자 등록, `ae1907e` PR 양식 추가. 공동 리뷰어 세 명의 계정과 권한을 확인했다.
- 하던 것: `.github/CODEOWNERS`에 전체 경로 공동 리뷰어 등록 및 검사 완료
- 다음 할 일: `.gitattributes`에 새 그림, 소리, 모델의 Git LFS 규칙을 추가하고 기존 파일이 그대로인지 확인한다.
- 막힌 것: 없음
- 검사: 아래 단계별 결과 참고. 시험 PR 병합은 안 함.

## 31-1 진행 순서

1. [x] PR 양식에 카드 번호, 증거, 시험 결과, 문서 변경을 넣는다.
2. [x] 모든 경로의 공동 리뷰어를 `.github/CODEOWNERS`에 등록한다.
3. [ ] 기존 파일과 이력을 유지하고 새 그림, 소리, 모델에 Git LFS를 적용한다.
4. [ ] `DONE.md`에 완료 카드, PR, 날짜를 기록할 표를 만든다.
5. [ ] 시험 PR을 올리고 다른 팀원의 검토와 Squash Merge 결과를 확인한다.

## 검사 기록

- 시작 전 `git pull --ff-only origin main` 최신 상태(`0fe029b`), `git status -sb` 변경 없음. `gh api repos/ericsw2727/museum/collaborators`에서 세 명 모두 쓰기 가능.
- 1단계 `Get-Content .github/pull_request_template.md`로 네 제목의 순서와 개수, '안 함' 안내 검사 통과.
- 2단계 `Get-Content .github/CODEOWNERS`와 `gh api repos/ericsw2727/museum/collaborators`로 단일 `*` 규칙의 세 계정과 쓰기 권한 대조 통과.
