# KIT-SEA-3 천장과 보 및 간접등

유성원 · 1층 10~13번 바다와 항해 공용 · [모델 렌더](Preview.png)

설치 기준 높이 7.4m, 원점은 각 모듈의 천장면 중앙이다. 방 중심 기준 길이 방향 ±4m의 두 줄에 각각 8×8m 채광판을 폭 방향 ±4m, 4×8m 나무살 천장을 ±10m, 길이 8m 보를 ±8m에 둔다. 보 하단의 간접등 중심은 바닥에서 약 7.0m다. 발광 재질로 등 위치를 표시했다.

- [SeaSkylight.glb](SeaSkylight.glb)
- [SeaSoffit.glb](SeaSoffit.glb)
- [SeaBeam.glb](SeaBeam.glb)

[전시실 배치](../../../../Assets/_Project/Code/World/Building/MuseumCampus.cs)를 참고해 Blender 5.2.3의 Python으로 형상과 재질을 직접 만들었다. 외부 모델과 텍스처 사용 없음.
GLB를 Blender에서 다시 열고 Cycles로 캡처했다. 시안 단계로 Unity 임포트, 충돌 확인, 빌드와 자동 완주는 안 함.
