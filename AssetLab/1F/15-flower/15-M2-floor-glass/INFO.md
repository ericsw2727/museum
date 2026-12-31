# 15-M2 바닥과 천장 포인트: 꽃잎 바닥 문양, 온실 유리 천장

설호현, `art/b-15-flower`, 1층 맵, 배경

바닥용과 천장용을 분리했다. 공용 세트 위에 배치한다. 천장 무늬는 아래로 향하게 두고 매다는 조명은 고정부를 천장에 맞춘다.

[모델 렌더](Preview.png) 순서로 정리했다. 단위는 m이며 위는 +Y, 앞은 -Z다.

| GLB | 삼각형 | 폭 × 높이 × 깊이 |
|---|---:|---|
| [GardenSkylight.glb](GardenSkylight.glb) | 420 | 3.037 × 0.543 × 4.000 |
| [PetalInlay.glb](PetalInlay.glb) | 264 | 2.884 × 0.093 × 2.884 |

## 제작 및 확인

- [전시실 명세](../../../../Docs/Design/16-galleries.md)와 [MuseumPlan.cs](../../../../Assets/_Project/Code/World/Building/MuseumPlan.cs)를 참고했다. 설호현 담당 시안으로 Codex와 Python, NumPy를 사용해 직접 형상을 만들고 단색 재질 하나에 정점 색을 입혔다. 외부 모델과 텍스처는 쓰지 않았다.
- GLB를 다시 읽어 .NET 렌더러로 캡처했다. Unity 임포트, 빌드, 자동 완주, 게임 적용 검사는 시안 단계라 안 함.
- 다음 작업은 팀원 검토 후 게임용 크기, 재질과 배치를 확정하는 것이다.
