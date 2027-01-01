# KIT-HER-4 전통 건축 문틀과 구석 기둥

설호현 · `art/b-kit-her-palace` · 1층 전통 건축관 02~05번 방 공용

[두 모델을 함께 놓은 모습](Preview.png)

단위는 m이며 위는 +Y, 앞은 -Z다. 문틀은 KIT-HER-1 출입구 벽과 원점을 맞춰 붙이고, 기둥은 방 구석의 실내 쪽에 세운다.

| 모델 | 내용 | 캡처 | 삼각형 수 | 폭 × 높이 × 깊이 |
| --- | --- | --- | ---: | --- |
| [PalaceJamb.glb](PalaceJamb.glb) | 문 안쪽 틀 | [전체](PalaceJamb.png) · [윗부분](PalaceJambDetail.png) | 134,448 | 5.860 × 5.992 × 0.452 m |
| [PalaceCorner.glb](PalaceCorner.glb) | 구석 기둥 | [전체](PalaceCorner.png) · [기둥머리](PalaceCornerDetail.png) | 21,680 | 0.440 × 5.992 × 0.424 m |

## 제작과 출처

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [진행표](../../../../Docs/Assets/Progress/B_호현.md), [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)의 치수를 바탕으로 만든 창작 시안이다. 기존 시안의 크기와 파일 이름, 원점을 그대로 유지했다.
- 돌 주춧돌 위에 둥근 붉은 기둥을 세우고 기둥머리에 단청 띠와 꽃잎, 받침목을 얹었다.
- 문 위에는 단청 보와 물결 모양 낙양각을 걸고 가운데에 현판을 달았다. 현판은 글자 없이 비워 두었다.
- [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)와 앞서 만든 유물의 제작 방식을 활용했다. 로컬 stdio MCP 서버로 Blender 5.2.3 LTS를 실행하고 AI 에이전트가 작성한 Python 코드(NumPy, Pillow)로 메시와 텍스처를 만들었다. 외부 모델이나 이미지는 쓰지 않았다.
- 두 모델 모두 나무와 화강암 색상 맵, 나무와 화강암, 청동 노멀맵을 1024 × 1024로 내장했다. 단청 색과 그늘은 정점 색상에 담았다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 뒤집힌 면이 없는지도 부품별로 검사했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다.
- 문틀 정점 가운데 출입구 4.6 × 4.38m 안에 들어온 것이 없다.
- 시안 단계이므로 Unity 임포트, 충돌체 확인, 빌드와 자동 완주는 안 함. 게임 적용 전에 삼각형 수를 줄이고 전시실 배치를 확인한다.
