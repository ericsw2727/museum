"""본문의 <!-- fig:이름 --> 자리에 넣는 도식(F)과 <!-- img:이름 --> 자리에 넣는 게임 화면(IMG)."""
import pathlib
import re

# 전시실 이름과 관 색은 16장 md에서 읽는다.
_md = next((pathlib.Path(__file__).resolve().parents[2] / 'Docs/Design').glob('16-*.md')).read_text(encoding='utf-8')
Wings = re.findall(r'^### \d층 .관: (.+)$', _md, re.M)
Accent, Dark, Pale = zip(*re.findall(r'^강조 `#(\w{6})`, 어두움 `#(\w{6})`, 밝음 `#(\w{6})`', _md, re.M))
Rooms = [m[1] for m in re.findall(r'^\| (\d\d) \| (.+?) \| -?21, ', _md, re.M)]
assert len(Wings) == len(Accent) == 8 and len(Rooms) == 32, '16장의 방별 명세 표 형식이 바뀌었습니다'

G='#0f4a47';YL='#f6bd3a';MI='#8fdcbd';CR='#fbe3a4';RD='#f7d3c4';BL='#cfe3f2';VI='#e2d6ee';WH='#fffdf6'
MK='<defs><marker id="hh" markerUnits="userSpaceOnUse" markerWidth="13" markerHeight="13" refX="10" refY="6.5" orient="auto-start-reverse"><path d="M0 0L12 6.5L0 13Z" fill="#33231c"/></marker></defs>'
def fig(h,inner,lines='',w=1130):
    return f'<div class="fig" style="height:{h}px;width:{w}px"><svg width="{w}" height="{h}" style="position:absolute;left:0;top:0">{MK}{lines}</svg>{inner}</div>'
def b(x,y,w,h,t,d='',c=WH,dark=0,fs=13.5):
    return f'<div class="fb" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;background:{c};{"color:#fff;" if dark else ""}font-size:{fs}px"><b>{t}</b>{("<div>"+d+"</div>") if d else ""}</div>'
def l(p,two=0,dash=0): return f'<path d="{p}" fill="none" stroke="#33231c" stroke-width="3" marker-end="url(#hh)" {"marker-start=\"url(#hh)\"" if two else ""} {"stroke-dasharray=\"7 6\"" if dash else ""}/>'
def tx(x,y,t,a='middle',s=13.5,c='#33231c',f='NK'): return f'<text x="{x}" y="{y}" text-anchor="{a}" font-size="{s}" fill="{c}" font-family="{f}">{t}</text>'
F={}
# loop
n=[('살핀다','남은 작업 확인. 5초',CR),('치운다','쓸고 닦기. 한 곳 약 1.3초',MI),('맞춘다','조각을 끼우기. 5~20초',YL),('받는다','유물 30, 구역 100코인',CR),('강해진다','장비 강화. 10초',MI)]
F['loop']=fig(150,''.join(b(i*230,20,196,70,a,d,c) for i,(a,d,c) in enumerate(n)),''.join(l(f'M{i*230+199} 55H{i*230+225}') for i in range(4))+l('M1018 94V128H98V96'))
# skip vote
def scr(inner,bg,h=330,w=587): return f'<div class="scr" style="width:{w}px;height:{h}px;box-shadow:none"><div class="bg" style="background-image:url(img/{bg});inset:0"></div>{inner}</div>'
def a(x,y,w,h,c,cls='pn',st=''):return f'<div class="a {cls}" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;{st}">{c}</div>'
dots=''.join(f'<span style="display:inline-block;width:11px;height:11px;border-radius:50%;border:2px solid {c};background:{c if on else "transparent"};margin-left:5px"></span>' for c,on in (('#76e2b9',1),('#ffcc4e',1),('#ff8a4c',0)))
F['skip']='<div style="display:flex;gap:22px;width:1130px">'+scr(a(368,14,204,30,f'SPACE 건너뛰기 2/3 {dots}','pn','padding:6px 10px;font-size:13px'),'b-Room-10.jpg',330)+f'<div style="flex:1;font-size:15px;line-height:1.6"><h3>오른쪽 위에 동의한 사람을 보여 줍니다</h3><p>채워진 점은 동의, 빈 점은 아직입니다. 점의 색은 자리 색입니다.</p><table><tr><th>상황</th><th>결과</th></tr><tr><td>3명 중 3명 동의</td><td>건너뜀</td></tr><tr><td>3명 중 2명 동의</td><td>끝까지 재생</td></tr><tr><td>남은 1명이 나감</td><td>2명 모두 동의했으므로 바로 건너뜀</td></tr><tr><td>혼자</td><td>Space 한 번으로 건너뜀</td></tr></table></div></div>'
# buy
s=[('제안','아무나 F 또는 G',MI),('확인','방장 PC가 잔액, 단계 검사',CR),('표시','모두에게 카드 15초',CR),('승인','방장이 Enter',YL),('확정','코인, 추첨, 저장을 한 번에',CR),('결과','모두 같은 결과를 봄',MI)]
F['buy']=fig(150,''.join(b(i*192,8,166,80,x,d,c) for i,(x,d,c) in enumerate(s))+b(576,110,360,34,'거절, 15초 지남, 단계 변경이면 코인 사용 없이 취소','',RD),''.join(l(f'M{i*192+169} 50H{i*192+188}') for i in range(5))+l('M659 88V109'))
# hud
m=lambda k,x,y:f'<div class="pin" style="left:{x}px;top:{y}px">{k}</div>'
def crew(y,c,n,r,ic): return f'<div style="display:flex;align-items:center;gap:7px;height:24px"><span style="width:12px;height:12px;border-radius:50%;background:{c};color:#312119;font:400 9px Jua;text-align:center;line-height:13px">{y}</span><b style="flex:1">{n}</b><span>{r}</span><span style="color:#ffcc4e">{ic}</span></div>'
h=a(16,14,205,96,'<b style="font:400 16px Jua">10 고래와 바다</b><br>1F 바다와 항해<br>전시실 완성도 31%<br>청소 0/6 &nbsp; 조각 10/26','pn','padding:9px 12px')
h+=a(290,14,196,52,'<b style="font:400 14px Jua">나비고기 67%</b><br>조립 2/3 &nbsp; 완성 보상 +30','pn','padding:7px 12px')
h+=a(566,14,190,32,'2,010 코인 &nbsp; <span style="color:#76e2b9">U 장비 강화</span>','pn','padding:7px 12px;font-size:13px')
h+=a(566,54,190,84,crew(2,'#ffcc4e','친구 A','10','조각')+crew(3,'#ff8a4c','친구 B','06','청소')+crew(4,'#b48cff','친구 C','18','불안정'),'pn','padding:6px 11px')
h+=a(478,196,74,20,'친구 A','pn','border:2px solid #ffcc4e;text-align:center;font-size:12px')+a(208,214,96,40,'<b style="color:#ff8a4c">여기 청소</b><br>12m','pn','border:2px solid #ff8a4c;text-align:center;padding:3px')
h+=a(383,214,10,10,'','','border:2px solid #76e2b9;border-radius:50%')
h+=a(292,336,190,28,'E &nbsp; 여기에 끼우기','pn','text-align:center;padding-top:5px;font-size:13px')+a(268,378,238,32,'나비고기 조각 &nbsp; Q 놓기 &nbsp; 우클릭 던지기','pn','text-align:center;padding-top:7px')
h+=m(1,8,6)+m(2,281,6)+m(3,557,6)+m(4,557,48)+m(5,466,184)+m(6,197,204)+m(7,258,368)+m(8,282,326)
F['hud']='<div style="display:flex;gap:20px;width:1130px">'+scr(h,'b-Room-10.jpg',432,768)+'<div style="flex:1;font-size:14.5px;line-height:1.55"><h3>협동 HUD 배치</h3><p>1 방 정보 &nbsp;2 유물 진행<br>3 코인과 강화 &nbsp;4 동료 목록<br>5 동료 이름표 &nbsp;6 핑<br>7 든 조각 &nbsp;8 행동 안내</p><h3 style="margin-top:12px">지킬 것</h3><ul><li>화면 가운데 3분의 1은 비움</li><li>색과 함께 숫자나 글자를 표시</li><li>동료 목록은 한 줄에 색, 이름, 방 번호, 하는 일</li><li>혼자 하면 4, 5, 6번은 보이지 않음</li></ul></div></div>'
# book mockup
nm=['날쌘 운동화','먼지 사냥꾼','회오리 걸레','쭉쭉 집게','쌩쌩 손수레','자석 도자기'];lv=[34,46,25,17,38,12]
bk='<div class="a" style="inset:12px;background:#fff1cc;border-radius:12px;color:#312321"></div>'
bk+=a(30,24,400,30,'<b style="font:400 20px Jua;color:#105652">정식 복원사 장비 수첩</b>','')+a(560,24,190,26,'2,010 코인','','background:#105652;color:#fff;border-radius:8px;text-align:center;padding-top:4px;font-size:14px')
for i in range(6):
    x=30+(i%3)*124;y=66+(i//3)*132
    bk+=a(x,y,114,122,f'<img src="img/kit{i}.png" style="height:58px;display:block;margin:0 auto 4px"><b>{nm[i]}</b><br>{lv[i]}/60단계','',f'background:{"#ffe7a0" if i==2 else "#fffaf0"};border:2px solid {"#e6532b" if i==2 else "#d8bd93"};border-radius:9px;color:#312321;text-align:center;padding:8px 4px')
bk+=a(30,338,362,66,'<b>전체 172/360단계</b><br>조금만 더 하면 숙련 복원사예요!','','background:#105652;color:#fff;border-radius:9px;padding:12px 14px;font-size:13px')
bk+=a(420,66,330,214,f'<img src="img/kit2.png" style="height:92px;float:left;margin-right:14px"><b style="font:400 21px Jua">회오리 걸레</b><br>25/60단계<br>한 번에 닦는 범위가 넓어져요<div style="clear:both;margin-top:18px;font-size:19px;text-align:center"><b>3.45m → 3.51m</b></div>','','background:#fffaf0;border:2px solid #d8bd93;border-radius:9px;color:#312321;padding:14px;font-size:13px')
bk+=a(420,296,158,66,'F 확정 제안<br><span style="font-size:12px">+1단계, 60코인</span>','bt g','flex-direction:column;gap:5px;text-align:center;line-height:1.2')+a(592,296,158,66,'G 도박 제안<br><span style="font-size:12px">50%로 최대 +3, 60코인</span>','bt','flex-direction:column;gap:5px;text-align:center;line-height:1.2;background:#c9a7ff')
bk+=a(420,376,330,28,'최근 구매 20건 보기','','background:#d8bd93;color:#312321;border-radius:8px;text-align:center;padding-top:5px')
pc='<div class="scr" style="width:300px;height:158px;box-shadow:none;padding:14px 16px;font-size:14px"><div><span style="display:inline-block;width:13px;height:13px;border-radius:50%;background:#ffcc4e;vertical-align:-1px"></span> <b>친구 A</b>님이 제안했어요</div><div style="display:flex;gap:10px;align-items:center;margin:8px 0"><img src="img/kit2.png" style="height:42px"><div>청소 범위, 확정 강화<br><b style="color:#ffcc4e">60코인</b></div></div><div style="height:6px;background:#5b4c45;border-radius:3px"><div style="height:6px;width:60%;background:#76e2b9;border-radius:3px"></div></div><div style="margin-top:7px">Enter 승인 &nbsp; Backspace 거절</div></div>'
F['book']='<div style="display:flex;gap:20px;width:1130px">'+scr(bk,'b-Room-10.jpg',424,780)+f'<div style="flex:1;font-size:14.5px"><h3>왼쪽: 수첩 (U)</h3><p style="margin-bottom:14px">지금 게임의 배치에 협동 가격과 제안 버튼을 더한 그림입니다.</p><h3>아래: 제안 카드</h3><p style="margin-bottom:8px">수첩을 닫고 있어도 보입니다.</p>{pc}</div></div>'
# settings
st=a(18,16,300,30,'<b style="font:400 22px Jua">설정</b>','')
for i,t in enumerate(['화면','소리','조작','게임','접근성']): st+=a(18,58+i*44,130,36,t,'bt '+('g' if i==0 else 's'))
for i,(t,v) in enumerate([('화면 모드','전체 창'),('해상도','1920 × 1080'),('수직 동기화','켬'),('프레임 제한','없음'),('품질','중간'),('밝기','100%'),('시야각','62도')]):
    st+=a(166,58+i*38,500,32,f'<div style="display:flex;justify-content:space-between"><span>{t}</span><b style="color:#76e2b9">◀ {v} ▶</b></div>','pn','padding:7px 14px;font-size:13.5px')
st+=a(18,344,130,34,'뒤로','bt s')+a(536,344,130,34,'기본값으로','bt')
F['settings']='<div style="display:flex;gap:20px;width:1130px">'+scr(st,'b-00-Lobby.jpg',394,686)+'<div style="flex:1;font-size:15px;line-height:1.6"><h3>한 화면, 다섯 분류</h3><ul><li>타이틀과 Esc 메뉴에서 같은 화면을 엽니다</li><li>바꾸면 바로 적용합니다</li><li>화면 모드와 해상도는 10초 안에 확인하지 않으면 되돌립니다</li><li>협동에서는 설정을 여는 동안에도 게임이 계속됩니다</li><li>값은 이 PC에만 저장합니다. Steam Cloud에 올리지 않습니다</li></ul></div></div>'
# scenes
F['scenes']=fig(300,b(0,20,170,66,'Boot','설정, Steam 연결. 한 번만',CR)+b(230,20,170,66,'Title','S01~S04',CR)+b(460,20,300,66,'Hub','복원실, 로비, 대회랑, 모든 방의 겉 구조',MI)+b(820,20,310,66,'Room_02 ~ Room_33','유물, 조각, 얼룩, 방 연출. 가까운 방만 5개까지',YL)+b(230,128,900,56,'Persistent: 화면, 소리, 통신, 저장, 동료 캐릭터','게임을 끌 때까지 남아 있음',G,1)
 +b(0,218,360,70,'1번 방에 있는 사람','Hub + 01 (Hub에 포함)',WH)+b(385,218,360,70,'10번 방에 있는 사람','Hub + Room_10 + 옆방 05, 11',WH)+b(770,218,360,70,'2층 대회랑에 있는 사람','Hub + 가까운 방 두 개',WH),l('M173 53H226')+l('M403 53H456')+l('M763 53H816')+l('M85 88V156H226'))
# hub plan (top view, rotate: north left)
sx=lambda z:40+(6.5-z)*6.2
def rc(z1,z2,x1,x2,c,t='',tc='#33231c',s=12):
    X=sx(z1);W=sx(z2)-X;Y=140+x1*4.6;H=(x2-x1)*4.6
    return f'<rect x="{X:.1f}" y="{Y:.1f}" width="{W:.1f}" height="{H:.1f}" fill="{c}" stroke="#33231c" stroke-width="2"/>'+(tx(X+W/2,Y+H/2+4,t,s=s,c=tc) if t else '')
hb=rc(6.5,-6.5,-7,7,YL,'01 복원실')+rc(-6.5,-22.5,-9,9,MI)+rc(-22.5,-150.5,-9,9,WH)
for k in range(8):
    z=-22.5-16*k
    for side,ids in((-1,[2,3,4,5,10,11,12,13]),(1,[6,7,8,9,14,15,16,17])):
        i=ids[k];x1,x2=(-26,-9.4) if side<0 else (9.4,26)
        hb+=rc(z,z-16,x1,x2,'#'+Pale[(i-2)//4],f'{i:02} / {i+16:02}')
hb+=rc(-6.5,-22.5,-19.6,-9.4,CR,'서쪽 계단')+rc(-6.5,-22.5,9.4,19.6,CR,'동쪽 계단')
for z1,z2 in((-15.78,-20.03),(-84.5,-88.5),(-144.5,-148.61)): hb+=rc(z1,z2,-5.65,5.65,'#cbb58a')
hb+=rc(-130.5,-144.5,-2.26,2.26,CR,'남쪽 계단',s=11)
hb+=tx(sx(-11.2),136,'북쪽',s=12)+tx(sx(-11.2),152,'로비',s=12)+tx(sx(-60),144,'대회랑 18 × 128m',s=16,f='Jua')+tx(sx(6.5),14,'북쪽',a='start',s=14,f='Jua')+tx(sx(-150.5),14,'남쪽',a='end',s=14,f='Jua')+tx(sx(-78),14,'위: 서관(-X)     아래: 동관(+X)     방 번호는 1층 / 2층     갈색: 2층 다리',s=13)
F['hub']=fig(272,'',hb)
# floors
def fl(level,X):
    o=tx(X+265,18,f'{level+1}층',s=18,f='Jua')
    for t in range(4):
        th=level*4+t;x=X+(0 if t%2==0 else 330);y0=30+(t//2)*(4*32+8)
        o+=f'<rect x="{x-4}" y="{y0-3}" width="208" height="134" rx="8" fill="#{Accent[th]}"/>'
        for r in range(4):
            i=2+th*4+r;o+=f'<rect x="{x}" y="{y0+r*32}" width="200" height="28" rx="6" fill="#{Dark[th]}"/>'+tx(x+10,y0+r*32+19,f'{i:02}  {Rooms[i-2]}','start',14,'#fff')
        o+=f'<text transform="translate({x+(219 if t%2==0 else -20)},{y0+64}) rotate(90)" text-anchor="middle" font-family="Jua" font-size="13" fill="#33231c">{Wings[th]}</text>'
    o+=f'<rect x="{X+240}" y="30" width="56" height="268" fill="#fbe3a4" stroke="#33231c" stroke-width="2"/>'+f'<text transform="translate({X+263},164) rotate(90)" text-anchor="middle" font-family="Jua" font-size="15" fill="#33231c">{"대회랑" if level==0 else "회랑과 다리"}</text>'
    return o
F['floors']=fig(312,'',fl(0,6)+fl(1,594))
# room plan
R=lambda x:565+x*30;Z=lambda z:172-z*18.5
r=f'<rect x="{R(-12)}" y="{Z(8)}" width="720" height="296" fill="#fffdf6" stroke="#33231c" stroke-width="4"/>'
for z in(8,-8): r+=f'<rect x="{R(-2.3)}" y="{Z(z)-5}" width="138" height="10" fill="{YL}"/>'
r+=f'<rect x="{R(12)-5}" y="{Z(2.3)}" width="10" height="{4.6*18.5}" fill="{YL}"/>'
for z in(3.62,-3.62): r+=f'<ellipse cx="{R(4.6)}" cy="{Z(z)}" rx="{2.38*30}" ry="{2.38*18.5}" fill="{MI}" stroke="#33231c" stroke-width="2"/>'+tx(R(4.6),Z(z)+5,'대형 '+('0' if z>0 else '1'))
for j in range(6):
    x=-6.02+2.2*(j%3);z=4.6 if j<3 else -4.6
    r+=f'<rect x="{R(x-.89)}" y="{Z(z+.78)}" width="53" height="29" fill="#cfe3f2" stroke="#33231c" stroke-width="2"/>'+tx(R(x),Z(z)+5,f'소형 {j+2}',s=11.5)
for i in range(6):
    for z in(.85,-.85,2.54,-2.54): r+=f'<circle cx="{R(-9.37+1.99*i):.0f}" cy="{Z(z):.0f}" r="4" fill="#c94a20"/>'
for z in(1.18,-1.18): r+=f'<circle cx="{R(7.48)}" cy="{Z(z)}" r="4" fill="#c94a20"/>'
for x,z in((-11.0,0),(-8.03,5.03),(.69,-5.18),(3.92,0)): r+=f'<rect x="{R(x)-15}" y="{Z(z)-8}" width="30" height="16" rx="5" fill="#d9a441" stroke="#33231c"/>'
r+=tx(R(12)+16,Z(0)-6,'대회랑 쪽 문','start')+tx(R(12)+16,Z(0)+13,'너비 4.6m','start')+tx(R(0),14,'북쪽 옆방 문',s=13)+tx(R(0),344,'남쪽 옆방 문',s=13)+tx(R(-12)-14,Z(0),'안쪽','end',15,f='Jua')
r+=f'<circle cx="960" cy="272" r="4" fill="#c94a20"/>'+tx(976,277,'조각 자리 26','start')+f'<rect x="950" y="290" width="22" height="13" rx="4" fill="#d9a441" stroke="#33231c"/>'+tx(976,301,'바닥 잔해 4','start')+tx(950,325,'유리 얼룩 2는 소형 진열장','start',12.5)
F['room']=fig(350,'',r)
# modules
grp='<rect x="840" y="30" width="288" height="226" rx="14" fill="none" stroke="#33231c" stroke-width="2.5" stroke-dasharray="7 6"/>'
F['modules']=fig(346,b(0,130,150,64,'App','시작과 연결',G,1)+b(230,10,190,56,'UI','화면',BL)+b(230,86,190,56,'Network','방장과 참가자',BL)+b(230,176,190,56,'Save','파일',CR)+b(230,252,190,56,'Platform','Steam',CR)+b(520,38,200,60,'Gameplay','입력, 플레이어, 소리',MI)+b(520,130,200,60,'World','건물, 방, 유물',MI)+b(856,52,256,76,'Core','규칙과 상태. UnityEngine 없음',YL)+b(856,166,256,60,'Common','문구, 기록, 도구',YL),
 grp+l('M153 162H190V38H226')+l('M153 162H190V114H226')+l('M153 162H190V204H226')+l('M153 162H190V280H226')+l('M423 38H470V60H516')+l('M423 114H470V76H516')+l('M723 68H836')+l('M723 160H836')+l('M423 204H470V222H836')+l('M423 280H984V260')
 +tx(565,322,'화살표는 부를 수 있는 방향이다. 점선 안의 Core와 Common은 모든 모듈이 부를 수 있고, 스스로는 아무것도 부르지 않는다. App은 World와 Gameplay도 부른다.',s=13))
s=[('입력','Gameplay',MI),('방장에게','Network',BL),('검사, 변경','Core',YL),('알림','Core',YL),('모두에게','Network',BL),('모습, 소리','UI, World',MI),('저장','Save',CR)]
F['command']=fig(120,''.join(b(i*164,14,142,62,x,d,c) for i,(x,d,c) in enumerate(s)),''.join(l(f'M{i*164+145} 45H{i*164+161}') for i in range(6))+l('M71 80V104H399V80')+tx(236,99,'혼자이거나 방장이면 바로',s=12.5))
# network
F['network']=fig(300,b(420,96,290,104,'방장 PC','판정, 상태의 원본, 저장<br>자기 화면도 함께 실행',YL)+b(0,10,250,72,'참가자 2','자기 이동 계산, 화면',MI)+b(0,112,250,72,'참가자 3','자기 이동 계산, 화면',MI)+b(0,214,250,72,'참가자 4','자기 이동 계산, 화면',MI)+b(880,10,250,72,'Steam','초대, 로비, 중계, 도전과제',BL)+b(880,112,250,72,'저장 파일','방장 PC의 디스크',CR)+b(880,214,250,72,'우리 서버, DB','없음 (30장)',RD),
 l('M254 46L416 120',1)+l('M254 148H416',1)+l('M254 250L416 176',1)+l('M714 118L876 50',1,1)+l('M714 148H876')+tx(345,30,'요청과 확정',s=13)+tx(565,232,'참가자끼리는 연결하지 않는다',s=14)+tx(565,254,'모든 연결은 Steam 중계를 거친다',s=14))
s=[('상태 복사','게임은 계속',MI),('slot1.tmp 쓰기','다른 작업 흐름',CR),('다시 읽어 검사','검사값 비교',CR),('백업 옮기기','sav → .1 → .2',CR),('바꾸기','tmp → sav',YL),('요약 쓰기','slot1.sum',MI)]
F['save']=fig(150,''.join(b(i*192,12,166,64,x,d,c) for i,(x,d,c) in enumerate(s))+b(192,108,742,36,'어디서 실패해도 직전 slot1.sav 또는 slot1.1.sav가 남는다','',RD),''.join(l(f'M{i*192+169} 44H{i*192+188}') for i in range(5)))
F['trust']=fig(210,b(0,14,250,180,'믿지 않는 값','참가자의 요청<br>저장 파일<br>이름, 로비 정보<br>명령줄 인자<br>Cloud에서 받은 파일',RD)+b(360,14,410,180,'검사하는 곳','계정과 자리 번호<br>종류, 길이, 횟수<br>처리한 요청인지<br>단계, 번호, 거리, 든 물건<br>잔액과 규칙',YL)+b(880,14,250,180,'상태','코인<br>진행도<br>강화<br>저장',MI),l('M254 104H356')+l('M774 104H876')+tx(825,92,'통과',s=13)+tx(305,92,'모두',s=13))
F['server']=fig(250,b(0,10,350,226,'1단계. 출시 때',"<br>방장 PC가 판정<br>Steam이 초대, 중계, 도전과제<br>저장은 PC와 Steam Cloud<br><br><b>우리 서버 0대</b>",MI)+b(390,10,350,226,'2단계. 조건이 되면','<br>1단계 + 백엔드 API + DB<br>공지, 계절 행사<br>방장 없이 이어하기<br>다른 상점과 함께 하기<br><br><b>API 1개, PostgreSQL 1개</b>',CR)+b(780,10,350,226,'3단계. 대전을 넣을 때','<br>2단계 + 전용 게임 서버<br>서버가 판정<br>믿을 수 있는 순위<br>모르는 사람과 하기<br><br><b>지역마다 서버</b>',RD),l('M353 122H386')+l('M743 122H776'))
s=[('가입, 등록비','사람이 직접',YL),('시험 빌드','비공개 브랜치',CR),('상점 심사','보통 3~5영업일',CR),('출시 예정','최소 2주',CR),('공개 시험','2주',CR),('빌드 심사','7영업일 전 제출',CR),('출시','사람이 직접',YL)]
F['release']=fig(100,''.join(b(i*164,14,142,64,x,d,c) for i,(x,d,c) in enumerate(s)),''.join(l(f'M{i*164+145} 46H{i*164+161}') for i in range(6)))
s=[('M1','기준선'),('M2','구조와 저장'),('M3','한 방 완성'),('M4','둘이 함께'),('M5','박물관 전체'),('M6','출시 준비'),('M7','출시')]
F['goals']=fig(120,''.join(b(i*164,12,142,60,x,d,YL if i in(2,3) else CR) for i,(x,d) in enumerate(s))+b(328,84,306,34,'여기서 멈추고 사람이 직접 해 본다','',MI),''.join(l(f'M{i*164+145} 42H{i*164+161}') for i in range(6)))
IMG={'Spill':'s-Spill-191.jpg','Film':'s-Film-697.jpg','Match':'s-Match-18.jpg','Name':'s-Name-01.jpg','Room10':'s-Room-10.jpg','Ledger':'s-Progress-List.jpg','Map':'s-00-Map.jpg','Lobby':'s-00-Lobby.jpg','Reward':'s-Progress-Reward.jpg'}
