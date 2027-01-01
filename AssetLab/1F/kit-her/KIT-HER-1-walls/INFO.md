# KIT-HER-1 전통 건축 벽 패널 3종

설호현 · `art/b-kit-her-palace` · 1층 전통 건축관 02~05번 방 공용

[공용 세트를 조립한 방](Preview.png) · [출입구 쪽](Detail.png) · [방 구석](Crown.png)

세 그림은 KIT-HER-1~5를 게임 치수대로 맞춰 본 것이며 이 폴더의 모델은 벽 3종이다.

단위는 m이며 위는 +Y, 앞은 -Z다. 벽의 뒷면이 Z = 0이고 실내는 -Z다. 24m 벽에는 연장 벽을 X = ±10m에 붙인다. 출입구는 폭 4.6m, 높이 4.38m다.

| 모델 | 내용 | 캡처 | 삼각형 수 | 폭 × 높이 × 깊이 |
| --- | --- | --- | ---: | --- |
| [PalacePanel.glb](PalacePanel.glb) | 막힌 벽 | [전체](PalacePanel.png) · [단청과 창살](PalacePanelDetail.png) | 283,601 | 16.000 × 7.400 × 0.405 m |
| [PalacePortal.glb](PalacePortal.glb) | 출입구 벽 | [전체](PalacePortal.png) · [문 위쪽](PalacePortalDetail.png) | 222,693 | 16.000 × 7.400 × 0.405 m |
| [PalaceExtension.glb](PalaceExtension.glb) | 연장 벽 | [전체](PalaceExtension.png) · [단청과 창살](PalaceExtensionDetail.png) | 71,081 | 4.000 × 7.400 × 0.405 m |

## 제작과 출처

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [진행표](../../../../Docs/Assets/Progress/B_호현.md), [MuseumWalls.cs](../../../../Assets/_Project/Code/World/Building/MuseumWalls.cs)의 치수를 바탕으로 만든 창작 시안이다. 기존 시안의 크기와 파일 이름, 원점을 그대로 유지했다. 특정 건물을 복제한 것이 아니라 전통 목조 건축의 구성과 단청에서 착안했다.
- 4m마다 붉은 기둥을 세우고 아래부터 화강암 기단, 꽃을 넣은 판벽, 꽃무늬를 도드라지게 찍은 회벽, 꽃살 교창을 쌓았다.
- 위쪽에는 연꽃과 긴 꽃잎으로 장식한 단청 보, 화반, 서까래 끝을 얹었다. 꽃잎은 색 단계마다 조금씩 높이를 준 실제 형상이다.
- 출입구 둘레는 KIT-HER-4 문틀이 붙는 자리라 평평하게 비워 두었다.
- [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)와 앞서 만든 유물의 제작 방식을 활용했다. 로컬 stdio MCP 서버로 Blender 5.2.3 LTS를 실행하고 AI 에이전트가 작성한 Python 코드(NumPy, Pillow)로 메시와 텍스처를 만들었다. 외부 모델이나 이미지는 쓰지 않았다.
- 세 모델 모두 나무와 화강암 색상 맵, 나무와 천, 화강암, 청동 노멀맵을 1024 × 1024로 내장했다. 단청 색과 오목한 곳의 그늘은 정점 색상에 담았다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 뒤집힌 면이 없는지도 부품별로 검사했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다.
- 출입구 4.6 × 4.38m 안에 들어온 정점이 없다.
- 회벽 재질에 약한 주황색 발광값이 들어 있어 어두운 방에서 벽이 조금 붉게 보인다. 게임 적용 때 전시실 조명에 맞춰 끄거나 낮춘다.
- 시안 단계이므로 Unity 임포트, 충돌체 확인, 빌드와 자동 완주는 안 함. 게임 적용 전에 삼각형 수를 줄이고 전시실 배치를 확인한다.
