# COM-C4 바닥 잔해 4종과 유리 얼룩 2종

황유민 · 1층 · `main`

[전체 모습](Preview.png) · [확대](Detail.png) · [확대 0](DebrisWood.png)

잔해는 도자기 파편, 나무 부스러기, 골판지 포장재, 석고 가루 더미다. 얼룩은 손자국과 닦다 만 물때이며 너비 0.94m, 높이 0.70m의 얇은 반투명 판이다. 빗자루와 걸레로 치우는 대상이라 한눈에 구별되게 색과 윤곽을 다르게 했다.

| 모델 | 삼각형 수 | 폭 × 높이 × 깊이 (m) |
|---|---:|---|
| [DebrisCeramic.glb](DebrisCeramic.glb) | 14,120 | 0.926 × 0.332 × 0.778 |
| [DebrisWood.glb](DebrisWood.glb) | 7,924 | 1.072 × 0.299 × 1.014 |
| [DebrisCarton.glb](DebrisCarton.glb) | 10,820 | 0.978 × 0.248 × 0.837 |
| [DebrisPlaster.glb](DebrisPlaster.glb) | 21,396 | 1.035 × 0.204 × 0.856 |
| [SmearHands.glb](SmearHands.glb) | 1,848 | 0.923 × 0.639 × 0.004 |
| [SmearWater.glb](SmearWater.glb) | 2,444 | 0.900 × 0.709 × 0.006 |

Claude가 작성한 Python 스크립트로 Blender 5.2.3에서 형상과 텍스처를 직접 만들었다. 천, 망치 자국 금동, 옻칠, 한지, 화강암, 나뭇결 표면의 색상, 노멀, 거칠기 맵을 1024 × 1024로 내장했고, 색과 오목한 곳의 그늘은 정점 색에 담았다. 조명은 `Tools/AssetExamples/Crown`의 배치를 따랐다. 외부 모델과 이미지는 사용하지 않았다. 위는 +Y, 앞은 -Z다. 캡처는 GLB를 다시 불러와 Cycles로 렌더링했다.

시안 단계로 Unity 임포트, 충돌 검사, 빌드와 자동 완주는 안 함. 게임에 넣기 전에 삼각형 수를 줄여야 한다.
