# 00-M03 대회랑 바닥 타일, 관별 색 바닥 띠, 중앙 원형 문양

유성원 · `art/a-13-scenery` · 1층 00 로비와 대회랑 배경

[조립한 모습](Preview.png) · [색 띠와 줄눈](Detail.png) · [원형 문양](Medallion.png) · [관별 색 띠](Bands.png)

| 모델 | 삼각형 수 | 폭 × 높이 × 깊이 | 기준점 |
| --- | ---: | --- | --- |
| [FloorBandHeritage.glb](FloorBandHeritage.glb) | 83,328 | 0.460 × 0.015 × 4.000 m | 바닥 중심 |
| [FloorBandMusic.glb](FloorBandMusic.glb) | 83,328 | 0.460 × 0.015 × 4.000 m | 바닥 중심 |
| [FloorBandNature.glb](FloorBandNature.glb) | 83,328 | 0.460 × 0.015 × 4.000 m | 바닥 중심 |
| [FloorBandSea.glb](FloorBandSea.glb) | 83,328 | 0.460 × 0.015 × 4.000 m | 바닥 중심 |
| [Medallion.glb](Medallion.glb) | 56,000 | 4.580 × 0.023 × 4.580 m | 바닥 중심 |
| [NaveFloor.glb](NaveFloor.glb) | 586,680 | 18.000 × 0.042 × 16.000 m | 바닥 중심 |

## 제작과 출처

- [진행표](../../../../Docs/Assets/Progress/A_성원.md)의 항목과 [MuseumNave.cs](../../../../Assets/_Project/Code/World/Building/MuseumNave.cs)의 16 m 구간 치수를 기준으로 만들었다. 바닥은 18 × 16 m 한 구간이며 남북으로 반복된다.
- 색 띠는 길이 4 m이고 바닥의 홈 위에 놓는다. 전통 건축, 우리 음악, 바다와 항해, 자연사의 네 색이 있다. 원형 문양은 지름 4.58 m이며 바닥 위에 얹는다.
- AI 에이전트가 작성한 Python 코드(NumPy, Pillow)와 Blender 5.2.3 LTS로 만들었다. 조명 배치는 [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)를 참고했다. 그림의 학은 저장소에 이미 있는 [Celadon.png](../../../../Assets/Resources/Art/Celadon.png)에서 가져왔다. 이 이미지는 생성형 AI(OpenAI gpt-image)로 만든 것이며 [SOURCES.csv](../../../../Docs/Assets/SOURCES.csv)에 등록되어 있고, 약관 확인이 필요하다고 적혀 있다. 나머지는 모두 코드로 그렸다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다.
- 바닥 두 구간을 이어 놓고 색 띠와 원형 문양을 얹어 이음매를 캡처로 확인했다.
- 원형 문양은 두께가 약 2 cm이므로 충돌체는 넣지 않고 바닥과 겹쳐 깜빡이지 않는지 게임에서 확인해야 한다.
- 면 방향과 음영 방향이 어긋난 작은 면이 모두 2개 있다. 캡처에서는 눈에 띄지 않는다.
- 시안 단계이므로 Unity 임포트, 충돌체, 빌드와 자동 완주는 안 함.
