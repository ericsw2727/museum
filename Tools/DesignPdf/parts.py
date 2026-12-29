"""PDF 쪽을 이루는 HTML 조각. 카드, 표, 화면 그림."""
AR='<svg class="ar" viewBox="0 0 34 28"><path d="M2 9H17V2L32 14L17 26V19H2Z" fill="#f6bd3a" stroke="#33231c" stroke-width="2.6" stroke-linejoin="round"/></svg>'
OK='<span class="t ok">확정</span>';PR='<span class="t pr">제안</span>';UN='<span class="t un">미정</span>';NO='<span class="t no">현재</span>'
pages=[]
def page(tabs,on,title,sub,body,foot=''):
    n=len(pages)+1
    if isinstance(tabs,str): nav=f'<span class="on">{tabs}</span>'
    else: nav='<i>▶</i>'.join(f'<span class="{"on" if t==on else ""}">{t}</span>' for t in tabs)
    pages.append(f'<section class="p"><div class="bar">{nav}<b>{n}</b></div><h1>{title}</h1><div class="sub">{sub}</div><div class="body">{body}</div>'+(f'<div class="foot">{foot}</div>' if foot else '')+'</section>')
def card(head,body,cls='',style=''):
    h=f'<div class="hd {cls}">{head}</div>' if head else ''
    return f'<div class="card" style="{style}">{h}<div class="in">{body}</div></div>'
def tbl(rows,head=None,cls=''):
    t=f'<table class="{cls}">'
    if head:t+='<tr>'+''.join(f'<th>{c}</th>' for c in head)+'</tr>'
    return t+''.join('<tr>'+''.join(f'<td>{c}</td>' for c in r)+'</tr>' for r in rows)+'</table>'
def ul(*a):return '<ul>'+''.join(f'<li>{x}</li>' for x in a)+'</ul>'
def pin(n,x,y):return f'<div class="pin" style="left:{x}px;top:{y}px">{n}</div>'
def box(x,y,w,h,c,cls='pn',st=''):return f'<div class="a {cls}" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;{st}">{c}</div>'
def screen(bg,inner,st=''):return f'<div class="scr" style="{st}"><div class="bg" style="background-image:url(img/b-{bg})"></div>{inner}</div>'
