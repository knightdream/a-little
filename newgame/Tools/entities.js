// PXE order is significant. Keep even invisible records and all 16 bits.
let actors=[],picked=-1,entityMode=false,adding=false,entityDrag=null,baseline='',undoActors=[],redoActors=[]
const keys=['x','y','flag','event','type','bits']
const title=t=>t+' · '+types[t].name
function parsePXE(bytes,s){
 const [width,height]=validate(decode(s.raw)),v=new DataView(bytes.buffer,bytes.byteOffset,bytes.byteLength)
 if(bytes.length<8||v.getUint32(0)!==0x50584500||8+12*v.getUint32(4,true)!==bytes.length)throw Error('PXE 文件头或长度错误')
 return Array.from({length:v.getUint32(4,true)},(_,i)=>{
  const a={}
  keys.forEach((k,j)=>a[k]=v.getUint16(8+12*i+2*j,true))
  if(a.x>=width||a.y>=height||!types[a.type])throw Error('第 '+(i+1)+' 条记录超出范围')
  return a
 })
}
function encodePXE(){
 const b=new Uint8Array(8+12*actors.length),v=new DataView(b.buffer)
 b.set([80,88,69,0]);v.setUint32(4,actors.length,true)
 actors.forEach((a,i)=>keys.forEach((k,j)=>v.setUint16(8+12*i+2*j,a[k],true)))
 return b
}
function resetActors(list){
 actors=list;baseline=JSON.stringify(list);picked=-1;undoActors=[];redoActors=[];adding=false
 filterKinds('');$('kind').value=list.find(a=>types[a.type].damage>0)?.type??15
}
function entitySnapshot(){return {list:JSON.stringify(actors),picked}}
function remember(old){
 if(old.list!==JSON.stringify(actors)){
  undoActors.push(old);if(undoActors.length>100)undoActors.shift();redoActors=[]
 }
 inspect()
}
function backEntity(from,to){
 if(!from.length)return
 to.push(entitySnapshot());const snap=from.pop()
 actors=JSON.parse(snap.list);picked=snap.picked;adding=false;inspect()
}
function switchMode(on){
 entityMode=on;adding=false
 $('terrain').hidden=on;$('objects').hidden=!on
 for(const b of document.querySelectorAll('[data-tool]'))b.hidden=on
 $('entity').classList.toggle('active',on);$('ground').classList.toggle('active',!on)
 $('bundle').hidden=!on; $('save').textContent=on?'仅 PXE':'导出地形'
 if(!on)mode('B')
 inspect()
}
function sprite(a,frame=0){
 let t=types[a.type],sheet=a.type===56?images.npcSand:images[({16:'player',21:'npc'+stage.npc1,22:'npc'+stage.npc2,23:'npcRegu'})[t.sheet]||'items']
 const frames=(a.bits&4096?t.frames.R:null)||t.frames.L||t.frames.R
 if(!sheet||!frames)return
 const [x,y,r,b]=frames[frame%frames.length]
 if(r>sheet.width||b>sheet.height||r<=x||b<=y)return
 return [sheet,x,y,r-x,b-y]
}
function overlay(){
 ctx.save()
 actors.forEach((a,i)=>{
  if(a.type===0&&i!==picked&&!$('zeros').checked)return
  let x=a.x*16+8,y=a.y*16+8
  const sp=sprite(a),color=i===picked?'#ffe486':types[a.type].damage>0?'#ff8079':'#71e2cf'
  if(sp)ctx.drawImage(...sp,x-sp[3]/2,y-sp[4]/2,sp[3],sp[4])
  ctx.lineWidth=(i===picked?3:1.5)/z;ctx.strokeStyle=color;ctx.strokeRect(x-8,y-8,16,16)
  if(z>=1.3||i===picked){
   ctx.font='bold '+12/z+'px monospace'
   ctx.fillStyle=color;ctx.fillRect(x-8,y-8-14/z,28/z,14/z)
   ctx.fillStyle='#101523';ctx.fillText(a.type,x-8+2/z,y-8-3/z)
  }
 })
 ctx.restore()
}
function inspect(){
 if(!entityMode){refresh();draw();return}
 const a=actors[picked]
 $('records').replaceChildren(new Option('本图 '+actors.length+' 条 · 选择并定位',-1),...actors.map((r,i)=>new Option('#'+(i+1)+' '+title(r.type)+' ('+r.x+', '+r.y+')',i)))
 $('records').value=picked
 $('props').hidden=!a;$('add').classList.toggle('active',adding)
 $('add').textContent=adding?'取消放置':'放置'
 $('mode').textContent=adding?'点击地图放置':'实体 · 拖动移动'
 c.style.cursor=adding?'crosshair':'default'
 if(a){
  describe(a)
  for(const k of keys)$('p'+k).value=a[k]
  $('px').max=w-1;$('py').max=h-1
  for(const box of $('flags').querySelectorAll('input'))box.checked=!!(a.bits&+box.value)
  $('merged').textContent='实例 '+hex(a.bits)+'　合并后 '+hex(a.bits|types[a.type].bits)
 }
 preview();refresh();draw()
}
function preview(frame=0){
 const a=adding||!actors[picked]?{type:+$('kind').value,bits:0}:actors[picked]
 const t=types[a.type],sp=sprite(a,frame),q=$('face').getContext('2d')
 q.imageSmoothingEnabled=false;q.clearRect(0,0,60,60)
 if(sp){
   let ratio=Math.min(60/sp[3],60/sp[4])
   q.drawImage(...sp,(60-sp[3]*ratio)/2,(60-sp[4]*ratio)/2,sp[3]*ratio,sp[4]*ratio)
 }else{q.fillStyle='#91d5d5';q.font='18px monospace';q.fillText('#'+a.type,3,36)}
 $('stats').textContent=title(a.type)+'\n生命 '+t.hp+' · 伤害 '+t.damage+'\n基础标记 '+hex(t.bits)
}
function entityDown(e){
 if(!hover)return
 const {x,y}=hover
 if(e.button===2){adding=false;inspect();return}
 if(adding){
  const old=entitySnapshot()
  actors.push(makeActor(+$("kind").value,x,y))
  picked=actors.length-1;adding=false;remember(old);return
 }
 const matches=actors.map((r,i)=>r.x===x&&r.y===y&&(r.type||$('zeros').checked||i===picked)?i:-1).filter(i=>i>=0)
 picked=matches[(matches.indexOf(picked)+1)%matches.length]??-1
 if(picked>=0){entityDrag=entitySnapshot();c.setPointerCapture(e.pointerId)}
 inspect()
}
function bindEntities(){
 bindSpecial()
 for(const id of ['kind','ptype'])types.forEach((t,i)=>$(id).add(new Option(title(i),i)))
 $('entity').onclick=()=>switchMode(true);$('ground').onclick=()=>switchMode(false)
 $('records').onchange=e=>{
  picked=+e.target.value;adding=false;const a=actors[picked]
  if(a)center(a.x+.5,a.y+.5,Math.max(2,z));inspect()
 }
 $('kind').onchange=()=>{adding=true;picked=-1;inspect()}
 $('add').onclick=()=>{adding=!adding;picked=-1;inspect()}
 $('zeros').onchange=draw
 $('copy').onclick=()=>{
  const old=entitySnapshot(),a=actors[picked]
  const clone=JSON.parse(JSON.stringify(a))
  clone.x=a.x+1<w?a.x+1:Math.max(0,a.x-1)
  if(clone.extra?.action){clone.event=freeId();if(clone.extra.once){clone.extra.once=0;clone.bits&=~16384;clone.flag=0;alert('副本未沿用一次性标志，请为其配置独立标志。')}}
  actors.push(clone)
  picked=actors.length-1;remember(old)
 }
 $('remove').onclick=()=>{const old=entitySnapshot();actors.splice(picked,1);picked=-1;remember(old)}
 for(const k of keys)$('p'+k).onchange=e=>{
  const el=e.target
  if(!el.value||!el.checkValidity()){inspect();return}
  const old=entitySnapshot();const a=actors[picked]
  if(k==='type'&&a.type!==+el.value){
   if(!confirm('替换类型会重置此实体的事件、标记和专用设置，继续？')){inspect();return}
   actors[picked]=makeActor(+el.value,a.x,a.y)
  }else a[k]=+el.value
  remember(old)
 }
 for(const [bit,name] of Object.entries({2:'无敌',5:'可被击中',8:'接触事件',9:'死亡事件',11:'标志开时出现',12:'反向出生',13:'可互动',14:'标志开时隐藏'})){
  const box=document.createElement('input'),label=document.createElement('label')
  box.type='checkbox';box.value=1<<bit
  box.onchange=()=>{const old=entitySnapshot();actors[picked].bits^=1<<bit;remember(old)}
  label.append(box,name);$('flags').append(label)
 }
 let tick=0
 setInterval(()=>{if(entityMode&&$('animate').checked)preview(++tick)},230)
}
