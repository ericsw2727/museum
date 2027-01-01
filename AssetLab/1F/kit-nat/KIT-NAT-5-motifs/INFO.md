# KIT-NAT-5 자연사관 원형 벽 장식 3종

설호현 · `art/b-kit-nat-sylvan` · 1층 자연사관 14~17번 방 공용

[세 장식을 함께 놓은 모습](Preview.png)

단위는 m이며 위는 +Y, 앞은 -Z다. 벽면이 Z = 0이고 무늬는 -Z를 향한다. 원점은 장식의 중심이다.

| 모델 | 내용 | 캡처 | 삼각형 수 | 폭 × 높이 × 깊이 |
| --- | --- | --- | ---: | --- |
| [SylvanRoundel1.glb](SylvanRoundel1.glb) | 고사리에 둘러싸인 암모나이트 | [전체](SylvanRoundel1.png) · [확대](SylvanRoundel1Detail.png) | 24,522 | 1.116 × 1.116 × 0.224 m |
| [SylvanRoundel2.glb](SylvanRoundel2.glb) | 해바라기 | [전체](SylvanRoundel2.png) · [확대](SylvanRoundel2Detail.png) | 46,062 | 1.116 × 1.116 × 0.279 m |
| [SylvanRoundel3.glb](SylvanRoundel3.glb) | 꽃 위를 나는 파란 나비 | [전체](SylvanRoundel3.png) · [확대](SylvanRoundel3Detail.png) | 27,836 | 1.116 × 1.116 × 0.187 m |

## 제작과 출처

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [진행표](../../../../Docs/Assets/Progress/B_호현.md), [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)의 치수를 바탕으로 만든 창작 시안이다. 기존 시안의 크기와 파일 이름, 원점을 그대로 유지했다.
- 세 장식 모두 나무 테두리에 잎을 화환처럼 둘렀다. 암모나이트는 안으로 갈수록 좁아지는 나선에 마디를 새겼고, 해바라기는 꽃잎을 세 겹으로 세우고 씨앗을 나선으로 박았다. 나비는 날개 맥 사이를 색 칸으로 나눴다.
- [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)와 앞서 만든 유물의 제작 방식을 활용했다. 로컬 stdio MCP 서버로 Blender 5.2.3 LTS를 실행하고 AI 에이전트가 작성한 Python 코드(NumPy, Pillow)로 메시와 텍스처를 만들었다. 외부 모델이나 이미지는 쓰지 않았다.
- 세 모델 모두 나무 색상 맵과 나무, 청동, 화강암 노멀맵을 1024 × 1024로 내장했다. 나머지 색은 정점 색상에 담았다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 뒤집힌 면이 없는지도 부품별로 검사했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다.
- SylvanRoundel2는 작은 면 50개에서 면 방향과 음영 방향이 어긋나지만 렌더에서는 보이지 않는다.
- 시안 단계이므로 Unity 임포트, 충돌체 확인, 빌드와 자동 완주는 안 함. 게임 적용 전에 삼각형 수를 줄이고 전시실 배치를 확인한다.
