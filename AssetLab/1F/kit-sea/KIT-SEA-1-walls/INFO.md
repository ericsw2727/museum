# KIT-SEA-1 전시실 벽 패널

유성원 · 1층 10~13번 바다와 항해 공용 · [모델 렌더](Preview.png)

문형과 막힘형은 폭 16m, 연장판은 4m, 높이는 모두 7.4m다. 기준점은 바닥의 벽선 중심이며 실내 면이 GLB의 -Z를 향한다. 문형 중심을 비워 폭 4.6m, 높이 4.38m를 확보했다. 동쪽 회랑은 문형, 서쪽은 막힘형이다. 남북 벽은 중앙 16m 양옆에 연장판을 한 장씩 붙이고 13번 남쪽은 막힘형을 쓴다.

- [SeaPassage.glb](SeaPassage.glb)
- [SeaWall.glb](SeaWall.glb)
- [SeaWing.glb](SeaWing.glb)

[전시실 배치](../../../../Assets/_Project/Code/World/Building/MuseumCampus.cs)를 참고해 Blender 5.2.3의 Python으로 형상과 재질을 직접 만들었다. 외부 모델과 텍스처 사용 없음.
GLB를 Blender에서 다시 열고 Cycles로 캡처했다. 시안 단계로 Unity 임포트, 충돌 확인, 빌드와 자동 완주는 안 함.
