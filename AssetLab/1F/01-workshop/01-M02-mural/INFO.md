# 01-M02 북쪽 벽 대형 벽화

유성원 · `art/a-13-scenery` · 1층 01 복원실 배경

[벽화 그림](Mural.png) · [벽에 건 모습](Preview.png)

| 모델 | 삼각형 수 | 폭 × 높이 × 깊이 | 기준점 |
| --- | ---: | --- | --- |
| [MuralFrame.glb](MuralFrame.glb) | 414,816 | 7.720 × 2.360 × 0.154 m | 바닥 중심 |

## 제작과 출처

- [진행표](../../../../Docs/Assets/Progress/A_성원.md)의 ‘북쪽 벽 대형 벽화’다. 그림은 4096 × 1190px로, [MuseumRoom.cs](../../../../Assets/_Project/Code/World/Building/MuseumRoom.cs)의 벽화 면 7.47 × 2.17 m와 비율이 같다. 액자 모델은 7.7 × 2.35 m 자리에 맞췄고 그림은 포함하지 않는다.
- 조선 병풍에 쓰인 해와 달, 산봉우리, 폭포, 물결, 소나무 구성을 참고한 창작 그림이다. 기존 벽화의 붉은 해와 학, 초록과 주황 언덕, 누각을 이어받았다. 문자와 인물은 없다.
- AI 에이전트가 작성한 Python 코드(NumPy, Pillow)와 Blender 5.2.3 LTS로 만들었다. 조명 배치는 [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)를 참고했다. 그림의 학는 저장소에 이미 있는 [Celadon.png](../../../../Assets/Resources/Art/Celadon.png)에서 가져왔다. 이 이미지는 생성형 AI(OpenAI gpt-image)로 만든 것이며 [SOURCES.csv](../../../../Docs/Assets/SOURCES.csv)에 등록되어 있고, 약관 확인이 필요하다고 적혀 있다. 새로 생성한 이미지는 없다. 나머지는 모두 코드로 그렸다.

## 확인 결과와 다음 작업

- 그림을 원본 크기로 확인하고, 01-M01 모듈로 꾸민 방의 북쪽 벽에 걸어 렌더링했다. 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다.
- 받침대가 아닌 벽걸이 액자이므로 원점은 액자 아래쪽 가운데다.
- 시안 단계이므로 Unity 임포트, 충돌체, 빌드와 자동 완주는 안 함.
