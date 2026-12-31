# KIT-NAT-1 자연사 벽 패널. 문 있는 벽과 막힌 벽 두 종류

설호현, `art/b-kit-nat`, 1층 맵, 배경

자연사 관 14~17번 공용으로 녹색 패널과 잎맥을 썼다. 위부터 4m 연장 벽, 16m 막힌 벽, 16m 출입구 벽이다. 24m 벽에는 연장 벽을 X = ±10m에 붙인다. 벽의 뒷면이 Z = 0이고 실내는 -Z다. 문 폭 4.6m, 높이 4.38m다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [SylvanExtension.glb](SylvanExtension.glb) | 712 | 4.000 × 7.400 × 0.389 |
| [SylvanPanel.glb](SylvanPanel.glb) | 2,448 | 16.000 × 7.400 × 0.389 |
| [SylvanPortal.glb](SylvanPortal.glb) | 2,240 | 16.000 × 7.400 × 0.389 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
