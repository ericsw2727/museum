# KIT-SEA-5 반복 벽 장식 3종

유성원 · 1층 10~13번 바다와 항해 공용 · [모델 렌더](Preview.png)

왼쪽부터 파도, 북극성, 물보라 장식이다. 남색 전시판은 미리보기 배경이다. GLB의 -Z 방향이 실내를 향하도록 벽 패널 표면에 놓는다. [공용 세트 조립 예시](Room.png)는 24×16m 방에 벽, 문틀, 기둥, 바닥, 천장과 장식을 조립한 Blender 렌더다. 문틀 너머 회색 부분은 렌더 배경이다.

- [SeaSurf.glb](SeaSurf.glb)
- [SeaPolaris.glb](SeaPolaris.glb)
- [SeaSpray.glb](SeaSpray.glb)

[전시실 배치](../../../../Assets/_Project/Code/World/Building/MuseumCampus.cs)를 참고해 Blender 5.2.3의 Python으로 형상과 재질을 직접 만들었다. 외부 모델과 텍스처 사용 없음.
GLB를 Blender에서 다시 열고 Cycles로 캡처했다. 시안 단계로 Unity 임포트, 충돌 확인, 빌드와 자동 완주는 안 함.
