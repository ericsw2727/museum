# 00-M05 대회랑 쪽 전시실 정면. 문틀, 빈 간판, 깃발

유성원 · `art/a-13-scenery` · 1층 00 로비와 대회랑 배경

[대회랑에 놓은 모습](Preview.png) · [깃발 네 종](Banners.png) · [깃발 세부](BannerDetail.png) · [자수 문양](MedallionDetail.png) · [전통 건축](FrontHeritage.png) · [우리 음악](FrontMusic.png) · [바다와 항해](FrontSea.png) · [자연사](FrontNature.png) · [간판과 문틀](SignDetail.png)

| 모델 | 삼각형 수 | 폭 × 높이 × 깊이 | 기준점 |
| --- | ---: | --- | --- |
| [BannerHeritage.glb](BannerHeritage.glb) | 117,674 | 3.220 × 5.855 × 0.256 m | 바닥 중심 |
| [BannerMusic.glb](BannerMusic.glb) | 117,674 | 3.220 × 5.855 × 0.256 m | 바닥 중심 |
| [BannerNature.glb](BannerNature.glb) | 117,674 | 3.220 × 5.855 × 0.256 m | 바닥 중심 |
| [BannerSea.glb](BannerSea.glb) | 117,674 | 3.220 × 5.855 × 0.256 m | 바닥 중심 |
| [GalleryFrontHeritage.glb](GalleryFrontHeritage.glb) | 884,672 | 16.000 × 7.326 × 0.900 m | 바닥 중심 |
| [GalleryFrontMusic.glb](GalleryFrontMusic.glb) | 884,672 | 16.000 × 7.326 × 0.900 m | 바닥 중심 |
| [GalleryFrontNature.glb](GalleryFrontNature.glb) | 884,672 | 16.000 × 7.326 × 0.900 m | 바닥 중심 |
| [GalleryFrontSea.glb](GalleryFrontSea.glb) | 884,672 | 16.000 × 7.326 × 0.900 m | 바닥 중심 |

## 제작과 출처

- [진행표](../../../../Docs/Assets/Progress/A_성원.md)의 항목과 [MuseumNave.cs](../../../../Assets/_Project/Code/World/Building/MuseumNave.cs)의 전시실 정면 치수를 따랐다. 폭은 16 m이고 출입구가 비우는 폭은 4.6 m, 높이는 4.38 m다. 네 개 관의 색 변형이 있다.
- 깃발 문양은 관마다 따로 그린 세밀화다. 전통 건축은 누각과 소나무, 우리 음악은 삼태극 북과 가야금, 바다와 항해는 돛배, 자연사는 모란과 나비다. 단청 꽃잎 테두리와 구름무늬 바탕, 물결을 함께 그리고 자수 결을 노멀맵으로 넣었다. 정면 패널에도 같은 그림을 썼다.
- 깃발은 앞뒤 양면이며 뒷면 그림도 좌우가 뒤집히지 않는다. 간판과 번호판, 깃발의 이름 칸은 비워 두었다. 글자는 게임에서 넣는다.
- AI 에이전트가 작성한 Python 코드(NumPy, Pillow)와 Blender 5.2.3 LTS로 만들었다. 조명 배치는 [금관 제작 예제](../../../../Tools/AssetExamples/Crown/)를 참고했다. 그림의 학은 저장소에 이미 있는 [Celadon.png](../../../../Assets/Resources/Art/Celadon.png)에서 가져왔다. 이 이미지는 생성형 AI(OpenAI gpt-image)로 만든 것이며 [SOURCES.csv](../../../../Docs/Assets/SOURCES.csv)에 등록되어 있고, 약관 확인이 필요하다고 적혀 있다. 나머지는 모두 코드로 그렸다.

## 확인 결과와 다음 작업

- 빈 Blender 장면에 GLB를 다시 열어 크기와 원점, 정점 색상, 내장 이미지를 확인했다. 모든 캡처는 다시 불러온 모델을 Cycles로 렌더링한 결과다.
- 깃발 봉 높이를 기존과 같은 7.31 m로 놓고 대회랑 네 구간에서 렌더링했다. 대회랑 캡처의 2층 바닥판과 벽, 전시실 안쪽은 크기를 가늠하기 위한 단순한 판이며 모델에 포함하지 않았다.
- 매단 깃발의 원점은 술 아래쪽 가운데다. 걸이 봉은 기존 코드처럼 2층 바닥판 가장자리를 지나므로 2층을 만들 때 함께 맞춰야 한다.
- 면 방향과 음영 방향이 어긋난 면은 없다.
- 시안 단계이므로 Unity 임포트, 충돌체, 빌드와 자동 완주는 안 함.
