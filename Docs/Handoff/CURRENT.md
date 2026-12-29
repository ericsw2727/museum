# CURRENT

사용법은 [31장](../Design/31-work-order-and-handoff.md)에 있다. 한 번에 한 명씩 맡고, `main`에 반영된 인계 내용을 기준으로 이어받는다.

- 담당자: 설호현
- 카드: [22-2 지금 에셋의 출처 기록](../Design/22-assets.md#9-작업-카드와-완료-조건)
- 브랜치: art/22-2
- 끝난 것: 32-1 [PR #8](https://github.com/ericsw2727/museum/pull/8)에서 [Windows 빌드와 자동 검사 기록](32-1-windows.md)을 추가했다. 최초 3회는 Unity 실행 파일이 없어 실패했고, 설치 후 재시험 3회는 모두 통과했다.
- 하던 것: 22-2의 출처 목록을 로컬 브랜치에서 작성했다. 원격에는 아직 반영하지 않았다.
- 다음 할 일: `art/22-2`를 최신 `main`에 맞추고 PR을 올린다.
- 막힌 것: 없음.
- 검사: 기준 커밋 `6fd1ebe`로 빌드와 `Tools/TestGallery.ps1`을 3회 실행해 모두 종료 코드 0.

## 32-1 인계 기록

- 재시험은 에디터 경로만 바꾼 빌드 스크립트 사본으로 진행했다. `Tools/BuildGallery.ps1`은 `C:\Program Files\Unity\Hub\Editor\6000.6.3f1`에 Unity가 있어야 동작한다.
- 20시 10분 시도는 Unity 라이선스 초기화 시간 초과 뒤 `0xE0000001`로 끝났다. Windows 사용자 세션에서 다시 실행한 뒤에는 재현되지 않았다.
- 시험은 모두 같은 PC에서 회차마다 새 폴더로 진행했다. 별도의 PC에서는 시험 안 함.
