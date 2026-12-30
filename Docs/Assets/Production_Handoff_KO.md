# 유물, 맵, 배경 제작 인수인계

지금은 **1층 에셋 시안만** 만든다. 월영금관과 월해향로 시안의 제작법을 기준으로 한다. [에셋 규격](../Design/22-assets.md), [전시실 명세](../Design/16-galleries.md), [전시실 좌표](../../Assets/_Project/Code/World/Building/MuseumPlan.cs), [출처 기록](SOURCES.csv)을 함께 본다.

## 1층 전체 분담

| 담당 | 유물 구역 | 맵, 배경 | 유물 | 맵, 배경 수 | 합계 | 진행표 |
|---|---|---|---:|---:|---:|---|
| A 성원 | 01 복원실, 10~13 바다와 항해 | 01, 10~13, 00 로비와 대회랑과 계단, 바다 관 세트 | 37 | 32 | 69 | [성원](Progress/A_성원.md) |
| B 호현 | 02~05 전통 건축, 14~15 자연사 | 02~05, 14~15, 전통 건축 관 세트, 자연사 관 세트, 의자와 화분 | 48 | 30 | 78 | [호현](Progress/B_호현.md) |
| C 유민 | 06~09 우리 음악, 16~17 자연사 | 06~09, 16~17, 우리 음악 관 세트, 진열장과 받침과 조명, 청소 대상 | 48 | 27 | 75 | [유민](Progress/C_유민.md) |
| 합계 | 01~17 | 00~17 | 133 | 89 | 222 | |

만들 것의 전체 목록은 개인 진행표에 있다. 유물 번호 `10-R0`은 10번 방의 0번 슬롯이고, 게임의 유물 ID는 `방 번호 × 8 + 슬롯`이다. `M`은 맵과 배경이다. 방별 배경 주제는 제안이므로 담당자가 바꿀 수 있다. 바꾸면 진행표의 `만들 것`도 고친다.

이번 범위에서 뺀 것은 18~33번 방, 2층 회랑, 2층 다리다. 1층에서 올려다보이는 대회랑 천창과 1층에서 시작하는 계단은 포함한다.

### 겹치기 쉬운 곳의 담당

| 대상 | 만드는 사람 | 다른 사람이 지킬 것 |
|---|---|---|
| 대회랑 쪽 전시실 문틀, 간판, 깃발 | 성원 (`00-M05`) | 호현과 유민은 방 안쪽만 만든다 |
| 옆방으로 가는 문 | 각 방 담당이 자기 방 쪽 면만 | 05와 10은 호현과 성원, 09와 14는 유민과 호현, 15와 16은 호현과 유민이 만난다. 반대쪽 면은 만들지 않는다 |
| 관의 기본 벽, 바닥, 천장 | 관 세트 담당 | 방 배경은 세트 위에 얹는 그림, 문양, 장식만 만든다 |
| 자연사 관 세트 (`KIT-NAT`) | 호현 | 유민은 16~17번에 그대로 쓴다. 호현은 이 세트를 먼저 끝내고, 유민은 16~17번을 마지막에 한다 |
| 의자, 화분 | 호현 (`COM-B1`, `COM-B2`) | 방 전용 장식으로 다시 만들지 않는다 |
| 진열장, 받침, 고리 조명, 바닥 잔해, 유리 얼룩 | 유민 (`COM-C1`~`COM-C4`) | 유물 모델에 받침이나 유리를 붙이지 않는다 |
| 유물과 닮은 장식 | 유물 담당 | 배경 소품으로 같은 물건을 만들지 않는다. 예를 들어 11번 방 닻은 유물로만 만든다 |

목록에 없는 것이 필요하면 만들기 전에 자기 진행표에 줄을 추가하고 팀에 알린다. 다른 사람 담당의 에셋을 고쳐야 하면 직접 고치지 않고 그 사람에게 요청한다.

### 맵과 배경의 크기

| 대상 | 기준 |
|---|---|
| 전시실 | 24 × 16m, 천장 약 7.4m |
| 전시실 문 | 대회랑 쪽과 옆방 쪽 모두 너비 4.6m, 높이 4.38m |
| 01 복원실 | 14 × 13m, 높이 5.6m |
| 북쪽 로비 | 18 × 16m, 높이 15.4m |
| 대회랑 | 18 × 128m, 높이 15.4m. 16m 길이 한 칸을 만들어 여덟 번 반복 |
| 계단 | 1층에서 2층 바닥까지 높이 7.8m. 북쪽 너비 3.8m |

- 문이 있는 자리와 [전시물 좌표](../Design/16-galleries.md#위치-계산)를 막지 않는다.
- 벽, 바닥, 천장은 이어 붙여도 틈이 없게 만든다. 반복하는 그림은 가로와 세로가 이어지게 한다.
- 간판, 현판, 안내판은 글자 없이 만든다. 글자는 게임에서 넣는다. 실제 박물관 이름과 로고도 넣지 않는다.

## 파일을 올리는 곳

작업 중 파일은 `Builds/AssetLab/`에 둔다. 이 폴더는 Git에 올라가지 않는다. 다른 사람이 볼 수 있는 결과물은 저장소 루트의 `AssetLab/1F/<구역>/<번호>-<영문 이름>/`에 복사해서 올린다.

```text
AssetLab/1F/10-whale/10-R0-humpback/
  Humpback.glb
  Humpback.fbx
  HumpbackNormal.png
  Preview.png
  INFO.md
```

- `<구역>`은 진행표의 브랜치 이름에서 `art/a-`, `art/b-`, `art/c-`를 뺀 이름이다. 맵과 배경도 `AssetLab/1F/10-whale/10-M1-backdrop/`처럼 같은 구역 안에 둔다.
- 배경 그림만 있는 항목은 PNG와 `INFO.md`만 올린다. 유물과 모델은 GLB, 캡처, `INFO.md`를 반드시 올린다.
- 모델과 그림은 Git LFS로 올라간다. PC마다 처음 한 번 `git lfs install`을 실행한다. 저장 용량을 아끼기 위해 중간 버전과 렌더 연습본은 올리지 않는다.
- `AssetLab/`은 Unity가 읽지 않는 폴더라서 `.meta`가 필요 없다. 시안 단계에서는 `Assets/`, 씬, 코드, `SOURCES.csv`, `CURRENT.md`를 수정하지 않는다. 게임에 넣는 일은 [공용 카드 규칙](../Design/31-work-order-and-handoff.md)에 따라 나중에 통합 담당 1명이 한다.

## 작업하면서 진행 상황 남기기

구역 하나를 브랜치 하나, Draft PR 하나로 진행한다. 브랜치 이름은 진행표에 적혀 있다. 한 사람이 동시에 여는 브랜치는 하나다. 작업이 2~3일을 넘으면 끝난 것까지 병합하고, 남은 것은 최신 `main`에서 새 브랜치로 이어 간다.

아래는 성원의 10번 방 예시다.

1. 구역을 시작할 때 브랜치를 만들고, 진행표에서 처음 만들 에셋을 `제작 중`으로 바꿔 올린다.

   ```powershell
   git switch main
   git pull --ff-only
   git switch -c art/a-10-whale
   git add Docs/Assets/Progress/A_성원.md
   git commit -m "[유성원] 10번 방 에셋 제작 시작 상태 추가"
   git push -u origin art/a-10-whale
   gh pr create --draft --title "[유성원] 1F 10 고래와 바다 에셋 추가" --body-file .github/pull_request_template.md
   ```

2. **에셋 하나가 끝날 때마다** 결과물과 진행표를 같이 커밋하고 바로 푸시한다. 끝난 줄은 `검토`, 다음 줄은 `제작 중`으로 바꾼다.

   ```powershell
   git add AssetLab/1F/10-whale/10-R0-humpback Docs/Assets/Progress/A_성원.md
   git commit -m "[유성원] 10-R0 혹등고래 시안 추가"
   git push
   ```

3. 하루 작업을 마칠 때 끝나지 않은 것이 있으면 진행표 메모에 어디까지 했는지 적고 푸시한다. PR에는 새 캡처를 댓글로 올린다.
4. 구역이 끝나면 Draft를 해제하고 다른 팀원 1명이 확인한다. 확인받은 줄을 `완료`로 바꾸고 Squash Merge한다. 병합한 브랜치는 [브랜치 정리 규칙](../../AGENTS.md)에 따라 삭제한다.

| 상태 | 뜻 |
|---|---|
| `대기` | 시작하지 않음 |
| `제작 중` | 지금 만드는 중. 한 사람당 한두 개만 |
| `검토` | 결과물을 올렸고 다른 팀원의 확인을 기다림 |
| `완료` | 확인받고 병합 대상이 됨 |

## 다른 사람의 진행 상황 보기

GitHub에서는 [열린 PR 목록](https://github.com/ericsw2727/museum/pulls)에서 `1F`로 시작하는 작업을 연다. `Commits`에는 끝난 에셋이, `Files changed`에는 최신 진행표와 캡처가 있다. `main`의 진행표에는 병합된 내용만 보인다.

PowerShell에서는 아래 명령으로 브랜치별 최근 커밋과 진행표를 본다.

```powershell
git fetch origin --prune
git for-each-ref --sort=-committerdate --format='%(committerdate:short) %(refname:short) %(subject)' refs/remotes/origin/art
git show origin/art/a-10-whale:Docs/Assets/Progress/A_성원.md
```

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
3. **형상·재질 합격.** 윤곽선, 구멍, 튀어나온 장식은 실제 모델로 만들고 망치 자국, 긁힘, 얕은 문양은 노멀맵으로 만든다. 정면·측면·뒷면에서 빈 면, 뒤집힌 노멀, 심한 UV 이음새가 없는지 본다. 중립 조명에서 금속과 비금속이 구별되고 노멀맵이 어디에 적용됐는지 확인한다.
4. **본편 적용 전 합격.** 지금 시안 단계에서는 건너뛴다. 게임에 넣을 때 Blender 1m 기준으로 내보내고, Unity에서 +Y 위, -Z 앞, 바닥 중심 기준점과 전시대 크기를 확인한다. 금관·향로 시안은 각각 247,636 / 181,052 삼각형이므로 [게임용 제안치](../Design/22-assets.md) 대형 20,000 / 소형 4,000 이하의 게임용 모델을 따로 만든다. 삼각형이 많을수록 게임이 그릴 양이 늘기 때문이다. 시안 원본은 보관한다. 플레이용 충돌체, 조각별 ID·가이드 위치, 조립 후 실루엣과 보상 1회 지급을 확인한다. 렌더 캡처나 시연 GLB만 납품하는 시안은 이 항목을 미실행으로 적는다.
5. **Git 합격.** 출처, 생성 입력, 도구, 적용 재질, 삼각형 수, 테스트한 씬을 기록하고 PNG 원본을 확인한다. Unity `.meta`는 게임에 넣을 때만 확인한다. 플레이어 빌드와 Library는 커밋하지 않는다. 대형 파일은 저장소 [LFS 설정](../../.gitattributes)을 따른다. `pwsh -NoProfile -File .github/workflows/Check.ps1`, `pwsh -NoProfile -File .github/workflows/TestChecks.ps1`, `git diff --check`를 실행한다. 본편에 임포트한 PR은 [Unity 빌드 및 자동 완주](../Handoff/32-2-ci.md)도 실행한다. 각 검사의 실제 결과를 PR에 적는다.

에셋 폴더의 `INFO.md`에 남길 최소 정보는 `번호와 이름, 담당자, 브랜치, 모델과 맵 경로, 캡처, 삼각형 수, 출처와 생성 입력, 검사 결과, 다음 작업`이다. 예를 들어 `01-R2 신라 금관(월영금관), 성원, art/a-01-workshop, Crown.fbx와 BronzeNormal.png, Starfall.png, 247636, 시안 렌더 확인, 게임용 모델 제작 대기`로 기록한다.
