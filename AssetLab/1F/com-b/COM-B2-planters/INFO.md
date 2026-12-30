# COM-B2 화분 3종. 로비, 대회랑, 전시실 공용

설호현, `art/b-com-b`, 1층 맵, 배경

기존 Planter의 높이 약 0.9m 화분을 기준으로 물레 성형 단면과 금색 띠를 만들고 잎을 접었다. 왼쪽부터 청자색 가지형, 상아색 넓은잎형, 남색 방사형이다. 큰 잎이 통로 쪽으로 뻗지 않도록 배치한다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [PlanterFan.glb](PlanterFan.glb) | 1,976 | 1.566 × 2.612 × 1.587 |
| [PlanterGrove.glb](PlanterGrove.glb) | 1,360 | 1.228 × 2.405 × 1.156 |
| [PlanterRosette.glb](PlanterRosette.glb) | 1,288 | 1.342 × 1.820 × 1.428 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumCampus.cs](../../../../Assets/_Project/Code/World/Building/MuseumCampus.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
