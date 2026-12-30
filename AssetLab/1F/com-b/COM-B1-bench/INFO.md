# COM-B1 관람 의자. 관별 방석 색 변형

설호현, `art/b-com-b`, 1층 맵, 배경

호두나무 좌판과 황동 발굽 위에 방석 세 장을 얹었다. 방석과 테두리는 MuseumPlan의 Accent와 Pale을 썼다. 좌상부터 전통 건축, 우리 음악, 자연사, 바다와 항해 순서다. 외곽 3.36 × 1.08m, 높이 0.637m이며 기존 Bench 중심에 놓는다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [BenchHeritage.glb](BenchHeritage.glb) | 1,616 | 3.360 × 0.637 × 1.080 |
| [BenchMusic.glb](BenchMusic.glb) | 1,616 | 3.360 × 0.637 × 1.080 |
| [BenchNature.glb](BenchNature.glb) | 1,616 | 3.360 × 0.637 × 1.080 |
| [BenchSea.glb](BenchSea.glb) | 1,616 | 3.360 × 0.637 × 1.080 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumCampus.cs](../../../../Assets/_Project/Code/World/Building/MuseumCampus.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
