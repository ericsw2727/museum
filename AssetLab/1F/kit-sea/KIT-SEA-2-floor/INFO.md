# KIT-SEA-2 바닥 타일과 테두리

유성원 · 1층 10~13번 바다와 항해 공용 · [모델 렌더](Preview.png)

각 4×4m이며 바닥면 중심을 원점으로 한다. 6열 4행에 일반판 8개, 변 12개, 모서리 4개를 사용한다. GLB 기준 기본 테두리는 +Z, 모서리는 -X와 +Z 쪽에 있어 90° 단위로 돌려 맞춘다. 방 가장자리에서 1.12m에 푸른 선, 1.30m에 황동 선을 두고 중앙은 유물 조각이 보이도록 비웠다.

- [SeaTile.glb](SeaTile.glb)
- [SeaEdgeTile.glb](SeaEdgeTile.glb)
- [SeaCornerTile.glb](SeaCornerTile.glb)

[전시실 배치](../../../../Assets/_Project/Code/World/Building/MuseumCampus.cs)를 참고해 Blender 5.2.3의 Python으로 형상과 재질을 직접 만들었다. 외부 모델과 텍스처 사용 없음.
GLB를 Blender에서 다시 열고 Cycles로 캡처했다. 시안 단계로 Unity 임포트, 충돌 확인, 빌드와 자동 완주는 안 함.
