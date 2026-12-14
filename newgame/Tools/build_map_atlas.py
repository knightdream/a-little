import json,base64,struct
from pathlib import Path
repo = Path(__file__).resolve().parents[2]
root = repo / 'newgame/Assets/Resources/CaveStory'
g=[
['起点与最初的洞窟','从小房间跳上高处的门。洞窟下方通往隐居处，拿到北极星后折返。',[12,13,90]],
['咪咪卡村落','中央空地把上下几层房屋串在一起。亚瑟的家是之后多次返回的传送枢纽。',[11,14,15,16,17,19,20,1,24,83]],
['蛋之回廊','300 格长的横向走廊。上下两层之间穿插巨蛋，监视室和蛋内部独立成图。',[2,22,4,5,23,3,21]],
['草丛区','几处建筑散布在长草地上。寻找炸药材料时，要在房屋、电源室和仓库之间往返。',[6,7,8,25,26,27,28,30,18]],
['砂区','横向长图中叠着上下通路，收容所、珍卡的家与仓库分别通往独立房间。',[10,29,32,33,34,36,35,37]],
['迷宫','从竖井开始，穿过横向通道与营地，再进入有多层折返路线的迷宫 M。',[45,9,38,39,40,41,42,43,44]],
['核心与水路','核心战场相对开阔。进入水路后，路线沿水流转弯，途中有救援分支。',[48,46,47,73,31]],
['重返回廊与外壁','对比 #02 与 #49 可以看到回廊崩坏后的变化。走到尽头可选择离开，继续则沿外壁向上攀登。',[53,49,50,51,52,54,69,94,55]],
['大农场与终局','大农场（种植园）是多层任务区。火箭通向最后的洞窟，普通版与里版在天台汇合，再进入连续战场。',[56,59,60,57,61,58,63,67,62,66,64,65,68,70,79]],
['隐藏路线 · 圣域','满足救援条件后从装配小屋进入。第一层向下，二、三层横穿，最后通往封印之间。',[80,81,82,84,85,86,88,87,92]],
['附录 · 演出与占位','开场、结局、片尾等专用场景。部分画面依靠脚本或角色绘制，静态地形可能为空。',[72,71,74,75,76,77,78,89,91,93,0]]]
assert sorted(i for _,_,ids in g for i in ids)==list(range(95))
names={a['key']:a['value'] for a in json.loads((root/'Chinese.json').read_text())['stages']}
def b(p):return base64.b64encode((root/p).read_bytes()).decode()
m=json.loads((root/'StageCatalog.json').read_text())['stages']
imgs={'Items':b('Items.png'),'Caret':b('Caret.png')}
for s in m:
 k=s['map'];t=s['tileset'];bg=s['background']
 d=(root/f'Maps/{k}.bytes').read_bytes()
 w,h=struct.unpack('<HH',d[4:8]);assert len(d)==8+w*h
 s.update(w=w,h=h,n={0:'占位',72:'开场'}.get(s['id'],names.get(k) or k),tiles=base64.b64encode(d[8:]).decode(),attr=b(f'Tilesets/{t}.bytes'))
 imgs['t'+t]=b(f'Tilesets/{t}.png');imgs['b'+bg]=b(f'Backgrounds/{bg}.png')
html="""<!DOCTYPE html><html lang="zh-CN"><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>洞窟物语 · 地图图册</title>
<style>
*{box-sizing:border-box}body{background:#0a101b;color:#eef4fc;font:16px/1.55 system-ui;margin:3% auto;padding:0 3%;max-width:1480px}h1{margin:6px 0;font-size:32px}small,b{color:#7fe6ce;font:600 14px monospace}p{color:#adc1d7;margin:5px 0 20px}main{display:grid;grid-template-columns:repeat(3,1fr);gap:15px}button,select{color:inherit;background:#141f31;border:1px solid #304058;border-radius:9px;padding:9px 13px;font:inherit;cursor:pointer}button:hover{border-color:#7fe6ce}article{background:#141f31;border:1px solid #283953;overflow:hidden;border-radius:12px}article button{display:block;text-align:left;width:100%;border:0;background:none}h2{margin:2px 0;font-size:19px}article p{margin:0;padding:0 14px 10px;font-size:14px}canvas{display:block;image-rendering:pixelated}article canvas{background:#050911;width:100%;height:178px;object-fit:contain}summary{cursor:pointer;color:#82e8d1;padding:7px 14px;border-top:1px solid #283953}details button{font-size:14px;padding:5px 14px}details button:hover{background:#223653}dialog{width:96vw;max-width:none;background:#101a2b;color:white;border:1px solid #415776;border-radius:14px;padding:12px}dialog::backdrop{background:#030811e6}#pan{display:flex;overflow:auto;height:72vh;background:#050811;touch-action:pan-x pan-y;cursor:grab}#pan canvas{margin:auto;flex:none}nav{display:flex;gap:8px;flex-wrap:wrap;align-items:center;margin:8px 0}select{max-width:95%}nav span{margin-right:auto}footer{color:#9aafc7;margin-top:24px} @media(max-width:980px){main{grid-template-columns:1fr 1fr}}@media(max-width:650px){main{grid-template-columns:1fr}body{font-size:14px}h1{font-size:25px}#pan{height:60vh}}
</style>
<small> A LITTLE　 /　 UNITY　 ·　 00 — 94 </small><h1>洞窟物语　地图图册</h1>
<p>按探索顺序整理为 9 章主线 ＋ 隐藏圣域。点击地图放大，展开目录查看全部 95 张。标题下标注代表地图与宽 × 高（格）。</p>
<main></main><footer>取自本项目 StageCatalog、Chinese、PXM 与 PXA。章节为阅读分组，封面选取代表地图。静态地形不含人物、敌人、事件和动态水位，背景为静态平铺。含结局剧透。</footer>
<dialog><nav><select></select><span id="size"></span><button onclick="zoom(0)">全图</button><button onclick="zoom(1)">原尺寸</button><button onclick="zoom(2)">2 倍</button><button onclick="dlg.close()">关闭 ×</button></nav><div id="pan"></div><nav><button onclick="step(-1)">← 上一张</button><button onclick="step(1)">下一张 →</button><span>放大后拖动查看　·　方向键切图</span></nav></dialog>
<script>const [groups,m,src]="""+json.dumps([g,m,imgs],ensure_ascii=False)+""";
const $=s=>document.querySelector(s),dlg=$('dialog'),pan=$('#pan'),sel=$('select'),im={},order=groups.flatMap(g=>g[2]);
function render(i){
const s=m[i],c=document.createElement('canvas'),a=atob(s.attr),v=atob(s.tiles);c.width=s.w*16;c.height=s.h*16;
const x=c.getContext('2d');x.fillStyle='#000';x.fillRect(0,0,c.width,c.height);
if(s.backgroundType!='BLACK'){x.fillStyle=x.createPattern(im['b'+s.background],'repeat');x.fillRect(0,0,c.width,c.height)}
for(let j=0;j<v.length;j++){let t=v.charCodeAt(j),f=a.charCodeAt(t),u=j%s.w*16,y=Math.floor(j/s.w)*16;
if(f<32||f>=64&&f<128)x.drawImage(im['t'+s.tileset],t%16*16,(t>>4)*16,16,16,u,y,16,16);
if(f===67)x.drawImage(im.Items,256,48,16,16,u,y,16,16);
if((f&0xdc)===128)x.drawImage(im.Caret,224,48,16,16,u,y,16,16)}
return c}
function label(i){return '#'+String(i).padStart(2,'0')+'　'+m[i].n+' · '+m[i].map}
function show(i){sel.value=i;pan.replaceChildren(render(i));$('#size').textContent=m[i].w+' × '+m[i].h+' 格';if(!dlg.open)dlg.showModal();zoom(0)}
function zoom(k){let c=pan.firstChild;c.style.width=c.width*(k||Math.min(pan.clientWidth/c.width,pan.clientHeight/c.height))+'px';pan.scrollTo(0,0)}
function step(d){show(order[(sel.selectedIndex+d+95)%95])}
sel.onchange=()=>show(+sel.value);dlg.onkeydown=e=>{if(e.target!==sel&&['ArrowLeft','ArrowRight'].includes(e.key)){e.preventDefault();step(e.key==='ArrowLeft'?-1:1)}};
pan.onpointerdown=e=>pan.setPointerCapture(e.pointerId);pan.onpointermove=e=>{if(e.buttons&&e.pointerType==='mouse')pan.scrollBy(-e.movementX,-e.movementY)};
Promise.all(Object.keys(src).map(k=>{let a=im[k]=new Image;a.src='data:image/png;base64,'+src[k];return a.decode()})).then(()=>{
groups.forEach(([title,desc,ids],j)=>{let i=ids[0],s=m[i],el=document.createElement('article'),opt=document.createElement('optgroup');opt.label=title;sel.append(opt);
el.innerHTML='<button onclick="show('+i+')"><h2><b>'+(j<9?'0'+(j+1):j===9?'EX':'＋')+'</b>　'+title+'</h2><small>'+label(i)+'　'+s.w+' × '+s.h+'</small></button><p>'+desc+'</p><details><summary>查看本组 '+ids.length+' 张地图</summary></details>';
el.firstChild.append(render(i));for(let n of ids){opt.append(new Option(label(n),n));let btn=document.createElement('button');btn.textContent=label(n);btn.onclick=()=>show(n);el.lastChild.append(btn)}$('main').append(el)});
})
</script></html>"""
(repo / 'Doc/章节地图图册.html').write_text(html, encoding='utf-8')
