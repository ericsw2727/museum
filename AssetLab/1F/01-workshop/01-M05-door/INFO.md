# 01-M05 후문 두 짝과 문틀, 지진으로 생긴 벽 균열

유성원 · `art/a-13-scenery` · 1층 01 복원실 배경

[전체 모습](Preview.png) · [닫힌 문](Door.png) · [해와 산 장식](DoorDetail.png) · [문틀](FrameDetail.png) · [벽 균열](Crack.png)

| 모델 | 삼각형 수 | 폭 × 높이 × 깊이 | 기준점 |
| --- | ---: | --- | --- |
| [CrackCorner.glb](CrackCorner.glb) | 60,856 | 1.325 × 1.039 × 0.026 m | 바닥 중심 |
| [CrackTall.glb](CrackTall.glb) | 75,592 | 1.282 × 2.804 × 0.027 m | 바닥 중심 |
| [DoorFrame.glb](DoorFrame.glb) | 144,432 | 6.230 × 4.215 × 0.404 m | 바닥 중심 |
| [DoorLeaf.glb](DoorLeaf.glb) | 252,896 | 2.110 × 3.710 × 0.252 m | 바닥 중심 |

## 제작과 출처

- [WorkshopDoor.cs](../../../../Assets/_Project/Code/World/Building/WorkshopDoor.cs)와 [MuseumRoom.cs](../../../../Assets/_Project/Code/World/Building/MuseumRoom.cs)의 치수를 따랐다. 문 한 짝은 2.11 × 3.71 m이고 문틀이 비우는 폭은 4.22 m다.
- 기존 코드처럼 같은 문짝을 180도 돌려 반대쪽에 쓴다. 두 짝이 만나면 해와 산이 있는 둥근 장식이 이어진다. 문틀 가운데 현판은 비워 두었다.
- 균열은 벽면 위에 붙이는 얇은 모델이며 벽을 실제로 뚫지 않는다. 세로로 긴 것과 모서리에서 뻗는 것 두 가지다.
- AI 에이전트가 작성한 Python 코드(NumPy, Pillow)와 Blender 5.2.3 LTS로 만들었다. 조명 배치는 [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)를 참고했다. 외부 모델과 이미지, 이미지 생성 모델은 쓰지 않았다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다. 문을 닫은 상태와 조금 연 상태로 놓아 가운데 이음매를 확인했다.
- 문 가운데 장식이 튀어나와 문짝 전체 깊이가 0.252 m다. 기존 벽 속 공간에 들어가려면 게임 적용 전에 장식 두께를 줄이거나 공간을 넓혀야 한다.
- 면 방향과 음영 방향이 어긋난 작은 면이 균열에 71개, 문 장식에 2개 있다. 캡처에서는 눈에 띄지 않는다.
- 시안 단계이므로 Unity 임포트, 충돌체, 빌드와 자동 완주는 안 함.
