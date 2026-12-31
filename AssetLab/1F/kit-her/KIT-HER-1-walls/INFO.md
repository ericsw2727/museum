# KIT-HER-1 전통 건축 벽 패널. 문 있는 벽과 막힌 벽 두 종류

설호현, `art/b-kit-her`, 1층 맵, 배경

전통 건축 관 02~05번 공용으로 주칠과 청록 단청을 썼다. 위부터 4m 연장 벽, 16m 막힌 벽, 16m 출입구 벽이다. 24m 벽에는 연장 벽을 X = ±10m에 붙인다. 벽의 뒷면이 Z = 0이고 실내는 -Z다. 문 폭 4.6m, 높이 4.38m다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [PalaceExtension.glb](PalaceExtension.glb) | 648 | 4.000 × 7.400 × 0.405 |
| [PalacePanel.glb](PalacePanel.glb) | 2,192 | 16.000 × 7.400 × 0.405 |
| [PalacePortal.glb](PalacePortal.glb) | 1,984 | 16.000 × 7.400 × 0.405 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
