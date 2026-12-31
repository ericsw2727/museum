# 12-M3 심해 바위와 탐사 기지 배관 및 창틀

유성원 · 1층 심해 탐사 · [시안](Preview.png)

심해 바위 위의 발광 군락, 압력계와 밸브가 달린 세 갈래 배관, 이중 테두리 관측창을 별도 모형으로 만들었다. Ridge와 Pipework는 바닥이 기준이며 Viewport는 창 가운데가 원점이다. 관측창과 배관의 GLB 정면은 -Z다. 바위는 서쪽 벽 양 끝에, 배관과 창은 옆방 문을 피해 남북 벽에 붙인다.

- [Ridge.glb](Ridge.glb)
- [Pipework.glb](Pipework.glb)
- [Viewport.glb](Viewport.glb)

Blender 5.2.3의 Python으로 조형과 재질을 직접 제작했다. GLB를 다시 열고 Cycles로 렌더링했다. 외부 모델과 텍스처 사용 없음.
시안 단계라 Unity 임포트, 충돌 검사, 빌드와 자동 완주는 안 함.
