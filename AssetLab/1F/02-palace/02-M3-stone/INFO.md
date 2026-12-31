# 02-M3 방 전용 장식: 낮은 돌난간, 기단 모서리 장식

설호현, `art/b-02-palace`, 1층 맵, 배경

공용 가구와 겹치지 않는 두 소품이다. 벽 쪽에 놓고 통로와 전시대 주변은 비운다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [Balustrade.glb](Balustrade.glb) | 464 | 3.628 × 0.785 × 0.228 |
| [CornerStone.glb](CornerStone.glb) | 140 | 0.900 × 0.740 × 0.900 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumPlan.cs](../../../../Assets/_Project/Code/World/Building/MuseumPlan.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
