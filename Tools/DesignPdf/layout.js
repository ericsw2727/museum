// 카드 높이를 재서 16:9 쪽에 차례로 놓고, 넘치는 표와 목록은 다음 쪽으로 나눈다.
// PARTS는 build.py가 앞에 붙인다.
(async()=>{await Promise.all([...document.fonts].map(f=>f.load()));await Promise.all([...document.images].map(i=>i.decode().catch(e=>{document.title+=' BADIMG '+i.src})));
const H=546,GAP=13,W=[584,1180],kids=[...document.querySelector('#flow').children],out=document.querySelector('#out');
let ch=null,pg=null,y=[0,0],secs=[],first=false,warn=[];
const el=(t,c,h)=>{const e=document.createElement(t);if(c)e.className=c;if(h!=null)e.innerHTML=h;return e};
function np(){const s=el('section','p');s.dataset.ch=ch.n;if(first){s.id='ch'+ch.n;}
 s.innerHTML='<div class="bar">'+PARTS.map((p,i)=>'<span class="'+(i==ch.p?'on':'')+'">'+p+'</span>').join('<i>▶</i>')+'<b></b></div><h1 style="font-size:32px;top:57px"><span class="h1n">'+ch.n+'</span>'+ch.t+'</h1><div class="sub2"></div>';
 pg=el('div','pg');s.append(pg);out.append(s);y=[0,0];secs=[];pg.secs=secs;first=false}
function mk(src,cont,w){const c=el('div','card'+(src.classList.contains('goal')?' goal2':''));c.style.width=W[w]+'px';const t=src.dataset.t;if(t){c.append(el('div','hd '+src.dataset.c,t+(cont?' <span style="font-size:14px;opacity:.75">이어서</span>':'')))}const i=el('div','in');c.append(i);return [c,i]}
function put(c,x,top){c.style.left=x+'px';c.style.top=top+'px'}
function note(t){t=(t||'').replace(/&.*?;/g,'');if(t&&!secs.includes(t))secs.push(t);pg.parentNode.querySelector('.sub2').textContent=secs.slice(0,6).join('  ·  ').replace(/  ·  /g,', ')}
function fill(src,nodes,cont,w,avail,x,top){ // 들어가는 만큼 채우고 남은 노드를 돌려준다
 const [c,i]=mk(src,cont,w);pg.append(c);put(c,x,top);let rest=[];
 for(let k=0;k<nodes.length;k++){const n=nodes[k];i.append(n);if(c.offsetHeight<=avail)continue;
  if(n.tagName=='TABLE'||n.tagName=='UL'){const body=n.tagName=='TABLE'?n.tBodies[0]:n,rows=[...body.children],clone=n.cloneNode(true),cb=n.tagName=='TABLE'?clone.tBodies[0]:clone;cb.innerHTML='';
   while(body.children.length&&c.offsetHeight>avail)cb.prepend(body.lastElementChild);
   if(body.children.length==1&&rows.length>2){cb.prepend(body.lastElementChild)}
   if(cb.children.length==1&&rows.length>3&&body.children.length>2)cb.prepend(body.lastElementChild);
   if(!body.children.length)n.remove();rest=[clone,...nodes.slice(k+1)]}
  else{n.remove();rest=nodes.slice(k)}
  while(rest.length&&i.lastElementChild&&i.lastElementChild.tagName=='P'&&(i.children.length>1||true)&&rest[0].tagName!='P'){const p=i.lastElementChild;p.remove();rest.unshift(p)}
  break}
 if(!i.children.length){c.remove();return [null,rest.length?rest:nodes]}
 return [c,rest]}
for(let a=0;a<kids.length;a++){const q=e=>e&&e.classList.contains('src')&&e.dataset.w=='0';if(q(kids[a])&&!q(kids[a-1])){let b=a;while(q(kids[b]))b++;if(b-a==1&&!kids[a].querySelector('.shot'))kids[a].dataset.w='1'}}
for(const k of kids){
 if(k.className=='chap'){ch={n:k.dataset.n,t:k.dataset.t,p:+k.dataset.p};pg=null;first=true;continue}
 if(k.className=='brk'){pg=null;continue}
 if(k.tagName=='SECTION'){if(k.dataset.fixed)k.dataset.ch=ch.n;out.append(k);pg=null;continue}
 if(!pg)np();
 const w=+k.dataset.w,nodes0=[...k.children];let nodes=nodes0,cont=false,guard=0;
 while(nodes.length){if(++guard>40){warn.push('loop '+ch.n+' '+k.dataset.t);break}
  let x=0,top;
  if(w){top=Math.max(...y)}else{const c=y[0]<=y[1]?0:1;top=y[c];x=c*(W[0]+12)}
  const avail=H-top;
  const [m,i]=mk(k,cont,w);pg.append(m);put(m,x,top);nodes.forEach(n=>i.append(n));const h=m.offsetHeight;m.remove();
  if(h<=avail){pg.append(m);if(w)y=[top+h+GAP,top+h+GAP];else y[x?1:0]=top+h+GAP;note(k.dataset.t);break}
  if((avail<150&&top>0)||(top>0&&h<=H&&(h<=250||h-avail<60&&avail<260))){np();continue}
  const [c,rest]=fill(k,nodes,cont,w,avail,x,top);
  if(!c){nodes=rest;if(top==0){warn.push('too tall '+ch.n+' '+k.dataset.t);break}np();continue}
  const hh=c.offsetHeight;if(hh>avail)warn.push('over '+ch.n+' '+k.dataset.t+' '+hh+'>'+avail);
  if(w)y=[top+hh+GAP,top+hh+GAP];else y[x?1:0]=top+hh+GAP;note(k.dataset.t);nodes=rest;cont=true;
  if(w||Math.min(...y)>H-150)np()}
}
document.querySelector('#flow').remove();
out.querySelectorAll('.pg').forEach(p=>{if(!p.children.length)p.parentNode.remove()});
const ps=[...document.querySelectorAll('.p')];ps.forEach((p,i)=>{const b=p.querySelector('.bar b');if(b)b.textContent=i+1});
document.querySelectorAll('[data-ch]').forEach(e=>{if(e.tagName=='EM'){const t=document.getElementById('ch'+e.dataset.ch);e.textContent=ps.indexOf(t)+1}});
ps.forEach((p,i)=>{p.querySelectorAll('.card,.fb,.pn,.bt,td,th').forEach(e=>{if(e.scrollWidth>e.clientWidth+2||(e.scrollHeight>e.clientHeight+3&&!e.matches('td,th')))warn.push('clip p'+(i+1)+' '+e.className+' '+e.textContent.slice(0,40)+' '+e.scrollWidth+'/'+e.clientWidth+' '+e.scrollHeight+'/'+e.clientHeight)})});
const fillr=ps.map((p,i)=>{const g=p.querySelector('.pg');return g?[i+1,Math.max(...[...g.children].map(c=>c.offsetTop+c.offsetHeight))]:null}).filter(x=>x&&x[1]<230);
const info=el('script');info.id='info';info.type='application/json';info.textContent=JSON.stringify({n:ps.length,warn,fill:fillr,ch:ps.map(p=>p.id.startsWith('ch')?p.id.slice(2):''),part:ps.map(p=>p.dataset.part||''),sub:ps.map(p=>(p.querySelector('.sub2')||{}).textContent||'')});document.body.append(info);
})().catch(e=>{const i=document.createElement('pre');i.id='err';i.textContent=e.stack;document.body.append(i)})