"""09장의 흐름도와 S01, S02, S03, S05, S06 화면 그림.

이 여섯 쪽은 md에서 자동으로 만들지 않는다. 09장 "화면" 절의 글을 고치면 여기도 고치고,
빌드가 알려 주는 새 값을 SYNCED에 넣는다.
"""
from parts import *

SYNCED = 'a1c02cfd5455'
SAMP = ['기준', '플레이', '화면', '세계', '표현', '시스템', '제작']

def fb(x,y,w,t,d,st=''):return f'<div class="fl" style="left:{x}px;top:{y}px;width:{w}px;{st}"><h3>{t}</h3>{d}</div>'
D='background:#0f4a47;color:#fff;';Y='background:#fbe3a4;';M='background:#8fdcbd;'
def ln(p,dash='',lab=None):
    s=f'<path d="{p}" fill="none" stroke="#33231c" stroke-width="3" {dash and "stroke-dasharray=\"7 6\""} marker-end="url(#h)"/>'
    if lab:s+=f'<text x="{lab[0]}" y="{lab[1]}" font-family="NK" font-weight="700" font-size="14.5" fill="#6d5a4c">{lab[2]}</text>'
    return s
page(SAMP,'화면','혼자, 방장, 참가자의 길이 로딩에서 만난다','화면 번호는 코드와 문구 표에서도 그대로 씁니다.',
 '<div style="position:relative;width:100%;height:100%"><svg style="position:absolute;inset:0" width="1180" height="512"><defs><marker id="h" markerUnits="userSpaceOnUse" markerWidth="14" markerHeight="14" refX="11" refY="7" orient="auto"><path d="M0 0L13 7L0 14Z" fill="#33231c"/></marker></defs>'
 +ln('M205 151H262')+ln('M469 122H812','',(610,113,'혼자 시작'))+ln('M469 170H527','')+ln('M734 172H812','',(752,163,'시작'))
 +ln('M205 373H262')+ln('M469 373H527')+ln('M734 373H905V188','',(775,364,'이미 플레이 중'))+ln('M631 340V220','',(642,290,'시작 전'))
 +ln('M999 151H1028')+ln('M366 407V475H527','1',(400,466,'실패'))+'</svg>'
 +fb(0,118,205,'S01 타이틀','처음 보는 화면',Y)+fb(264,98,205,'S02 저장 슬롯','박물관 3칸 중 선택. 혼자면 바로 로딩, 협동이면 로비')
 +fb(529,150,205,'S03 로비','초대, 준비, 시작',M)+fb(814,98,185,'S05 로딩','내 진행률과 동료 상태. 60초가 넘으면 실패')+fb(1030,118,148,'플레이','10장부터',D)
 +fb(0,340,205,'Steam 초대 수락','게임이 꺼져 있어도 실행됨',Y)+fb(264,340,205,'S04 입장 확인','버전, 자리, 강퇴 여부 검사')+fb(529,340,205,'입장 승인','방장이 자리 번호를 줌',M)
 +fb(529,432,205,'S07 오류 창','이유와 다음 행동. 닫으면 S01','background:#f7d3c4;')
 +'<div class="card" style="position:absolute;left:814px;top:410px;width:364px;box-shadow:none"><div class="in" style="padding:11px 16px;font-size:15px"><b>S06 Esc 메뉴</b>는 플레이 중 어디서나 엽니다. 타이틀로 나가면 S01로 돌아갑니다.</div></div>'
 +'<div style="position:absolute;left:0;top:0;display:flex;gap:26px;font-size:16px"><div><b>혼자</b> S01, S02, S05</div><div><b>방장</b> S01, S02, S03, S05</div><div><b>참가자</b> 초대, S04, S03 또는 S05</div></div></div>')

# S01
men=[('이어하기','g'),('혼자 시작','s'),('협동 시작','s'),('설정','s'),('크레딧','s'),('종료','s')]
s=''.join(box(54,150+i*35,176,29,t,'bt '+c) for i,(t,c) in enumerate(men))
s+=box(54,44,420,90,'<div style="font:400 34px/1.15 Jua;color:#fff4d6;text-shadow:0 3px 0 #312119">관장님,<br><span style="color:#ffcc4e">내일 오픈인데요</span></div>','')
s+=box(242,150,196,48,'<b style="font-size:12.5px">박물관 1</b> &nbsp;협동<br>복원 31%, 12분 전','pn','padding:7px 11px')
s+=box(596,18,104,26,'한국어 ▾','pn','text-align:center;padding-top:5px')+box(560,376,142,18,'v0.1.0 (1fb4d2c)','','text-align:right;opacity:.85')
s+='<img class="a" src="img/rookie0.png" style="right:58px;bottom:34px;height:196px">'
s+=pin(1,30,40)+pin(2,218,142)+pin(3,430,142)+pin(4,43,212)+pin(5,585,10)+pin(6,582,360)
page(SAMP,'화면','S01 타이틀: 이어하기를 맨 위에 둔다','기준 화면은 1280 × 720이고, 지금 HUD와 같은 비율로 커집니다.',
 '<div style="width:720px;flex:none">'+screen('00-Lobby.jpg',s)+f'<div class="note" style="margin-top:18px">배경은 로비를 천천히 도는 카메라입니다. 저사양 설정에서는 멈춘 그림을 씁니다. {PR}</div></div>'
 +card('',tbl([['1','제목. 언어별 이미지가 아니라 <b>글자</b>로 표시'],['2','버튼 312 × 52, 간격 10. 처음 선택은 이어하기'],['3','마지막 박물관 정보. 저장이 없으면 2와 3을 숨기고 혼자 시작을 선택'],['4','Steam에 연결되지 않으면 협동 시작을 끄고 이유 표시'],['5','언어: 한국어, 简体中文, English. 처음에는 Steam 언어를 따름'],['6','버전과 커밋 번호. 오류 신고에 사용']],None,'sp')+f'<div style="font-size:15px;margin-top:8px;border-top:3px solid #f6bd3a;padding-top:9px"><b>조작</b> {PR}<br>위아래 이동, Enter 선택, Esc 뒤로<br><b>종료</b>는 한 번 더 확인합니다.</div>'))

# S02
def slot(x,name,kind,kc,pct,rows,sel):
    b='3px solid #ffcc4e' if sel else '2px solid #6a5a51'
    return box(x,86,200,214,f'<div style="font:400 17px Jua">{name} <span class="t {kc}" style="font-size:11px;padding:3px 7px 2px;margin-left:4px">{kind}</span></div><div style="height:7px;border-radius:4px;background:#5b4c45;margin:12px 0 5px"><div style="height:7px;border-radius:4px;width:{pct}%;background:#76e2b9"></div></div><b style="font-size:14px">복원 {pct}%</b><div style="margin-top:9px;line-height:1.75">{rows}</div>','pn',f'border:{b};padding:14px')
s=box(36,26,400,40,'<div style="font:400 25px Jua">어느 박물관을 열까요?</div>','')
s+=slot(36,'박물관 1','협동','pr',31,'코인 420<br>플레이 3시간 12분<br>강화 1회 60코인<br>마지막 12월 29일 21:40',1)
s+=slot(258,'박물관 2','혼자','no',4,'코인 130<br>플레이 25분<br>강화 1회 30코인<br>마지막 12월 27일 19:05',0)
s+=box(480,86,200,214,'<div style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;font:400 17px Jua;color:#d8c9b4"><div style="font-size:40px;line-height:1">+</div>새 박물관</div>','','border:2px dashed #a99a8e;border-radius:10px;background:rgba(49,35,31,.6)')
s+=box(36,340,110,36,'뒤로','bt s')+box(400,340,120,36,'삭제','bt s')+box(536,340,144,36,'열기','bt g')
s+=pin(1,150,76)+pin(2,24,140)+pin(3,24,222)+pin(4,470,76)+pin(5,390,328)
page(SAMP,'화면','S02 저장 슬롯: 협동을 연 박물관은 계속 60코인','혼자 싸게 강화한 뒤 친구를 부르는 방법을 막습니다.',
 '<div style="width:720px;flex:none">'+screen('00-Lobby.jpg',s)+f'<div class="note" style="margin-top:18px"><b>복원율</b> = (끼운 조각 + 끝낸 청소) ÷ 1,064. 끝나기 전에는 99%까지만 표시합니다.</div></div>'
 +card('',tbl([['1',f'한 번이라도 로비를 연 슬롯은 <b>협동</b>으로 바뀌고 되돌릴 수 없음 {PR}'],['2','복원율, 코인, 시간은 <code>SlotSummary</code>만 읽어 표시. 전체 저장은 열지 않음'],['3','현재 강화 비용을 항상 표시'],['4',f'칸은 3개. 빈칸은 새 박물관 {PR}'],['5','삭제는 이름을 보여 주고 2초 동안 누르기. 지운 파일은 백업 폴더에 1개 보관']],None,'sp')+f'<div style="font-size:15px;margin-top:8px;border-top:3px solid #f6bd3a;padding-top:9px"><b>혼자 슬롯으로 협동을 열 때</b><br>"이 박물관의 강화 비용이 앞으로 60코인이 됩니다. 친구와 함께 열까요?"<br><span class="mut">이미 올린 단계와 코인은 그대로 둡니다.</span></div>'))

# S03
cols=['#76e2b9','#ffcc4e','#f0875a','#a98be0']
def seat(i,name,st,stc,extra=''):
    x=30+i*167
    if not name:
        return box(x,84,154,196,'<div style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;font:400 15px Jua;color:#d8c9b4"><div style="font-size:34px;line-height:1.1">+</div>친구 초대</div>','','border:2px dashed #a99a8e;border-radius:10px;background:rgba(49,35,31,.6)')
    return box(x,84,154,196,f'<div style="height:8px;background:{cols[i]};border-radius:8px 8px 0 0"></div><img src="img/rookie{0 if i!=1 else 1}.png" style="display:block;height:84px;margin:12px auto 8px"><div style="text-align:center;font:400 15px Jua">{name}</div><div style="text-align:center;margin-top:5px"><span class="t" style="background:{stc};color:#312119;font-size:12px">{st}</span></div><div style="text-align:center;margin-top:7px;color:#d8c9b4">{extra}</div>','pn')
s=box(30,22,500,44,'<div style="font:400 23px Jua">박물관 1 <span style="font-size:14px;color:#76e2b9">복원 31%, 강화 1회 60코인</span></div>','')
s+=seat(0,'방장','방장','#ffcc4e','')+seat(1,'친구 A','준비 완료','#76e2b9','42ms')+seat(2,'친구 B','준비 중','#d8c9b4','88ms')+seat(3,None,'','')
s+=box(30,296,488,34,'친구 B를 기다리고 있어요. 준비하지 않은 사람이 있으면 시작할 수 없어요.','pn','padding:9px 13px')
s+=box(30,348,110,36,'나가기','bt s')+box(380,348,138,36,'친구 초대','bt')+box(534,348,154,36,'시작','bt off')
s+=pin(1,18,74)+pin(2,186,214)+pin(3,292,264)+pin(4,520,74)+pin(5,505,288)+pin(6,676,338)
page(SAMP,'화면','S03 로비: 모두 준비하면 방장이 시작한다','참가자에게는 시작 대신 준비 버튼이 보입니다.',
 '<div style="width:720px;flex:none">'+screen('00-Lobby.jpg',s)+f'<div class="note" style="margin-top:18px"><b>기준 색</b> 민트, 노랑, 주황, 보라. 모자와 이름표, 핑에 같은 색을 쓰고 1~4번 숫자도 함께 표시합니다. {PR}</div></div>'
 +card('',tbl([['1','자리 번호는 들어온 순서. 나갔다 와도 같은 번호를 줌'],['2','준비를 누를 때마다 전환. 연속 입력은 초당 5회까지'],['3','왕복 지연. 150ms 초과 노랑, 300ms 초과 빨강과 문구'],['4','Steam 초대 창을 엶. 최대 <b>4명</b>'],['5','지금 시작할 수 없는 이유를 한 문장으로 표시'],['6','참가자가 모두 준비하면 켜짐. 혼자 있어도 시작 가능']],None,'sp')+f'<div style="font-size:15px;margin-top:8px;border-top:3px solid #f6bd3a;padding-top:9px"><b>내보내기</b>는 방장만. 그 방이 닫힐 때까지 다시 못 들어옵니다. {PR}<br><b>방장이 나가면</b> 로비가 닫히고 모두 S01로 갑니다.</div>'))

# S06
s=box(250,12,220,304,'<div style="text-align:center;font:400 22px Jua;padding:18px 0 4px">잠깐 쉬는 중</div><div style="text-align:center;color:#76e2b9">동료는 계속 작업하고 있어요</div>','pn')
for i,(t,c) in enumerate([('계속하기','g'),('친구 초대','s'),('설정','s'),('처음부터 다시 시작','s'),('타이틀로 나가기','s')]):
    s+=box(272,84+i*45,176,36,t,'bt '+c,'' if c=='g' else 'background:#5b4c45;')
s+=pin(1,458,4)+pin(2,438,119)+pin(3,438,209)+pin(4,438,254)
page(SAMP,'화면','S06 Esc 메뉴: 재시작은 여기서만 한다','R키 재시작을 없애고, 실수로 모두의 진행을 지우지 못하게 합니다.',
 '<div style="width:720px;flex:none">'+screen('Room-10.jpg',s,'height:330px')+
 f'''<div class="row" style="margin-top:20px;gap:16px"><div class="card" style="box-shadow:none"><div class="in" style="padding:11px 16px;font-size:15px"><h3>재시작 확인 창</h3>"박물관 1을 처음부터 다시 시작할까요? 복원 31%와 420코인이 사라집니다."<br><b>2초 동안 눌러 다시 시작</b></div></div>
 <div class="card" style="box-shadow:none"><div class="in" style="padding:11px 16px;font-size:15px"><h3>Esc를 누를 때의 순서</h3>확인 창 닫기, 수첩 닫기, 메뉴 열기 순으로 하나만 처리. 컷신 중에도 메뉴를 열고, <b>건너뛰기 동의는 Space</b></div></div></div></div>'''
 +card('',tbl([['1',f'혼자면 시간이 멈추고, <b>협동이면 멈추지 않음</b> {PR}'],['2','방장에게만 표시. 4명이면 꺼짐'],['3',f'Esc 메뉴에서 재시작 {OK}<br>협동에서는 <b>방장만</b> {PR}<br>참가자에게는 이 버튼을 숨김'],['4','방장이 누르면 저장하고 모두 내보냄. 참가자가 누르면 혼자 나감']],None,'sp')
 +f'<div style="font-size:15px;margin-top:8px;border-top:3px solid #f6bd3a;padding-top:9px"><b>재시작하면</b>{ul("직전 저장을 백업 1개로 보관","모두 로딩 화면으로 이동","튜토리얼부터 시작, 슬롯 종류는 유지")}<b>지워야 할 기존 코드</b><br><code>MuseumGame.cs:108</code><br><code>MuseumHud.cs:110</code>의 문구</div>'))

# S05
def pr(y,c,n,p,t):return box(150,y,420,34,f'<div style="display:flex;align-items:center;gap:10px;height:100%;padding:0 12px"><span style="width:12px;height:12px;border-radius:50%;background:{c}"></span><b style="width:62px">{n}</b><div style="flex:1;height:8px;border-radius:4px;background:#5b4c45"><div style="height:8px;border-radius:4px;background:{c};width:{p}%"></div></div><span style="width:62px;text-align:right">{t}</span></div>','pn')
s=box(0,46,714,40,'<div style="text-align:center;font:400 25px Jua">10번 방 불을 켜는 중</div>','')+pr(112,cols[0],'방장',100,'준비됨')+pr(154,cols[1],'친구 A',72,'72%')+pr(196,cols[2],'친구 B',35,'35%')
s+=box(150,262,420,44,'<b style="color:#ffcc4e">알아 두세요</b>&nbsp; T를 누르면 놓친 조각이 원래 자리로 돌아와요.','pn','padding:13px 14px')
s+=pin(1,216,36)+pin(2,560,102)+pin(3,560,186)+pin(4,560,252)
page(SAMP,'화면','S05 로딩: 멈춘 것처럼 보이지 않게 한다','먼저 끝난 사람부터 들어가고, 느린 사람을 기다리지 않습니다.',
 '<div style="width:720px;flex:none">'+screen('Room-10.jpg',s,'height:340px')
 +f'<div class="card" style="margin-top:20px;box-shadow:none"><div class="in" style="padding:13px 18px"><h3 style="margin-bottom:9px">진행률 계산 {PR}</h3><div style="display:flex;border:2.5px solid #33231c;border-radius:9px;overflow:hidden;font-size:15px;text-align:center">'
 +''.join(f'<div style="flex:{w};background:{c};padding:6px 2px;line-height:1.3"><b>{n}</b><br>{min(w,10) if n=="배치" else w}%</div>' for n,w,c in (('상태 받기',20,'#8fdcbd'),('Hub 씬',30,'#f6bd3a'),('현재 방과 옆방',40,'#fbe3a4'),('배치',12,'#f0a27f')))
 +'</div><div class="mut" style="font-size:14.5px;margin-top:7px">상태는 받은 묶음의 비율, 방은 최대 3개의 평균으로 계산합니다.</div></div></div></div>'
 +card('',tbl([['1','지금 하는 일을 한 문장으로. 방 번호를 넣음'],['2','동료 진행률은 초당 최대 4회 전송'],['3','늦는 사람은 로딩이 끝나는 대로 합류'],['4','도움말은 6초마다 교체. 같은 말 반복 금지']],None,'sp')
 +f'<div style="font-size:15px;margin-top:8px;border-top:3px solid #f6bd3a;padding-top:9px"><b>시간 제한</b> {PR}{tbl([["첫 조작까지","목표 15초"],["안내 표시","20초가 지나면"],["실패 처리","60초가 지나면"]])}<b>실패하면</b> 올린 씬과 메시를 모두 내리고 S07을 엽니다. 저장은 바꾸지 않습니다.</div>'))
