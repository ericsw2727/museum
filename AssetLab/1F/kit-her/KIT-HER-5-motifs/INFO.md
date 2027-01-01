# KIT-HER-5 전통 건축 원형 벽 장식 3종

설호현 · `art/b-kit-her-palace` · 1층 전통 건축관 02~05번 방 공용

[세 장식을 함께 놓은 모습](Preview.png)

단위는 m이며 위는 +Y, 앞은 -Z다. 벽면이 Z = 0이고 무늬는 -Z를 향한다. 원점은 장식의 중심이다.

| 모델 | 내용 | 캡처 | 삼각형 수 | 폭 × 높이 × 깊이 |
| --- | --- | --- | ---: | --- |
| [PalaceRoundel1.glb](PalaceRoundel1.glb) | 활짝 핀 연꽃 | [전체](PalaceRoundel1.png) · [확대](PalaceRoundel1Detail.png) | 28,404 | 1.116 × 1.116 × 0.260 m |
| [PalaceRoundel2.glb](PalaceRoundel2.glb) | 꽃살과 붉은 구슬 | [전체](PalaceRoundel2.png) · [확대](PalaceRoundel2Detail.png) | 24,932 | 1.116 × 1.116 × 0.281 m |
| [PalaceRoundel3.glb](PalaceRoundel3.glb) | 구름 속을 나는 학 | [전체](PalaceRoundel3.png) · [확대](PalaceRoundel3Detail.png) | 33,716 | 1.116 × 1.116 × 0.165 m |

## 제작과 출처

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [진행표](../../../../Docs/Assets/Progress/B_호현.md), [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)의 치수를 바탕으로 만든 창작 시안이다. 기존 시안의 크기와 파일 이름, 원점을 그대로 유지했다. 전통 연꽃과 꽃살, 학 무늬에서 착안했다.
- 금색 테두리 안쪽에 작은 구슬을 둘렀다. 연꽃과 구슬 받침은 꽃잎을 겹겹이 세운 형상이고, 학은 깃털을 한 장씩 겹쳐 만들었다.
- [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)와 앞서 만든 유물의 제작 방식을 활용했다. 로컬 stdio MCP 서버로 Blender 5.2.3 LTS를 실행하고 AI 에이전트가 작성한 Python 코드(NumPy, Pillow)로 메시와 텍스처를 만들었다. 외부 모델이나 이미지는 쓰지 않았다.
- 세 모델 모두 청동과 화강암 노멀맵을 1024 × 1024로 내장했고, PalaceRoundel2에는 나무 색상 맵과 노멀맵도 넣었다. 나머지 색은 정점 색상에 담았다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 뒤집힌 면이 없는지도 부품별로 검사했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다.
- PalaceRoundel1은 꽃잎이 겹친 안쪽 32개 면에서 면 방향과 음영 방향이 어긋난다. 아주 작은 면이라 렌더에서는 보이지 않는다.
- 시안 단계이므로 Unity 임포트, 충돌체 확인, 빌드와 자동 완주는 안 함. 게임 적용 전에 삼각형 수를 줄이고 전시실 배치를 확인한다.
