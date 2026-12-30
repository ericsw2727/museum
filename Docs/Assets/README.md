# 그림, 소리, 폰트 출처

[유물, 맵, 배경 제작 인수인계](Production_Handoff_KO.md)에서 1층 분담, 진행 확인 방법, 금관 재현 명령과 게임 적용 검사를 확인할 수 있다. 개인별 진행표는 [성원](Progress/A_성원.md), [호현](Progress/B_호현.md), [유민](Progress/C_유민.md)에 있다.

[출처 목록](SOURCES.csv)은 [22장 5절](../Design/22-assets.md#5-출처-기록)에 따라 저장소 루트 기준 경로 하나에 한 줄을 쓴다. `6fd1ebe`에서 그림 58개, 효과음 25개, 폰트 2개를 확인했고, 이후 월영금관과 월해향로의 그림 3개를 추가했다.

| 경로 | 그림 | 소리 | 폰트 | 합계 |
|---|---:|---:|---:|---:|
| `Assets/` 게임 | 22 | 25 | 1 | 48 |
| `Docs/Screenshots/` 게임 화면 | 18 | 0 | 0 | 18 |
| `Tools/DesignPdf/` 기획서 제작 | 21 | 0 | 1 | 22 |
| 합계 | 61 | 25 | 2 | 88 |

게임에 포함되는 파일은 `경로`가 `Assets/`로 시작하는 행으로 좁혀 본다. 게임 실행 중 코드로 만드는 컷신 음악과 운영체제에서 불러오는 글꼴은 저장소에 별도 파일이 없다.

## 기록을 읽는 법

- **만든 사람**에 `(등록)`이 있으면 해당 버전을 저장소에 올린 팀원이다. 원작자 명시가 없는 파일에는 커밋과 [PR #5](https://github.com/ericsw2727/museum/pull/5), [PR #6](https://github.com/ericsw2727/museum/pull/6)의 기록을 썼다.
- **날짜**는 PNG에 생성 기록이 있으면 `c2pa.created`의 UTC 날짜, 그 외에는 기준 커밋에서 해당 파일을 마지막으로 변경한 Git 작성일이다. **날짜 기준** 열에 구분과 커밋을 남겼다.
- **근거**는 제작 기록, 생성 코드, 라이선스 또는 원본 파일로 이어진다. Unity 버전은 [프로젝트 설정](../../ProjectSettings/ProjectVersion.txt) 기준이다.

## 제작 근거와 사용 조건

| 대상 | 확인한 근거 |
|---|---|
| 생성형 AI 원화 11개 | [전시실 그림 5개](../../Tools/TexturePrompts.md), [장비 수첩 5개](../../Tools/FieldKitPrompts.md), [고래 메달 1개](../../Tools/TidePrompts.md)의 제작 기록과 PNG의 `ChatGPT`, `gpt-image` 표기가 일치한다. 세부 모델 버전과 생성 당시 계정의 약관 증빙은 저장소에 없다. |
| 월해향로 유약 그림 1개 | [ImageGen 명령문](../../Tools/RelicPrompts.md)으로 만들었다. 생성 당시 계정의 약관 증빙은 저장소에 없다. |
| 금관과 향로 노멀맵 2개 | [Bake.py](../../Tools/AssetExamples/Crown/Bake.py)가 Blender에서 굽는다. 게임용 조각은 [GamePieces.py](../../Tools/AssetExamples/GamePieces.py)가 나눈다. |
| HUD 아이콘 8개와 기본 효과음 13개 | [MuseumIcons](../../Assets/_Project/Code/UI/MuseumIcons.cs)와 [GalleryAudio](../../Assets/_Project/Code/Gameplay/Audio/GalleryAudio.cs)가 만들고 [MuseumAssetBake](../../Assets/_Project/Code/Editor/MuseumAssetBake.cs)가 PNG와 WAV로 저장한다. |
| 고래와 바다 효과음 12개 | [TideFoley.py](../../Tools/TideFoley.py)에서 녹음이나 외부 샘플 없이 합성한다. 두 효과음 폴더 모두 24 kHz, 16비트 모노 PCM이다. |
| 주아체 2개 | [배포 정보](../Type/Jua-METADATA.pb)에 원본 저장소와 커밋이 있다. 두 TTF는 같은 Jua Regular 1.001이다. [배포본](../../Assets/StreamingAssets/ThirdParty/Jua-OFL.txt), [문서](../Type/Jua-OFL.txt), [PDF 도구](../../Tools/DesignPdf/fonts/Jua-OFL.txt)의 SIL OFL 1.1 사본도 동일하다. |
| 화면과 기획서 그림 | [GalleryChecks.Photo](../../Assets/_Project/Code/Tests/GalleryChecks.cs)의 캡처 이름과 대조했다. 기획서용 JPG와 JPEG는 해당 화면에, PNG는 [장비 및 신입 시트의 영역](../../Assets/_Project/Code/UI/UpgradeStamps.cs)에 연결했다. |

출시 전에는 원화 11개와 유약 그림 1개의 생성 당시 사용 조건을 제작 계정에서 확인하고 증빙을 남긴다. 목록에 등록했다는 사실만으로 배포 권리를 확인할 수는 없다.

## 누락과 중복 확인

저장소 루트에서 PowerShell로 실행한다. 새 그림, 소리, 폰트 형식을 도입할 때는 확장자도 추가한다. `AssetLab/`의 시안은 폴더마다 `INFO.md`에 출처를 적으므로 제외한다. 게임에 넣을 때 이 목록에 옮긴다.

```powershell
$rows = Import-Csv -LiteralPath Docs/Assets/SOURCES.csv -Encoding utf8
$files = git ls-files -- ':!AssetLab' | Where-Object { $_ -match '\.(png|jpe?g|bmp|gif|webp|psd|tga|tiff?|exr|dds|svg|wav|aiff?|flac|ogg|mp3|m4a|ttf|otf|ttc|woff2?)$' }
if ($LASTEXITCODE -ne 0) { throw 'Git 파일 목록을 읽지 못했습니다.' }
if (Compare-Object -CaseSensitive $files $rows.경로) { throw '파일과 CSV의 경로가 다릅니다.' }
if ($rows | Group-Object 경로 | Where-Object Count -gt 1) { throw '경로가 중복됩니다.' }
foreach ($row in $rows) {
    if (!(Test-Path -LiteralPath $row.근거 -PathType Leaf)) { throw "근거 파일 누락 $($row.근거)" }
}
"출처 목록 $($rows.Count)개 일치"
```
