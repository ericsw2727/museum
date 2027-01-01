# 00-M02 로비 북쪽 벽과 빈 현판, 안내판 틀

유성원 · `art/a-13-scenery` · 1층 00 로비와 대회랑 배경

[북쪽 벽](Preview.png) · [현판과 나무 살](PlaqueDetail.png) · [안내판](GuideBoard.png) · [안내판 세부](GuideBoardDetail.png)

| 모델 | 삼각형 수 | 폭 × 높이 × 깊이 | 기준점 |
| --- | ---: | --- | --- |
| [GuideBoard.glb](GuideBoard.glb) | 316,512 | 4.970 × 4.427 × 0.580 m | 바닥 중심 |
| [LobbyNorthWall.glb](LobbyNorthWall.glb) | 1,204,048 | 18.000 × 15.400 × 0.680 m | 바닥 중심 |

## 제작과 출처

- [진행표](../../../../Docs/Assets/Progress/A_성원.md)의 항목과 [MuseumNave.cs](../../../../Assets/_Project/Code/World/Building/MuseumNave.cs)의 북쪽 벽 치수를 따랐다. 벽은 18 × 15.4 m이고 가운데 문이 비우는 폭은 4.24 m다. 안내판은 4.97 × 4.25 m 자리에 맞췄다.
- 현판과 문 위 간판, 안내판의 이름 칸은 모두 비워 두었다. 글자는 게임에서 넣는다. 안내판에는 관별 색과 세밀화 문양만 넣었다.
- AI 에이전트가 작성한 Python 코드(NumPy, Pillow)와 Blender 5.2.3 LTS로 만들었다. 조명 배치는 [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)를 참고했다. 그림의 학은 저장소에 이미 있는 [Celadon.png](../../../../Assets/Resources/Art/Celadon.png)에서 가져왔다. 이 이미지는 생성형 AI(OpenAI gpt-image)로 만든 것이며 [SOURCES.csv](../../../../Docs/Assets/SOURCES.csv)에 등록되어 있고, 약관 확인이 필요하다고 적혀 있다. 나머지는 모두 코드로 그렸다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다.
- 벽걸이 안내판의 원점은 판 아래쪽 가운데다.
- 문 위 조명과 안내판 조명은 모양만 있고 실제 빛을 내지 않는다.
- 면 방향과 음영 방향이 어긋난 면은 없다.
- 시안 단계이므로 Unity 임포트, 충돌체, 빌드와 자동 완주는 안 함.
