# AssetLab 경량화 목록

`AssetLab/`은 시안 보관 폴더다. Unity가 읽지 않으며, 여기 있는 GLB는 게임에 그대로 넣지 않는다. 게임에 넣을 사람이나 AI 에이전트는 작업 전에 이 목록을 확인한다.

이 목록은 황유민이 맡은 1층 C 구역(06~09, 16, 17번 방과 COM-C2~C4, KIT-MUS)의 모델 92개를 대상으로 한다. 삼각형 수는 GLB에서 직접 센 값이다. 다른 구역은 각 폴더의 `INFO.md`를 본다.

## 요약

| 분류 | 모델 | 기준 초과 | 삼각형 기준 |
|---|---:|---:|---|
| 대형 유물 | 12 | 12 | 20,000 이하 |
| 소형 유물 | 36 | 36 | 4,000 이하 |
| 방 장식 | 27 | 26 | 2,000 이하 |
| 바닥, 천장, 벽 | 17 | 아래 표 참고 | 방 겉 구조 전체를 합쳐 40,000 이하 |

기준은 [에셋 제작 규격](../Docs/Design/22-assets.md#3-제작-규격)의 제안치다. 기준이 바뀌면 그 문서를 따른다.

## 작업 방법

1. 원본 GLB는 덮어쓰지 않는다. 게임용 모델은 따로 만들고, 원본은 노멀맵을 구울 때 고해상도 모델로 쓴다.
2. 배수가 큰 것부터 줄인다. 배수는 현재 삼각형 수를 기준으로 나눈 값이다.
3. 윤곽에 보이는 형상은 남긴다. 털, 깃털, 술, 꼰 줄, 못, 얕은 돋을새김은 노멀맵이나 단순한 면으로 바꾼다.
4. 재질은 유물마다 1개가 기준이다. 아래 모델은 대부분 재질이 여러 개이므로 텍스처를 아틀라스 한 장(최대 1024)으로 합친다.
5. 색과 오목한 곳의 그늘은 정점 색(`COLOR_0`)에 들어 있다. 정점을 줄이기 전에 색상 맵으로 굽거나 정점 색을 보존한다.
6. 위는 +Y, 앞은 -Z, 1 단위는 1m다. 크기와 기준점을 원본과 같게 유지하고 배율 1의 FBX로 내보낸다.
7. 마친 항목은 이 표에서 지우고, 줄인 뒤의 삼각형 수를 해당 폴더의 `INFO.md`에 적는다.

## 대형 유물 12개, 목표 20,000 이하

| 번호 | 이름 | 모델 | 현재 삼각형 | 배수 | 재질 | 용량 (MB) |
|---|---|---|---:|---:|---:|---:|
| 07-R0 | 편종 | [Pyeonjong.glb](1F/07-bell/07-R0-pyeonjong/Pyeonjong.glb) | 577,550 | 28.9 | 9 | 33.9 |
| 17-R1 | 북극곰 | [PolarBear.glb](1F/17-polar/17-R1-polarbear/PolarBear.glb) | 324,002 | 16.2 | 5 | 24.7 |
| 17-R0 | 황제펭귄 | [EmperorPenguin.glb](1F/17-polar/17-R0-emperor/EmperorPenguin.glb) | 185,589 | 9.3 | 6 | 10.2 |
| 07-R1 | 징 | [Jing.glb](1F/07-bell/07-R1-jing/Jing.glb) | 172,312 | 8.6 | 8 | 13.9 |
| 16-R1 | 고대 화석 | [Fossil.glb](1F/16-fossil/16-R1-fossil/Fossil.glb) | 171,778 | 8.6 | 4 | 8.5 |
| 06-R1 | 대북 | [Daebuk.glb](1F/06-drum/06-R1-daebuk/Daebuk.glb) | 158,886 | 7.9 | 7 | 11.9 |
| 08-R1 | 대나무피리 | [Bamboopipe.glb](1F/08-string/08-R1-bamboopipe/Bamboopipe.glb) | 145,756 | 7.3 | 9 | 11.3 |
| 16-R0 | 공룡 골격 | [Dinosaur.glb](1F/16-fossil/16-R0-dinosaur/Dinosaur.glb) | 104,500 | 5.2 | 2 | 5.3 |
| 09-R0 | 방패연 | [Kite.glb](1F/09-play/09-R0-kite/Kite.glb) | 101,110 | 5.1 | 7 | 7.8 |
| 06-R0 | 장구 | [Janggu.glb](1F/06-drum/06-R0-janggu/Janggu.glb) | 96,760 | 4.8 | 9 | 9.6 |
| 09-R1 | 윷놀이 | [Yut.glb](1F/09-play/09-R1-yut/Yut.glb) | 85,108 | 4.3 | 5 | 6.3 |
| 08-R0 | 가야금 | [Gayageum.glb](1F/08-string/08-R0-gayageum/Gayageum.glb) | 72,240 | 3.6 | 7 | 7.0 |

## 소형 유물 36개, 목표 4,000 이하

| 번호 | 이름 | 모델 | 현재 삼각형 | 배수 | 재질 | 용량 (MB) |
|---|---|---|---:|---:|---:|---:|
| 17-R4 | 아기펭귄 | [PenguinChick.glb](1F/17-polar/17-R4-chick/PenguinChick.glb) | 308,279 | 77.1 | 7 | 25.3 |
| 17-R3 | 북극토끼 | [ArcticHare.glb](1F/17-polar/17-R3-hare/ArcticHare.glb) | 261,760 | 65.4 | 7 | 21.6 |
| 07-R7 | 종걸이 | [Jonggeori.glb](1F/07-bell/07-R7-jonggeori/Jonggeori.glb) | 216,046 | 54.0 | 8 | 16.3 |
| 06-R3 | 모둠북 | [Modumbuk.glb](1F/06-drum/06-R3-modumbuk/Modumbuk.glb) | 201,168 | 50.3 | 8 | 14.3 |
| 16-R3 | 공룡알 | [Eggs.glb](1F/16-fossil/16-R3-eggs/Eggs.glb) | 191,268 | 47.8 | 10 | 10.8 |
| 17-R7 | 범고래 | [Orca.glb](1F/17-polar/17-R7-orca/Orca.glb) | 190,468 | 47.6 | 6 | 8.4 |
| 17-R6 | 눈 결정 | [SnowCrystal.glb](1F/17-polar/17-R6-snowflake/SnowCrystal.glb) | 175,104 | 43.8 | 2 | 11.5 |
| 17-R2 | 물범 | [Seal.glb](1F/17-polar/17-R2-seal/Seal.glb) | 169,500 | 42.4 | 8 | 13.1 |
| 17-R5 | 빙산 | [Iceberg.glb](1F/17-polar/17-R5-iceberg/Iceberg.glb) | 127,020 | 31.8 | 5 | 9.3 |
| 07-R2 | 풍경 | [Windchime.glb](1F/07-bell/07-R2-windchime/Windchime.glb) | 122,900 | 30.7 | 10 | 13.4 |
| 16-R7 | 삼엽충 | [Trilobite.glb](1F/16-fossil/16-R7-trilobite/Trilobite.glb) | 109,920 | 27.5 | 4 | 5.8 |
| 16-R6 | 암모나이트 | [Ammonite.glb](1F/16-fossil/16-R6-ammonite/Ammonite.glb) | 101,262 | 25.3 | 5 | 7.1 |
| 09-R3 | 투호 | [Tuho.glb](1F/09-play/09-R3-tuho/Tuho.glb) | 96,988 | 24.2 | 7 | 8.2 |
| 08-R6 | 생황 | [Saenghwang.glb](1F/08-string/08-R6-saenghwang/Saenghwang.glb) | 84,792 | 21.2 | 7 | 6.5 |
| 09-R5 | 제기 | [Jegi.glb](1F/09-play/09-R5-jegi/Jegi.glb) | 82,848 | 20.7 | 3 | 5.0 |
| 16-R2 | 송곳니 | [Fang.glb](1F/16-fossil/16-R2-fang/Fang.glb) | 79,672 | 19.9 | 3 | 4.5 |
| 16-R5 | 넓적다리뼈 | [Femur.glb](1F/16-fossil/16-R5-femur/Femur.glb) | 76,458 | 19.1 | 5 | 7.2 |
| 09-R4 | 공깃돌 | [Gonggi.glb](1F/09-play/09-R4-gonggi/Gonggi.glb) | 73,444 | 18.4 | 4 | 5.2 |
| 07-R4 | 요령 | [Yoryeong.glb](1F/07-bell/07-R4-yoryeong/Yoryeong.glb) | 67,542 | 16.9 | 2 | 5.0 |
| 06-R4 | 북채 | [Bukchae.glb](1F/06-drum/06-R4-bukchae/Bukchae.glb) | 59,120 | 14.8 | 4 | 5.5 |
| 16-R4 | 발톱 | [Claw.glb](1F/16-fossil/16-R4-claw/Claw.glb) | 58,676 | 14.7 | 2 | 2.8 |
| 07-R5 | 당목 | [Dangmok.glb](1F/07-bell/07-R5-dangmok/Dangmok.glb) | 56,004 | 14.0 | 6 | 7.5 |
| 06-R2 | 소고 | [Sogo.glb](1F/06-drum/06-R2-sogo/Sogo.glb) | 51,792 | 12.9 | 6 | 5.2 |
| 07-R6 | 탁종 | [Takjong.glb](1F/07-bell/07-R6-takjong/Takjong.glb) | 51,498 | 12.9 | 5 | 5.4 |
| 08-R4 | 아쟁 | [Ajaeng.glb](1F/08-string/08-R4-ajaeng/Ajaeng.glb) | 46,156 | 11.5 | 7 | 5.4 |
| 06-R6 | 손방울 | [Handbells.glb](1F/06-drum/06-R6-handbells/Handbells.glb) | 45,248 | 11.3 | 4 | 4.5 |
| 06-R7 | 춤부채 | [Dancefan.glb](1F/06-drum/06-R7-dancefan/Dancefan.glb) | 42,908 | 10.7 | 5 | 5.1 |
| 09-R2 | 색동팽이 | [Top.glb](1F/09-play/09-R2-top/Top.glb) | 40,364 | 10.1 | 4 | 4.0 |
| 06-R5 | 북통 | [Bodyshell.glb](1F/06-drum/06-R5-bodyshell/Bodyshell.glb) | 39,940 | 10.0 | 3 | 3.3 |
| 09-R6 | 바람개비 | [Pinwheel.glb](1F/09-play/09-R6-pinwheel/Pinwheel.glb) | 38,256 | 9.6 | 12 | 6.9 |
| 08-R2 | 대금 | [Daegeum.glb](1F/08-string/08-R2-daegeum/Daegeum.glb) | 38,236 | 9.6 | 8 | 5.0 |
| 08-R3 | 단소 | [Danso.glb](1F/08-string/08-R3-danso/Danso.glb) | 38,060 | 9.5 | 6 | 4.3 |
| 08-R7 | 해금 | [Haegeum.glb](1F/08-string/08-R7-haegeum/Haegeum.glb) | 31,204 | 7.8 | 7 | 4.8 |
| 09-R7 | 장기말 | [Janggi.glb](1F/09-play/09-R7-janggi/Janggi.glb) | 28,128 | 7.0 | 3 | 3.0 |
| 08-R5 | 비파 | [Bipa.glb](1F/08-string/08-R5-bipa/Bipa.glb) | 27,844 | 7.0 | 7 | 4.8 |
| 07-R3 | 꽹과리 | [Kkwaenggwari.glb](1F/07-bell/07-R3-kkwaenggwari/Kkwaenggwari.glb) | 24,384 | 6.1 | 5 | 4.5 |

## 방 장식 26개, 목표 2,000 이하

| 번호 | 이름 | 모델 | 현재 삼각형 | 배수 | 재질 | 용량 (MB) |
|---|---|---|---:|---:|---:|---:|
| 06-M3 | 낮은 공연 단, 오색 띠 장식 | [Stage.glb](1F/06-drum/06-M3-decor/Stage.glb) | 210,618 | 105.3 | 6 | 13.2 |
| 06-M3 | 낮은 공연 단, 오색 띠 장식 | [Garland.glb](1F/06-drum/06-M3-decor/Garland.glb) | 129,080 | 64.5 | 3 | 9.0 |
| COM-C3 | 대형 유물 위 고리 조명 | [Halo.glb](1F/com-c/COM-C3-halo/Halo.glb) | 103,150 | 51.6 | 5 | 8.2 |
| COM-C2 | 대형 유물 받침. 원형, 팔각형 | [PedestalRound.glb](1F/com-c/COM-C2-pedestal/PedestalRound.glb) | 102,246 | 51.1 | 3 | 6.1 |
| 09-M3 | 멍석, 낮은 담장 | [StrawMat.glb](1F/09-play/09-M3-decor/StrawMat.glb) | 75,352 | 37.7 | 2 | 4.9 |
| COM-C2 | 대형 유물 받침. 원형, 팔각형 | [PedestalOctagon.glb](1F/com-c/COM-C2-pedestal/PedestalOctagon.glb) | 67,926 | 34.0 | 3 | 4.8 |
| KIT-MUS-4 | 우리 음악 방 안쪽 문틀과 모서리 기둥 | [CornerColumn.glb](1F/kit-mus/KIT-MUS-4-frame/CornerColumn.glb) | 58,152 | 29.1 | 3 | 4.1 |
| KIT-MUS-4 | 우리 음악 방 안쪽 문틀과 모서리 기둥 | [DoorFrame.glb](1F/kit-mus/KIT-MUS-4-frame/DoorFrame.glb) | 56,310 | 28.2 | 5 | 5.6 |
| 07-M3 | 청동 무늬 벽 띠, 낮은 나무 울타리 | [WallBand.glb](1F/07-bell/07-M3-decor/WallBand.glb) | 55,200 | 27.6 | 2 | 4.9 |
| 16-M3 | 발굴용 격자 줄과 푯말, 지층 단면 벽 | [StrataWall.glb](1F/16-fossil/16-M3-decor/StrataWall.glb) | 44,716 | 22.4 | 3 | 4.7 |
| 16-M3 | 발굴용 격자 줄과 푯말, 지층 단면 벽 | [DigGrid.glb](1F/16-fossil/16-M3-decor/DigGrid.glb) | 42,476 | 21.2 | 9 | 8.1 |
| 08-M3 | 대나무 가림막, 방석과 낮은 상 | [BambooScreen.glb](1F/08-string/08-M3-decor/BambooScreen.glb) | 40,392 | 20.2 | 7 | 4.3 |
| 09-M3 | 멍석, 낮은 담장 | [YardWall.glb](1F/09-play/09-M3-decor/YardWall.glb) | 39,272 | 19.6 | 5 | 4.7 |
| 17-M3 | 눈 언덕, 얼음 벽 | [IceWall.glb](1F/17-polar/17-M3-decor/IceWall.glb) | 33,352 | 16.7 | 3 | 3.5 |
| KIT-MUS-5 | 우리 음악 반복용 벽 장식 3종 | [OrnamentWave.glb](1F/kit-mus/KIT-MUS-5-ornaments/OrnamentWave.glb) | 24,670 | 12.3 | 3 | 3.1 |
| COM-C4 | 바닥 잔해 4종과 유리 얼룩 2종 | [DebrisPlaster.glb](1F/com-c/COM-C4-mess/DebrisPlaster.glb) | 21,396 | 10.7 | 1 | 2.2 |
| 08-M3 | 대나무 가림막, 방석과 낮은 상 | [Cushions.glb](1F/08-string/08-M3-decor/Cushions.glb) | 18,860 | 9.4 | 3 | 2.5 |
| 08-M3 | 대나무 가림막, 방석과 낮은 상 | [LowTable.glb](1F/08-string/08-M3-decor/LowTable.glb) | 17,060 | 8.5 | 2 | 1.9 |
| COM-C4 | 바닥 잔해 4종과 유리 얼룩 2종 | [DebrisCeramic.glb](1F/com-c/COM-C4-mess/DebrisCeramic.glb) | 14,120 | 7.1 | 4 | 2.5 |
| 07-M3 | 청동 무늬 벽 띠, 낮은 나무 울타리 | [Fence.glb](1F/07-bell/07-M3-decor/Fence.glb) | 13,940 | 7.0 | 3 | 2.3 |
| 17-M3 | 눈 언덕, 얼음 벽 | [SnowDrift.glb](1F/17-polar/17-M3-decor/SnowDrift.glb) | 11,738 | 5.9 | 2 | 2.4 |
| COM-C4 | 바닥 잔해 4종과 유리 얼룩 2종 | [DebrisCarton.glb](1F/com-c/COM-C4-mess/DebrisCarton.glb) | 10,820 | 5.4 | 4 | 2.5 |
| KIT-MUS-5 | 우리 음악 반복용 벽 장식 3종 | [OrnamentKnot.glb](1F/kit-mus/KIT-MUS-5-ornaments/OrnamentKnot.glb) | 10,444 | 5.2 | 5 | 3.5 |
| KIT-MUS-5 | 우리 음악 반복용 벽 장식 3종 | [OrnamentDrum.glb](1F/kit-mus/KIT-MUS-5-ornaments/OrnamentDrum.glb) | 10,234 | 5.1 | 4 | 2.8 |
| COM-C4 | 바닥 잔해 4종과 유리 얼룩 2종 | [DebrisWood.glb](1F/com-c/COM-C4-mess/DebrisWood.glb) | 7,924 | 4.0 | 3 | 2.2 |
| COM-C4 | 바닥 잔해 4종과 유리 얼룩 2종 | [SmearWater.glb](1F/com-c/COM-C4-mess/SmearWater.glb) | 2,444 | 1.2 | 1 | 0.1 |

## 바닥, 천장, 벽 17개

방 하나의 바닥, 천장, 벽을 모두 합쳐 40,000 이하가 목표다. 타일처럼 반복해서 놓는 모델은 배치한 개수만큼 곱해서 계산한다. 여러 모델을 함께 쓰므로 모두 줄이는 것을 전제로 한다.

| 번호 | 이름 | 모델 | 현재 삼각형 | 재질 | 용량 (MB) |
|---|---|---|---:|---:|---:|
| KIT-MUS-3 | 우리 음악 기본 천장, 보, 간접등 | [Ceiling.glb](1F/kit-mus/KIT-MUS-3-ceiling/Ceiling.glb) | 444,158 | 7 | 24.3 |
| 06-M2 | 원형 장단 바닥 문양, 오색 천 천장 장식 | [CeilingCloth.glb](1F/06-drum/06-M2-floorceiling/CeilingCloth.glb) | 194,466 | 4 | 12.5 |
| KIT-MUS-1 | 우리 음악 벽 패널. 문 있는 벽과 막힌 벽 | [WallPanel.glb](1F/kit-mus/KIT-MUS-1-walls/WallPanel.glb) | 142,786 | 9 | 11.2 |
| KIT-MUS-2 | 우리 음악 기본 바닥 타일과 테두리 | [Floor.glb](1F/kit-mus/KIT-MUS-2-floor/Floor.glb) | 136,340 | 4 | 10.6 |
| 07-M2 | 동심원 바닥 문양, 청동색 천장 고리 | [CeilingRings.glb](1F/07-bell/07-M2-floorceiling/CeilingRings.glb) | 122,212 | 7 | 11.3 |
| KIT-MUS-1 | 우리 음악 벽 패널. 문 있는 벽과 막힌 벽 | [WallPortal.glb](1F/kit-mus/KIT-MUS-1-walls/WallPortal.glb) | 118,884 | 10 | 9.6 |
| 09-M2 | 놀이판 모양 바닥 문양, 구름 천장 장식 | [CeilingClouds.glb](1F/09-play/09-M2-floorceiling/CeilingClouds.glb) | 88,792 | 5 | 7.3 |
| 09-M2 | 놀이판 모양 바닥 문양, 구름 천장 장식 | [FloorYutBoard.glb](1F/09-play/09-M2-floorceiling/FloorYutBoard.glb) | 65,000 | 4 | 5.4 |
| 08-M2 | 현을 닮은 줄무늬 바닥, 대나무 천장살 | [CeilingBamboo.glb](1F/08-string/08-M2-floorceiling/CeilingBamboo.glb) | 51,924 | 6 | 4.9 |
| 16-M2 | 지층 바닥 문양, 발굴장 천막 천장 | [CeilingTent.glb](1F/16-fossil/16-M2-floorceiling/CeilingTent.glb) | 45,940 | 6 | 5.0 |
| 17-M2 | 갈라진 얼음 바닥, 오로라 천장 조명 | [CeilingAurora.glb](1F/17-polar/17-M2-floorceiling/CeilingAurora.glb) | 37,552 | 4 | 3.6 |
| KIT-MUS-1 | 우리 음악 벽 패널. 문 있는 벽과 막힌 벽 | [WallExtension.glb](1F/kit-mus/KIT-MUS-1-walls/WallExtension.glb) | 32,770 | 8 | 5.7 |
| 16-M2 | 지층 바닥 문양, 발굴장 천막 천장 | [FloorStrata.glb](1F/16-fossil/16-M2-floorceiling/FloorStrata.glb) | 29,006 | 4 | 4.4 |
| 06-M2 | 원형 장단 바닥 문양, 오색 천 천장 장식 | [FloorRhythm.glb](1F/06-drum/06-M2-floorceiling/FloorRhythm.glb) | 25,790 | 4 | 3.5 |
| 17-M2 | 갈라진 얼음 바닥, 오로라 천장 조명 | [FloorIce.glb](1F/17-polar/17-M2-floorceiling/FloorIce.glb) | 23,354 | 4 | 3.9 |
| 08-M2 | 현을 닮은 줄무늬 바닥, 대나무 천장살 | [FloorStrings.glb](1F/08-string/08-M2-floorceiling/FloorStrings.glb) | 22,616 | 3 | 3.1 |
| 07-M2 | 동심원 바닥 문양, 청동색 천장 고리 | [FloorEcho.glb](1F/07-bell/07-M2-floorceiling/FloorEcho.glb) | 12,946 | 5 | 4.0 |

## 벽 배경 그림 6개

06-M1, 07-M1, 08-M1, 09-M1, 16-M1, 17-M1은 3600 × 1200 PNG다. 그림 기준은 최대 2048이므로 게임에 넣을 때 크기를 줄이거나 나눈다.

## 삼각형을 줄이지 않아도 되는 모델

- COM-C4 [SmearHands.glb](1F/com-c/COM-C4-mess/SmearHands.glb): 1,848

## 아직 하지 않은 검사

Unity 임포트, 충돌체, 조각 분리, 빌드와 자동 완주는 하지 않았다.
