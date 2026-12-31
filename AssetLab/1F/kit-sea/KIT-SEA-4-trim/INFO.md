# KIT-SEA-4 실내 문틀과 모서리 기둥

유성원 · 1층 10~13번 바다와 항해 공용 · [모델 렌더](Preview.png)

SeaPortal은 문형 벽과 같은 바닥 중심에 겹쳐 놓는 방 안쪽 문틀이다. 개구부는 폭 4.6m, 높이 4.38m이며 GLB의 -Z가 실내를 향한다. 높이 7.4m인 SeaPillar는 바닥 중심을 방 모서리에서 양쪽으로 0.42m 안에 둔다. 대회랑 쪽 외부 문틀은 00-M05 담당이다.

- [SeaPortal.glb](SeaPortal.glb)
- [SeaPillar.glb](SeaPillar.glb)

[전시실 배치](../../../../Assets/_Project/Code/World/Building/MuseumCampus.cs)를 참고해 Blender 5.2.3의 Python으로 형상과 재질을 직접 만들었다. 외부 모델과 텍스처 사용 없음.
GLB를 Blender에서 다시 열고 Cycles로 캡처했다. 시안 단계로 Unity 임포트, 충돌 확인, 빌드와 자동 완주는 안 함.
