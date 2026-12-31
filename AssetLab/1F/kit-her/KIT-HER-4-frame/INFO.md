# KIT-HER-4 전통 건축 방 안쪽 문틀과 모서리 기둥

설호현, `art/b-kit-her`, 1층 맵, 배경

전통 건축 관 02~05번 공용으로 주칠과 청록 단청을 썼다. 왼쪽은 모서리 기둥, 오른쪽은 4.6 × 4.38m 문 안쪽 틀이다. 출입구 벽과 원점을 맞춘다. 기둥은 별도 모듈이며 벽의 실내 쪽 구석에 배치한다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [PalaceCorner.glb](PalaceCorner.glb) | 504 | 0.440 × 5.992 × 0.425 |
| [PalaceJamb.glb](PalaceJamb.glb) | 1,184 | 5.860 × 5.992 × 0.452 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
