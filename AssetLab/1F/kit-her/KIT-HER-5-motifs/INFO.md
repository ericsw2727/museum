# KIT-HER-5 전통 건축 반복용 벽 장식 3종

설호현, `art/b-kit-her`, 1층 맵, 배경

전통 건축 관 02~05번 공용으로 주칠과 청록 단청을 썼다. 반복 배치하는 원형 부조 3종이다. 벽면이 Z = 0이며 무늬는 -Z를 향한다. 원점은 장식 중심이다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [PalaceRoundel1.glb](PalaceRoundel1.glb) | 928 | 1.116 × 1.116 × 0.260 |
| [PalaceRoundel2.glb](PalaceRoundel2.glb) | 848 | 1.116 × 1.116 × 0.281 |
| [PalaceRoundel3.glb](PalaceRoundel3.glb) | 1,312 | 1.116 × 1.116 × 0.165 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
