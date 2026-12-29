"""Docs/Design의 md 34개로 팀원용 PDF를 만든다. 사용법은 같은 폴더의 README.md."""
import argparse
import datetime
import hashlib
import html as H
import json
import os
import pathlib
import re
import shutil
import subprocess
import sys
import unicodedata

if sys.version_info < (3, 12):
    sys.exit('Python 3.12 이상이 필요합니다. 지금 버전: ' + sys.version.split()[0])
try:
    import pymupdf
except ImportError:
    sys.exit('PyMuPDF가 없습니다. 먼저 실행하세요: python -m pip install pymupdf')

sys.stdout.reconfigure(encoding='utf-8')
P = pathlib.Path(__file__).resolve().parent
ROOT = P.parents[1]
D = ROOT / 'Docs/Design'
OUT = P / 'out'
TARGET = ROOT / 'Docs/Museum_Detailed_Design_KO.pdf'

import start_screens
from figures import F, IMG
from parts import *

HAND = pages[:]  # start_screens가 만든 09장 화면 여섯 쪽
pages.clear()
README = (D / 'README.md').read_text(encoding='utf-8')
CODE = re.search(r'^\| 코드 기준 \| (.+?) \|', README, re.M)[1].replace('`', '')
TODAY = datetime.date.today().isoformat()
problems = []


def find_browser():
    names = [os.environ.get('BROWSER_PATH')]
    for base in ('ProgramFiles(x86)', 'ProgramFiles', 'LOCALAPPDATA'):
        if os.environ.get(base):
            names += [os.path.join(os.environ[base], x) for x in (r'Microsoft\Edge\Application\msedge.exe', r'Google\Chrome\Application\chrome.exe')]
    names += ['/Applications/Google Chrome.app/Contents/MacOS/Google Chrome', '/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge']
    names += [shutil.which(x) for x in ('msedge', 'google-chrome', 'chromium', 'chrome')]
    for n in names:
        if n and pathlib.Path(n).is_file():
            return n
    sys.exit('Edge나 Chrome을 찾지 못했습니다. BROWSER_PATH에 실행 파일 경로를 넣으세요.')


def font_css():
    face = lambda name, f, w: f'@font-face{{font-family:{name};src:url("{f.as_uri()}");font-weight:{w}}}\n'
    dirs = [P / 'fonts', pathlib.Path(os.environ.get('WINDIR', 'C:/Windows')) / 'Fonts',
            pathlib.Path(os.environ.get('LOCALAPPDATA', '.')) / 'Microsoft/Windows/Fonts', pathlib.Path.home() / 'Library/Fonts']
    css = face('Jua', P / 'fonts/Jua-Regular.ttf', 400)
    for d in dirs:
        r, b = d / 'NotoSansKR-Regular.ttf', d / 'NotoSansKR-Bold.ttf'
        if r.is_file() and b.is_file():
            return css + face('NK', r, 400) + face('NK', b, 700)
    for d in dirs:
        for n in ('NotoSansKR-VF.ttf', 'NotoSansKR-VariableFont_wght.ttf', 'NotoSansKR[wght].ttf'):
            if (d / n).is_file():
                return css + face('NK', d / n, '100 900')
    sys.exit('Noto Sans KR 글꼴이 없습니다. https://fonts.google.com/noto/specimen/Noto+Sans+KR 에서 받아 설치하거나 Tools/DesignPdf/fonts에 넣으세요.')


# ---- md를 HTML 조각으로 바꾼다
TITLE='관장님, 내일 오픈인데요 - 상세 기획서'
HAND_MD=re.compile(r'### S0[12356] .*?(?=### S0|\n## )',re.S)  # start_screens.py가 직접 그리는 화면
PARTS=['기준','플레이','화면','세계','표현','시스템','제작']
FULL=['1부 기준','2부 플레이','3부 화면','4부 세계','5부 표현','6부 시스템','7부 제작과 출시']
SP=[range(1,4),range(4,9),range(9,14),range(14,19),range(19,24),range(24,31),range(31,35)]
desc={m[1]:(m[2],m[3]) for m in re.finditer(r'^\| (\d\d) \| (.+?) \| (.+?) \|',README,re.M)}
TAG={'현재':'no','확정':'ok','제안':'pr','미정':'un'}
def inl(s):
    out=[]
    for i,x in enumerate(re.split(r'(`[^`]+`)',s)):
        if i%2:
            c=x[1:-1];out.append(f'<span class="t {TAG[c]}">{c}</span>' if c in TAG else f'<code>{H.escape(c)}</code>')
        else:
            x=H.escape(x,quote=False)
            def lk(m):
                n=re.match(r'(\d\d)-',m[2]);return f'<a href="#ch{n[1]}">{m[1]}</a>' if n else m[1]
            x=re.sub(r'\[([^\]]+)\]\(([^)]+)\)',lk,x);x=re.sub(r'\*\*(.+?)\*\*',r'<b>\1</b>',x);x=re.sub(r'([\u4e00-\u9fff][\u4e00-\u9fff，。！？、 ]*)',r'<span class="zh">\1</span>',x);out.append(x)
    return ''.join(out)
plain=lambda s:re.sub(r'<[^>]+>','',inl(s))
def cells(l):return [c.strip() for c in l.strip()[1:-1].split(' | ')] if ' | ' in l else [l.strip()[1:-1].strip()]
def blocks(lines):
    i=0;o=[]   # (html,wide)
    while i<len(lines):
        l=lines[i]
        if not l.strip(): i+=1;continue
        if l.startswith('```'):
            j=i+1
            while not lines[j].startswith('```'): j+=1
            c=lines[i+1:j];w=max(len(x) for x in c)>58;o.append((f'<pre>{H.escape(chr(10).join(c))}</pre>',w));i=j+1;continue
        m=re.match(r'<!-- (fig|img):(.+?) -->',l)
        if m:
            if m[1]=='fig': o.append((F[m[2]],2))
            else:
                k,c=m[2].split('|');o.append((('IMG',IMG[k],c),0))
            i+=1;continue
        if l.startswith('|'):
            j=i
            while j<len(lines) and lines[j].startswith('|'): j+=1
            rows=[[c.strip() for c in re.split(r'(?<!\\)\|',r.strip()[1:-1])] for r in lines[i:j]]
            al=['ra' if x.endswith('-:') else '' for x in rows[1]];hd=rows[0];bd=rows[2:]
            n=len(hd);mx=[max(len(plain(r[k])) for r in [hd]+bd) for k in range(n)]
            avg=sum(sum(min(len(plain(c)),200) for c in r) for r in bd)/len(bd)
            tot=sum(min(max(m,3),30) for m in mx)
            wide=n>=5 or (n==4 and tot>42) or (n==3 and avg>80)
            nw=[mx[k]<=(16 if k==0 else 9) or (al[k]=='ra' and mx[k]<14) for k in range(n)]
            td=lambda t,c,k:f'<{t} class="{al[k]}{" nw" if nw[k] else ""}">{inl(c)}</{t}>'
            hdr='' if all(not h for h in hd) else '<thead><tr>'+''.join(td('th',c,k) for k,c in enumerate(hd))+'</tr></thead>'
            o.append(('<table>'+hdr+'<tbody>'+''.join('<tr>'+''.join(td('td',c,k) for k,c in enumerate(r))+'</tr>' for r in bd)+'</tbody></table>',wide));i=j;continue
        if re.match(r'(- |\d+\. )',l):
            j=i;num=l[0]!='-';it=[]
            while j<len(lines) and re.match(r'(- |\d+\. )',lines[j]): it.append(re.sub(r'^(- |\d+\. )','',lines[j]));j+=1
            o.append((f'<ul class="{"ol" if num else ""}">'+''.join(f'<li>{(str(k+1)+". ") if num else ""}{inl(x)}</li>' for k,x in enumerate(it))+'</ul>',False));i=j;continue
        if l.startswith('>'):
            o.append((f'<div class="note">{inl(l[1:].strip())}</div>',False));i+=1;continue
        o.append((f'<p>{inl(l)}</p>',False));i+=1
    return o
def color(t):
    for k,c in (('현재 상태','b'),('예외','r'),('협동','v'),('작업 카드','y'),('규칙','y'),('수치','y')):
        if k in t:return c
    return ''
flow=[]
def srccard(title,bl,cl):
    imgs=[x for x in bl if isinstance(x[0],tuple)];bl=[x for x in bl if not isinstance(x[0],tuple)]
    if bl:
        w=any(x[1] for x in bl)
        # 넓은 표 앞뒤의 짧은 글은 함께, 표가 둘 이상이고 너비가 다르면 나눈다
        groups=[];cur=[]
        tabs=[x for x in bl if x[0].startswith('<table')]
        if len({bool(x[1]) for x in tabs})>1:
            for x in bl:
                if x[0].startswith('<table') and any(y[0].startswith('<table') for y in cur) : groups.append(cur);cur=[]
                cur.append(x)
            groups.append(cur)
        else: groups=[bl]
        for k,g in enumerate(groups):
            flow.append(f'<div class="src" data-w="{int(any(x[1] for x in g))}" data-c="{cl}" data-t="{H.escape(title)}">'+''.join(x[0] for x in g)+'</div>')
    if len(imgs)>1:
        flow.append(f'<div class="src" data-w="1" data-c="b" data-t="지금 화면"><div class="shots">'+''.join(f'<div>{H.escape(c.replace("지금 화면: ",""))}<img class="shot" src="img/{f}"></div>' for (_,f,c),_w in imgs)+'</div></div>')
    else:
      for (_,f,c),_w in imgs: flow.append(f'<div class="src" data-w="0" data-c="b" data-t="{H.escape(c)}"><img class="shot" src="img/{f}"></div>')
# ---- front
pages.append(f'''<section class="p" style="background:#0f4a47;color:#fff"><div style="position:absolute;left:552px;top:0;width:8px;height:720px;background:#f6bd3a"></div><div style="position:absolute;left:560px;top:0;width:720px;height:720px;background:url(img/cover.jpeg) 38% 50%/auto 720px"></div>
<div style="position:absolute;left:56px;top:62px;font:400 21px Jua;color:#8fdcbd">관장님, 내일 오픈인데요</div><div style="position:absolute;left:56px;top:196px;font:400 76px/1.17 Jua">상세 기획서</div>
<div style="position:absolute;left:56px;top:316px;font-size:22px;line-height:1.6">혼자 또는 친구 넷이서 함께하는<br>박물관 복원 게임의 설계와 제작 순서</div><div style="position:absolute;left:56px;bottom:36px;font-size:17px;color:#b7d3cc">팀 검토용 초안<br>{TODAY}, 코드 기준 {CODE}</div></section>''')
page('시작하기','','이 문서를 읽는 방법','AI용 원본은 Docs/Design 폴더에 있고, 이 PDF는 그 파일에서 만들었습니다. 내용이 같습니다.',
 f'''<div style="display:flex;flex-direction:column;gap:18px;width:100%"><div class="row" style="flex:1">
 {card('정해진 방향',tbl([['인원','혼자 또는 친구 2~4명 협동'],['판정','방장 PC. 우리 서버와 DB는 없음'],['연결','Steam 친구 초대. 소통은 핑'],['Steam','도전과제, Steam Cloud'],['언어','한국어, 중국어, 영어'],['컷신','전원 동의해야 건너뜀'],['재시작','R키를 없애고 Esc 메뉴에서'],['강화','협동 1회 60코인. 임시값']]))}
 {card('상태 표시',f'<p style="margin-bottom:12px">규칙과 숫자에 붙어 있습니다.</p><p style="line-height:2.3">{NO} 지금 코드에 있음<br>{OK} 팀이 결정함<br>{PR} 임시로 정한 값. 바꿀 수 있음<br>{UN} 아직 정하지 않음</p><div class="note" style="margin-top:14px">제안은 검토가 필요합니다. 다른 의견이 있으면 장 번호와 함께 알려 주세요.</div>','y')}
 {card('먼저 읽을 곳',tbl([['모두','01, 03, 31장'],['기획','04~08장'],['화면','09~13장, 23장'],['월드, 그림','14~20장, 22장'],['소리','21장'],['클라이언트','24, 26, 29장'],['네트워크','09, 25, 28장'],['출시','32~34장']]),'b')}
 </div><div class="note">작업은 한 번에 한 명이 합니다. 시작하기 전에 <code>Docs/Handoff/CURRENT.md</code>의 담당자를 확인하세요.</div></div>''')
def toc(sel,sub):
    o=''
    for k in sel:
        r=''.join(f'<a class="ch" href="#ch{n:02}"><b>{n:02}</b><div><strong>{desc[f"{n:02}"][0]}</strong>{inl(desc[f"{n:02}"][1])}</div><em data-ch="{n:02}"></em></a>' for n in SP[k])
        o+=card(FULL[k],r,['','y','r','b','v','','y'][k])
    page('목차','','전체 목차',sub,f'<div style="display:flex;gap:18px;width:100%">{o}</div>')
toc([0,1,2,3],'게임, 화면, 세계');toc([4,5,6],'표현, 시스템, 제작과 출시')
req=[('씬','14'),('게임 UI','10, 11'),('플레이어','17'),('허브','15'),('탭','11'),('멀티 UI','09, 10'),('게임 시작 UI','09'),('로딩 UI','09, 13'),('맵','15, 16'),('렌더링','19'),('객체 구현','18'),('이펙트','20'),('사운드','21'),('최적화','29'),('보안','28'),('DB','26, 30'),('백엔드','30'),('서버 구성','25, 30')]
add=[('Esc 재시작','09, 12'),('컷신 전원 동의','05'),('핑','10'),('도전과제','27'),('Steam Cloud','26'),('충돌 방지','31'),('3개 언어','23'),('60코인 강화','07'),('통계, 개인정보','33'),('Steam 출시','34')]
def chips(q):return '<div style="display:grid;grid-template-columns:repeat(5,1fr);gap:10px 12px">'+''.join(f'<div class="chip"><b>{x}</b><span>'+', '.join(f'<a href="#ch{z}">{z}</a>' for z in y.split(', '))+'장</span></div>' for x,y in q)+'</div>'
page('찾아보기','','찾는 내용이 있는 장','장 번호를 누르면 그 장으로 이동합니다.',f'<div style="display:flex;flex-direction:column;gap:20px;width:100%">{card("구현 항목 18개",chips(req),"","flex:none")}{card("추가로 정한 항목 10개",chips(add),"y","flex:none")}</div>')
flow+=pages;pages.clear()
FILES={f.name[:2]:f for f in sorted(D.glob('[0-9][0-9]-*.md'))}
if len(FILES)!=34:sys.exit(f'Docs/Design에 장 파일이 34개여야 합니다. 지금 {len(FILES)}개. 장을 늘리면 SP의 범위와 이 숫자도 고치세요.')
for k in range(7):
    items=''.join(f'<a href="#ch{n:02}" style="display:flex;gap:18px;align-items:baseline;padding:9px 0;border-bottom:1.5px solid #2f6b64;color:#fff;text-decoration:none"><b style="font:400 24px Jua;color:#f6bd3a;width:36px">{n:02}</b><span style="font:400 23px Jua">{desc[f"{n:02}"][0]}</span><em data-ch="{n:02}" style="margin-left:auto;font-style:normal;color:#8fdcbd"></em></a>' for n in SP[k])
    flow.append(f'<section class="p" data-part="{FULL[k]}" style="background:#0f4a47;color:#fff"><div style="position:absolute;left:432px;top:0;width:8px;height:720px;background:#f6bd3a"></div><div style="position:absolute;left:56px;top:210px;font:400 30px Jua;color:#8fdcbd">{k+1}부</div><div style="position:absolute;left:56px;top:252px;width:350px;font:400 60px/1.15 Jua">{FULL[k][3:]}</div><img src="img/rookie{k%3}.png" style="position:absolute;left:56px;bottom:44px;height:150px"><div style="position:absolute;left:500px;right:70px;top:50%;transform:translateY(-50%)">{items}</div></section>')
    for n in SP[k]:
        md=FILES[f'{n:02}'].read_text(encoding='utf-8');title=md.split('\n')[0].split('장. ',1)[1]
        body=re.split(r'^## ',md,flags=re.M)
        flow.append(f'<div class="chap" data-n="{n:02}" data-t="{title}" data-p="{k}"></div>')
        for sec in body[1:]:
            ls=sec.split('\n');h=re.sub(r'^\d+\. ','',ls[0]);h=plain(h)
            subs=re.split(r'^### ',sec[len(ls[0])+1:],flags=re.M)
            if n==9 and h=='화면':
                lead,rest=subs[0],{s.split('\n')[0]:s for s in subs[1:]}
                srccard('화면 목록',blocks(lead.split('\n')),'')
                for name,s in rest.items():
                    if name[:3] in('S04','S07'): srccard(name,blocks(s.split('\n')[1:]),'r' if name[:3]=='S07' else '')
                flow.append('<div class="brk"></div>');flow+=[p.replace('<section class="p"','<section class="p" data-fixed="1"',1) for p in HAND]
                continue
            if h=='목적': flow.append(f'<div class="src goal" data-w="1" data-c="" data-t="">'+''.join(x[0] for x in blocks(subs[0].split('\n')))+'</div>');continue
            srccard(h,blocks(subs[0].split('\n')),color(h))
            for s in subs[1:]:
                sl=s.split('\n');srccard(plain(sl[0]),blocks(sl[1:]),color(sl[0]) or color(h))


def missing_text(pdf, starts):
    """md의 표 칸, 문장, 목록이 PDF에 모두 있는지 본다."""
    squash = lambda s: re.sub(r'[\s`*▶]', '', unicodedata.normalize('NFKC', s))
    total, lost = 0, []
    for (a, c), (b, _) in zip(starts, starts[1:] + [(len(pdf), '')]):
        text = squash(''.join(pdf[i].get_text() for i in range(a, b)))
        md = FILES[c].read_text(encoding='utf-8')
        md = md[md.index('\n## '):]
        if c == '09':  # 직접 그린 화면은 SYNCED로 따로 확인한다
            md = re.sub(HAND_MD, '', md)
        lines, code = md.split('\n'), False
        for k, l in enumerate(lines):
            if l.startswith('```'):
                code = not code
                continue
            if not l.strip() or l.startswith('<!--') or re.match(r'^\|[-:| ]+\|$', l) or re.match(r'#+ (\d+\. )?목적$', l):
                continue
            if l.startswith('## ') and next((x for x in lines[k + 1:] if x.strip()), '').startswith('### '):
                continue  # 바로 소제목이 나오는 큰 제목은 PDF에 따로 쓰지 않는다
            if not code:
                l = re.sub(r'\[([^\]]+)\]\([^)]+\)', r'\1', l)
            for part in l.strip('|').split('|') if l.startswith('|') else [re.sub(r'^(#+ (\d+\. )?|- |> |\d+\. )', '', l)]:
                total += 1
                # 칸 안에서 줄이 나뉘면 순서가 섞일 수 있어 낱말로 한 번 더 본다
                if squash(part) not in text and not all(squash(w) in text for w in part.split()):
                    lost.append(f'{c}장: PDF에 없는 글: {part.strip()[:80]}')
    return total, lost


def main():
    ap = argparse.ArgumentParser(description='Docs/Design의 md로 팀원용 PDF를 만든다')
    ap.add_argument('--draft', action='store_true', help='Docs의 PDF를 바꾸지 않고 out 폴더에만 만든다')
    ap.add_argument('--preview', action='store_true', help='9쪽씩 묶은 확인용 그림을 out/preview에 만든다')
    args = ap.parse_args()
    OUT.mkdir(exist_ok=True)

    digest = hashlib.sha256(''.join(re.findall(HAND_MD, FILES['09'].read_text(encoding='utf-8'))).encode()).hexdigest()[:12]
    if digest != start_screens.SYNCED:
        problems.append(f"09장 화면 글이 바뀌었습니다. start_screens.py의 그림과 글을 맞춘 뒤 SYNCED를 '{digest}'로 바꾸세요")

    css = font_css() + (P / 'style.css').read_text(encoding='utf-8')
    js = f'const PARTS={json.dumps(PARTS, ensure_ascii=False)};\n' + (P / 'layout.js').read_text(encoding='utf-8')
    body = '\n'.join(flow).replace('"img/', '"../img/').replace('url(img/', 'url(../img/')
    page_html = OUT / 'design.html'
    page_html.write_text(f'<!doctype html><html lang="ko"><head><meta charset="utf-8"><title>{TITLE}</title><style>{css}</style></head>'
                         f'<body><div id="flow">{body}</div><div id="out"></div><script>{js}</script></body></html>', encoding='utf-8')

    raw, final = OUT / 'raw.pdf', OUT / 'design.pdf'
    raw.unlink(missing_ok=True)
    exe = find_browser()

    def browse(page, *opt):
        return subprocess.run([exe, '--headless=new', '--disable-gpu', f'--user-data-dir={OUT / "browser"}', '--allow-file-access-from-files',
                               '--virtual-time-budget=60000', *opt, page.as_uri()], check=True, capture_output=True, timeout=300).stdout

    dom = browse(page_html, '--dump-dom').decode('utf-8', 'replace').replace('\r', '')
    m = re.search(r'<script id="info"[^>]*>(.*?)</script>', dom, re.S)
    if not m:
        err = re.search(r'<pre id="err">(.*?)</pre>', dom, re.S)
        sys.exit('쪽 배치에 실패했습니다.\n' + (err[1] if err else dom[-400:]))
    info = json.loads(m[1])
    problems.extend('배치: ' + w for w in info['warn'])
    problems.extend('그림을 열지 못함: ' + x for x in re.findall(r'BADIMG (\S+)', dom[:20000].split('</title>')[0]))

    # 배치가 끝난 화면을 스크립트 없이 저장해 인쇄한다. 배치 도중에 인쇄되는 일을 막는다.
    done_html = OUT / 'design-pages.html'
    done_html.write_text(re.sub(r'<script.*?</script>', '', dom, flags=re.S), encoding='utf-8', newline='\n')
    browse(done_html, '--no-pdf-header-footer', f'--print-to-pdf={raw}')
    pdf = pymupdf.open(raw)
    if len(pdf) != info['n']:
        sys.exit(f'인쇄가 잘못됐습니다. 배치는 {info["n"]}쪽인데 PDF는 {len(pdf)}쪽입니다. 다시 실행하세요.')
    toc = [[1, '표지', 1], [1, '목차', 3]]
    for i, (c, p) in enumerate(zip(info['ch'], info['part'])):
        if p:
            toc.append([1, p, i + 1])
        if c:
            toc.append([2, f'{c}장 {desc[c][0]}', i + 1])
    pdf.set_toc(toc)
    pdf.set_metadata({'title': TITLE, 'author': '', 'subject': f'팀 검토용 초안 {TODAY}'})
    pdf.save(final, garbage=4, deflate=True)

    total, lost = missing_text(pdf, [(i, c) for i, c in enumerate(info['ch']) if c])
    problems.extend(lost)
    print(f'{len(pdf)}쪽, {final.stat().st_size / 1e6:.1f}MB, 글 {total}곳 대조, 문제 {len(problems)}건')
    for x in problems:
        print(' -', x)

    if args.preview:
        folder = OUT / 'preview'
        shutil.rmtree(folder, ignore_errors=True)
        folder.mkdir()
        for k in range(0, len(pdf), 9):
            sheet = pymupdf.open()
            s = sheet.new_page(width=1920, height=1080)
            for j in range(k, min(k + 9, len(pdf))):
                x, y = (j - k) % 3 * 640, (j - k) // 3 * 360
                s.show_pdf_page(pymupdf.Rect(x, y, x + 638, y + 359), pdf, j)
            s.get_pixmap(dpi=72).save(folder / f'{k + 1:03}-{min(k + 9, len(pdf)):03}.png')
        print('확인용 그림:', folder)

    if problems:
        print('문제가 있어 Docs의 PDF는 바꾸지 않았습니다. 결과:', final)
        return 1
    if args.draft:
        print('초안:', final)
    else:
        shutil.copyfile(final, TARGET)
        print('완성:', TARGET)
    return 0


if __name__ == '__main__':
    sys.exit(main())
