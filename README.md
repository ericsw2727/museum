# 관장님, 내일 오픈인데요

**상설 전시관**은 국립중앙박물관에서 영감을 얻은 가상의 박물관입니다. 01 유물 복원실과 두 층에 걸친 테마 전시실 32개에서 깨진 전시물 261점을 복원하고, 로비와 대회랑을 포함해 211곳을 청소합니다. 지금 버전은 싱글플레이입니다. 박스 반장은 장난에 반응하는 NPC입니다.

![문이 열리고 나타난 박물관 본관](Docs/Screenshots/Film-112.png)

## 실행

- 저장소를 복제한 뒤 Unity Hub에서 프로젝트 루트 폴더를 여세요.
- Unity 6000.6.3f1에서는 `Assets/Scenes/Exhibition.unity`를 열고 Play를 누르세요. 방과 카메라는 시작할 때 생성됩니다. 커서가 보이면 Game 창을 클릭하세요.
- Windows 실행 파일은 Unity 메뉴에서 **Museum → Build Windows Prototype**으로 만드세요. 빌드 후 `Builds/Windows/MuseumRestoration.exe`를 실행하세요. 다른 PC로 옮길 때는 Windows 폴더 전체가 필요합니다.
- Built-in 렌더 파이프라인, 기존 입력 방식, Windows 맑은 고딕을 사용합니다.

## 프롤로그 〈신입의 첫날〉

[빗자루 사고](Docs/Screenshots/Spill-191.png) · [조립 연습](Docs/Screenshots/First-Guide.png) · [후문이 열리는 순간](Docs/Screenshots/Film-112.png)

복원실에서 민트색 모자를 쓴 신입으로 첫 근무를 시작합니다. 교육 중에는 뒤쪽 문이 잠겨 있습니다.

1. **쓸기**　바닥 잔해에 조준점을 올리고 빗자루로 좌클릭을 유지하세요. 마지막 한 번을 쓸다가 빗자루가 청화백자를 툭 칩니다.
2. **조립**　바닥에 떨어진 다섯 조각을 E로 하나씩 집고 청화백자 진열장 앞에 가져가세요. 모양이 맞는 자리가 민트색으로 보일 때 E를 누르세요. 순서는 자유입니다.
3. **닦기**　2로 걸레를 꺼내서 왼쪽 청자 주전자 진열장의 손자국에 좌클릭을 유지하세요.

## 제1화 〈마지막 한 컷〉

후문이 양옆으로 열리고 박스 반장이 본관을 맡기려는 순간, 박물관 전체가 흔들리기 시작합니다. 1층 고래 전시실과 2층 달 탐사 전시실의 전시물까지 무너집니다. 신입이 고친 백자는 멀쩡합니다.

[지진](Docs/Screenshots/Film-697.png) · [지진 뒤 본관](Docs/Screenshots/Start.png) · [전시실 내부](Docs/Screenshots/Room-10.png)

두 장면 모두 게임 안에서 실시간으로 연출합니다. Space 또는 Esc로 현재 재생 중인 장면을 건너뛸 수 있습니다. 교육에서 청소한 두 곳과 백자 한 점, 110코인은 지진 뒤에도 유지됩니다. 본관에서는 강화와 안내도가 열립니다.

## 길 찾기

[안내도](Docs/Screenshots/00-Map.png) · [북쪽 로비](Docs/Screenshots/00-Lobby.png) · [01 입구](Docs/Screenshots/00-North.png)

지진 뒤 1층 북쪽 로비에서 대회랑을 바라보게 됩니다. 뒤돌면 01 유물 복원실로 다시 갈 수 있습니다. 양옆의 계단을 오르면 중간에서 방향을 바꿔 2층으로 올라갑니다. 대회랑 남쪽 끝에도 계단이 있습니다. 2층에서는 북쪽, 중앙, 남쪽의 연결 다리를 건너 동관과 서관 사이를 오갈 수 있습니다.

M 키를 누르고 있으면 두 층의 안내도와 방마다 마친 청소 및 조립 수를 볼 수 있습니다. 현재 방이 노랗게 표시됩니다. 각 층에는 24m × 16m 크기의 테마 전시실이 16개씩 있고, 각 방에는 대형 전시물 2점과 작은 전시물 6점이 있습니다. 방 사이 문을 통해 같은 쪽의 다른 전시실로 곧장 이동할 수 있습니다.

| 위치 | 서관 | 동관 |
|---|---|---|
| 1층 북쪽 | 02–05 전통 건축 | 06–09 우리 음악 |
| 1층 남쪽 | 10–13 바다와 항해 | 14–17 자연사 |
| 2층 북쪽 | 18–21 우주 과학 | 22–25 기계와 발명 |
| 2층 남쪽 | 26–29 광물과 보석 | 30–33 현대 미술 |

01에는 청화백자를 제외한 4점의 조각 16개가 흩어져 있습니다. 02–33에는 방마다 대형 2점이 각각 4개, 소형 6점이 각각 3개로 깨져 총 26개씩 흩어져 있습니다. 어느 방부터 복원해도 됩니다. 다른 방에 내려놓거나 던진 조각은 T 키로 회수합니다.

## 복원 요령

1. 가까이 가서 화면 가운데 조준점을 바닥 조각에 올리면 [유물 이름](Docs/Screenshots/Name-01.png)이 뜹니다. E로 집으세요. 첫 교육 뒤에는 본관의 조각 배치가 판마다 달라집니다. 01의 중앙 진열장에는 세 유물이 있습니다. 흰 바탕에 푸른 매화와 새가 그려진 청화백자는 왼쪽, 학이 그려진 운학문 청자는 가운데, 금빛 관테와 옥 장식은 오른쪽 진열장으로 가져갑니다.
2. 진열장 정면 2.5m 안으로 다가가면 깨진 모양과 같은 입체 가이드가 보입니다. 손에 든 조각은 옆으로 물러납니다. 빈자리 위로 조준점을 움직이고 [민트색으로 바뀌면](Docs/Screenshots/Match-18.png) E를 누르세요. 주황색은 모양이나 유물 종류가 다른 자리입니다. 조각은 어떤 순서로든 끼울 수 있습니다.
3. 박물관 전체의 **853개 조각을 전시물 261점으로 복원**하고 **211곳을 청소**하면 재개관합니다. 복원실에 7곳, 대회랑에 12곳, 테마 전시실 32개에 바닥 잔해 4곳과 유리 얼룩 2곳씩 있습니다. 교육이 끝난 뒤에는 남은 848개 조각과 209곳 청소를 원하는 순서로 진행하세요.

| 동작 | 키 |
|---|---|
| 오프닝 건너뛰기 | Space 또는 Esc |
| 이동과 시점 | WASD와 마우스 |
| 현재 위치와 전시실 안내도 | M 누르고 있기 |
| 청소 | 1 빗자루, 2 걸레, 좌클릭 유지 |
| 집기, 빈자리에 끼우기, 반장 찌르기 | E |
| 조각 내려놓기, 던지기 | Q, 우클릭 |
| 놓거나 던진 조각을 이번 판의 바닥 위치로 회수 | T |
| 확정 강화, 확률 강화 | F, G |
| 안내 전환, 커서 해제, 처음부터 다시 섞기 | H, Esc, R |

조각을 맞추면 10코인, 유물 하나를 완성하면 30코인을 추가로 받습니다. 청소 보상은 한 곳당 15코인입니다. 강화 한 번에 30코인이 들고 F는 1단계 확정, G는 50% 확률로 3단계 또는 실패입니다. 한 단계마다 기본 청소 속도의 35%가 더해지며 첫 강화부터 같은 방의 가까운 같은 종류 오염도 함께 치웁니다. 범위는 6단계까지 늘어납니다. 이동 속도는 24단계까지, 도구가 닿는 거리는 9단계까지 늘어납니다. **현재 저장 기능은 없습니다.** R로 다시 시작하거나 게임을 종료하면 코인과 진행도가 초기화됩니다.

## 에셋과 코드

| 위치 | 내용 |
|---|---|
| `Assets/_Project/Code/Gameplay/Flow/FirstShift.cs`, `Gameplay/Cinematics/RookieAccident.cs`, `World/Building/WorkshopDoor.cs`, `UI/LessonHud.cs` | 교육 진행, 빗자루 사고, 후문과 작업 안내 |
| `Assets/_Project/Code/Gameplay/Cinematics/MuseumOpening.cs`, `MuseumComic.cs`, `ComicForeman.cs`, `OpeningScore.cs` | 오프닝 카메라, 기념사진, 박스 반장 표정, 대사와 음악 |
| `Assets/_Project/Code/World/Exhibits/FractureCut.cs`, `World/Building/MuseumShards.cs` | 전시물 메시 절단, 파단면과 조각 배치 |
| `Assets/_Project/Code/World/Building/MuseumPlan.cs`, `UI/CampusMap.cs` | 방 번호, 배치, 현재 위치와 안내도 |
| `Assets/_Project/Code/World/Building/MuseumCampus.cs`, `MuseumNave.cs`, `MuseumWalls.cs` | 대회랑, 로비, 통로와 전시실 구조 |
| `Assets/_Project/Code/World/Building/HallMesh.cs`, `Assets/Resources/GrandHall.shader` | 방 단위 메시와 재질 |
| `Assets/_Project/Code/World/Exhibits/HeritageHalls.cs`, `NatureHalls.cs`, `ScienceHalls.cs`, `ArtHalls.cs` | 기본 전시 조형물 48개 |
| `Assets/_Project/Code/World/Exhibits/*Collection.cs` | 테마별 대형 64점과 소형 192점 구성 및 명칭 |
| `Assets/_Project/Code/World/Building/MuseumStairs.cs` | 계단, 난간, 2층 연결 다리 |
| `Assets/Resources/Puzzles` | PlumJar, CraneVase, SillaCrown 프리팹과 조각 메시 15개, 소재 19개. 자식의 로컬 좌표가 조립 위치입니다. |
| `Assets/Resources/Art` | [생성 기록](Tools/TexturePrompts.md)에 있는 청화백자 문양, 운학문, 벽화, 정원, 골판지 |
| `Assets/Resources/Collection` | 박스 반장, 장갑, 빗자루, 걸레, 양 끝의 전시 유물. 기존 3단 청자도 이전 버전 호환용으로 보관합니다. |
| `Assets/Resources/Stamps`, `Foley` | HUD 아이콘 8개와 24 kHz 모노 효과음 13개 |
| `Assets/_Project/Code/World/Exhibits/FracturedVessels.cs`, `GoldenCrown.cs` | 두 종류의 도자기 파단면과 금관 장식 생성 |
| `Assets/_Project/Code/Gameplay/Puzzle/PuzzleCase.cs`, `RelicPiece.cs` | 근접 가이드, 조각 판정, 운반과 회수. 레이어 29는 가이드 판정, 30은 장갑과 들고 있는 조각입니다. |
| `Assets/_Project/Code/World/Building/MuseumRoom.cs`, `FieldKit.cs` | 방 배치, 섞기, 청소 카트, 포장 상자와 안전 고깔 |
| `Assets/_Project/Code/App/MuseumGame.cs`, `UI/MuseumHud.cs` | 조작, 보상과 강화 수치, 화면 안내 |

**Museum → Create missing gallery assets**로 누락된 프리팹을 만들 수 있습니다. 기존 프리팹은 덮어쓰지 않습니다. **Museum → Build Windows Prototype**으로 실행 파일을 다시 빌드할 수 있습니다.

## 검사

`Tools/BuildGallery.ps1`은 에디터가 열려 있을 때 복사본으로 빌드합니다. 닫혀 있을 때는 `-InPlace`로 원본 프로젝트에서 에셋 제작과 빌드를 진행할 수 있습니다. `Tools/TestGallery.ps1`은 고정된 섞기 순서로 Windows 실행 파일을 구동하고 조준, 오답 거절, 교육 단계와 후문 충돌, 오프닝, 조각 이름 표시, 853개 조각 결합, 강화, 청소와 재개관을 검사합니다. 건물 동선 검사는 플레이어의 CharacterController를 움직여 두 층의 전시실과 통로, 계단, 연결 다리를 지납니다. 전시물 촬영과 퍼즐 검사에서는 카메라를 정해진 위치에 놓고 게임 내부 동작을 호출합니다. 실행 결과 화면은 `Builds/Screenshots/Opening`에 저장됩니다. [대표 화면 모음](Docs/Screenshots)에서 일부 장면을 볼 수 있습니다.

40초 미리보기 영상을 만들 때는 Windows 실행 파일에 `-museumFilm`을 붙여 실행합니다. 종료 후 프로젝트 루트에서 Blender 5.2를 `--background --factory-startup --python Tools/EncodeOpening.py` 옵션으로 실행하면 `Builds/FirstShiftFrames`의 960프레임과 오디오를 합쳐 `Builds/Museum-FirstShift.mp4`를 만듭니다. 게임 실행에는 Blender나 별도 영상 파일이 필요하지 않습니다.
