# 유물 제작 인수인계

월영금관과 월해향로 시안의 제작법을 기준으로 한다. [에셋 규격](../Design/22-assets.md), [전시실 목록](../../Assets/_Project/Code/World/Building/MuseumPlan.cs), [출처 기록](SOURCES.csv)을 함께 본다.

## 3인 병렬 작업

실명 배정 전에는 A, B, C를 담당 자리로 쓴다. 첫 배치는 **각 4점, 총 12점**이다. 구역 전체 교체는 첫 배치 승인 뒤 진행한다. 유물명은 창작 시안이며 본편에서 교체할 전시대와 유물 ID는 PR에 적는다.

| 담당 | 전담 구역 | 첫 배치 | 작업 브랜치 예시 |
|---|---|---|---|
| A | 01 복원실, 02~05 건축, 10~13 바다, 28~29 금속·빙하 | 01 월영금관, 02 단청 기와 모형, 10 월해향로, 28 은제 잔 | `art/a-02-roof-tile` |
| B | 06~09 음악·놀이, 14~17 자연사, 22~24 교통·시계 | 06 장구, 07 청동 종, 16 암모나이트 화석, 22 증기기관차 모형 | `art/b-06-janggu` |
| C | 18~21 천문, 25~27 로봇·광물, 30~33 미술 | 21 혼천의, 25 태엽 로봇, 26 자수정 원석, 31 균형 모빌 | `art/c-21-armillary` |

00 중앙 대회랑은 공용으로 남긴다. 이 분담은 **개별 에셋 초안 제작**에 적용한다. [공용 카드 인계 규칙](../Design/31-work-order-and-handoff.md)에 따라 씬, 공용 카탈로그, 배치 코드, 기존 유물 ID 변경은 통합 담당 1명이 순서대로 병합한다.

1. 각자 최신 `main`에서 별도 브랜치 또는 별도 워크트리를 열고, `Builds/AssetLab/<room>-<slug>/`에서 제작한다. 동시에 같은 Unity 프로젝트 복사본을 열지 않는다.
2. 방 번호와 유물명으로 고유 폴더를 만든다. 본편 적용 PR에는 해당 유물 폴더와 Unity에서 만든 `.meta`를 같이 올린다. 에셋 GUID가 다른 유물과 겹치면 임포트하기 전에 수정한다.
3. 방별 첫 시안을 먼저 검토한다. 실루엣, 색, 전시대 크기, 실제 카메라 거리에서 읽히는지 합의한 뒤 동일 계열을 배치 제작한다.
4. PR은 유물 한 점 단위로 연다. 캡처, 경로, 재질과 텍스처 출처는 PR에 적고 `SOURCES.csv` 및 공용 배치 변경은 통합 담당이 차례로 반영한다. 현재 카드 상태는 공용 `CURRENT.md`에 그대로 둔다.

## 금관 예제로 빠르게 재현

Windows PowerShell에서 저장소 루트 기준으로 실행한다. `$blender`만 설치 경로에 맞춘다. 각 명령의 종료 코드가 0인지 확인한다. `Studio.py`는 시간이 더 걸리는 고해상도 렌더용이다. 작업 중에는 `Crown.glb`를 열어 모델부터 판단한다.

```powershell
$blender = 'C:\Program Files\Blender Foundation\Blender 5.2\blender.exe'
$assetLab = 'Builds/AssetLab/01-starfall'
New-Item -ItemType Directory -Force -Path $assetLab | Out-Null
Copy-Item -Path 'Tools/AssetExamples/Crown/*.py' -Destination $assetLab
foreach ($step in 'Bake.py', 'Crown.py', 'Studio.py') {
    & $blender -b --factory-startup -t 8 --python-exit-code 1 -P "$assetLab/$step"
    if ($LASTEXITCODE -ne 0) { throw "Blender failed: $step" }
}
```

- [Bake.py](../../Tools/AssetExamples/Crown/Bake.py)는 Blender 내장 NumPy와 Cycles로 고해상도 표면을 평면에 베이크한다. 청동 망치 자국 1024²와 백자 겹물결 2048²의 탄젠트 공간 +Y 노멀맵을 출력한다. 금관에는 청동 패턴만 쓴다.
- [Crown.py](../../Tools/AssetExamples/Crown/Crown.py)는 관테, 나뭇가지, 곡옥, 연결 고리를 실제 메시로 만든다. `Crown.fbx`, 텍스처가 내장된 `Crown.glb`, `Geometry.blend`가 나온다. FBX/GLB는 첫 실행에서 생성한다. 기존 파일을 유지하면서 다시 내보낼 때는 새 작업 폴더를 쓰거나 해당 작업 폴더에 `EXPORT`를 만든다.
- [Studio.py](../../Tools/AssetExamples/Crown/Studio.py)는 금과 연옥의 색·거칠기를 노이즈로 변화시키고 스튜디오 조명을 배치한다. `Starfall.blend`에 텍스처를 내장하고 `Starfall.png`를 렌더링한다. 검토 컷만 필요한 경우 작업 복사본에서 해상도와 샘플을 낮춘다.
- **향로 적용 예시**는 회전 단면으로 백자 몸통을 만들고, 청동 뚜껑, 손잡이, 고래를 분리해 모델링한다. 백자에 물결 노멀, 청동에 망치 자국 노멀을 연결하고 색과 거칠기 변화로 녹청을 표현한다. 유약 띠에는 ImageGen으로 만든 파도 원화를 UV에 맞춰 적용한다. 프롬프트 예시로 “2:1 무광 베이스컬러 맵, 짙은 청록 유약, 하단에 금빛 파도와 날치 띠, 글자·광원·그림자 없음, 가로로 이어짐”을 쓴다.

## 도구와 재질

| 도구 | 용도 |
|---|---|
| Blender 5.2.3 LTS, bpy, NumPy, Cycles | 메시 생성, UV, 노멀맵 베이크, 조명과 렌더. FBX와 glTF 내보내기는 Blender에서 실행 |
| OpenAI ImageGen | 향로의 색상 원화 제작. 금관 예제는 생성 이미지나 API 키 없이 재현 가능 |
| Blender MCP | 열린 Blender의 선택 모델이나 씬을 확인할 때 선택적으로 사용. 위 명령은 CLI로 실행하므로 MCP 연결이 필요 없다 |
| Unity 6000.6.3f1, Built-in Render Pipeline | FBX 임포트, Standard 재질, 프리팹 배치, 실시간 검증. Windows 회전 뷰어는 별도 Unity 프로젝트에서 빌드 |
| Substance 3D Painter | 두 시안 제작에 사용하지 않았다. Blender 베이크와 절차적 재질을 사용했다 |

Unity에서 Base Color는 sRGB로 읽고, 노멀맵은 `Texture Type = Normal map`으로 임포트한다. 재질 미리보기용 시작값은 금관 금판 Metallic 0.8 / Smoothness 0.63 / Normal Scale 0.25, 향로 백자 0.015 / 0.80 / 0.53, 청동 0.72 / 0.62 / 0.58이다. 연옥은 색 변화를 작게 주고 낮은 거칠기로 마감한다. Blender의 절차적 노드가 FBX를 통해 전달되지는 않으므로 Unity 재질에서 재설정하거나 맵에 베이크한다.

## 빠른 제작과 제출 검사

1. **유물마다 입력을 고정한다.** 방 번호, 이름, 실루엣, 주재질 1~2개, 보조 색 한 개, 크기, 파편 계획을 먼저 적는다. AI에는 문서 전체나 콘솔 전체 로그를 보내지 않는다.
2. **이전 예제를 수정한다.** “06 장구, 기존 금관처럼 Blender 스크립트 재사용, 목재와 가죽, 장식끈 실물 메시, UV와 노멀, FBX·GLB와 정면 캡처. 기존 씬 수정 없이 작업 폴더에 저장. 검사 결과만 요약”처럼 목표와 결과물만 준다. 첫 캡처에서 틀린 부분만 지정해 한 번 더 수정한다.
3. **형상·재질 합격.** 정면·측면·뒷면에서 빈 면, 뒤집힌 노멀, 심한 UV 이음새가 없는지 본다. 중립 조명에서 금속과 비금속이 구별되고 노멀맵이 어디에 적용됐는지 확인한다.
4. **본편 적용 전 합격.** Blender 1m 기준으로 내보내고, Unity에서 +Y 위, -Z 앞, 바닥 중심 기준점과 전시대 크기를 확인한다. 금관·향로 시안은 각각 247,636 / 181,052 삼각형이므로 [게임용 제안치](../Design/22-assets.md) 대형 20,000 / 소형 4,000 이하로 줄인다. 플레이용 충돌체, 조각별 ID·가이드 위치, 조립 후 실루엣과 보상 1회 지급을 확인한다. 렌더 캡처나 시연 GLB만 납품하는 시안은 이 항목을 미실행으로 적는다.
5. **Git 합격.** 출처, 생성 입력, 도구, 적용 재질, 삼각형 수, 테스트한 씬을 기록하고 PNG 원본과 Unity `.meta`를 확인한다. 플레이어 빌드와 Library는 커밋하지 않는다. 대형 파일은 저장소 [LFS 설정](../../.gitattributes)을 따른다. `pwsh -NoProfile -File .github/workflows/Check.ps1`, `pwsh -NoProfile -File .github/workflows/TestChecks.ps1`, `git diff --check`를 실행한다. 본편에 임포트한 PR은 [Unity 빌드 및 자동 완주](../Handoff/32-2-ci.md)도 실행한다. 각 검사의 실제 결과를 PR에 적는다.

인계에 남길 최소 정보는 `방/유물 ID · 담당자 · 브랜치 · 모델과 맵 경로 · 정면 캡처 · 삼각형 수 · 검사 결과 · 다음 작업`이다. 예를 들어 `01 월영금관 · A · art/a-01-starfall · Crown.fbx + BronzeNormal.png · Starfall.png · 247636 · 시안 렌더 확인 · 본편용 메시 최적화 대기`로 기록한다.
