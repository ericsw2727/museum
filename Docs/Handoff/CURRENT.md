# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다. 32-1은 [초안 PR #8](https://github.com/ericsw2727/museum/pull/8)의 `qa/32-1` 브랜치에서 이어받는다.

- 담당자:
- 카드: 32-1 지금 빌드와 자동 검사 결과 기록
- 브랜치: qa/32-1
- 끝난 것: `08b7469` 시험 계획 등록. `fa9e567`, `ee3eabb`, `e3e60d2`에서 [세 회차의 실행 결과와 오류 원문](32-1-windows.md)을 기록했다.
- 하던 것: 세 번 모두 빌드 스크립트가 Unity 실행 단계에서 중단됐다. 카드 완료와 병합은 보류했다.
- 다음 할 일: Unity 6000.6.3f1이 준비된 PC에서 `qa/32-1`을 받아 담당자를 등록하고 [재현 절차](32-1-windows.md#재현-절차)에 따라 기준 커밋 `6fd1ebe`로 빌드와 자동 검사를 세 번 재시도한다.
- 막힌 것: `Tools/BuildGallery.ps1:29`의 `Start-Process`에서 `지정된 파일을 찾을 수 없습니다.`가 발생했다. `Test-Path 'C:\Program Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe'` 결과는 `False`다.
- 검사: `Tools/BuildGallery.ps1` 3회 실패(각 종료 코드 1). Unity 컴파일, Windows 플레이어 빌드, `Tools/TestGallery.ps1`은 안 함. `git diff --check origin/main...HEAD` 통과.

## 32-1 진행 순서

1. [x] 기준 커밋의 새 복사본에서 1회차 결과를 기록했다.
2. [x] 이전 로그와 빌드가 없는 별도 폴더에서 2회차 결과를 기록했다.
3. [x] 3회차 결과를 기록하고 세 번 모두 같은 오류인지 확인했다. 매회 프로젝트 파일 522개가 원본과 일치했다.
4. [x] 초안 PR에 시험 기록을 연결하고 인계할 브랜치와 재현 절차를 확인했다.
5. [ ] 지정 에디터가 있는 환경에서 실제 빌드와 자동 검사 결과를 기존 기록에 추가한다. 실패한 회차의 로그도 보존한다.
