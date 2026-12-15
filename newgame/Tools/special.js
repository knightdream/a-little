// Editor-only metadata and compiled local events travel together with the PXE.
const four=n=>String(n).padStart(4,'0')
function makeActor(type,x,y){
 const station=[16,17].includes(type)
 return {x,y,flag:0,event:station?type:0,type,bits:station||[15,18].includes(type)?8192:type===46?256:0}
}
function lookup(s,id){
 const re=new RegExp('^#'+four(id)+'\\b([^#]*)','m')
 return (s.script.match(re)||headScript.match(re))?.[1]
}
function freeId(){
 for(let i=8999;i>=8000;i--)
  if(lookup(stage,i)===undefined&&!actors.some(a=>a.event===i))return i
 throw Error('没有空闲事件号')
}
function describe(a){
 const station=[16,17].includes(a.type)
 $('configure').textContent=station?'站点设置':a.type===18?'传送目标与落点':a.type===15?'宝箱奖励':a.type===46?'触发方向与事件':types[a.type].damage?'生命、伤害与事件':'对白与属性'
 $('detail').textContent=a.extra?.action?'独立事件 #'+four(a.event):station&&a.event!==a.type?'站点事件号不匹配，请重新设置':a.event?'原事件 #'+four(a.event):[15,18,46].includes(a.type)?'请配置事件后再使用':''
 for(const k of keys)$('p'+k).disabled=false
 $('pevent').disabled=!!a.extra?.action||station
}
function buildEvent(a){
 const e=a.extra
 if(!e?.action)return ''
 let body='<PRI'
 if(e.once)body+='<FL+'+four(e.once)+'<DNP'+four(a.event)
 if(e.action==='door'){
  const m=maps[e.dest]
  if(!m||lookup(m,e.enter)===undefined)throw Error('目标地图不存在该入口事件')
  const [w,h]=validate(decode(m.raw))
  if(e.tx<0||e.tx>=w||e.ty<0||e.ty>=h)throw Error('落点越界')
  return body+'<FAO0000<TRA'+[e.dest,e.enter,e.tx,e.ty].map(four).join(':')
 }
 if(e.action==='reward')body+='<'+e.reward+four(e.amount)
 if(e.message)body+='<MSG\n'+e.message+'<NOD<CLO'
 return body+'<END'
}
function packageData(){
 const edits=[]
 actors.forEach((a,index)=>{
  if(!a.extra)return
  const e=a.extra,id=e.action?a.event:0
  if(id&&(id<8000||id>9999||lookup(stage,id)!==undefined||actors.some(b=>b!==a&&b.event===id)))throw Error('独立事件编号冲突，请重新配置')
  edits.push({index,hp:e.hp,damage:e.damage,id,body:buildEvent(a),config:JSON.stringify(e)})
 })
 let raw=''
 for(const byte of encodePXE())raw+=String.fromCharCode(byte)
 return {map:stage.map,version:1,pxe:btoa(raw),edits}
}
function unpack(s,pack){
 if(pack.version!==1||pack.map!==s.map)throw Error('不是本地图的实体包')
 const list=parsePXE(decode(pack.pxe),s)
 for(const e of pack.edits){
  const a=list[e.index]
  if(!a||a.extra)throw Error('实例索引无效')
  a.extra=JSON.parse(e.config)
  if(e.body!==buildEvent(a))throw Error('配置和事件不一致')
 }
 return list
}
function initialList(s){return s.package?.pxe===s.pxe?unpack(s,s.package):parsePXE(decode(s.pxe),s)}
function bindSpecial(){
 for(const [id,label] of [[18,'传送门'],[15,'宝箱'],[46,'触发器'],[16,'存档点'],[17,'恢复站'],[27,'陷阱'],[56,'甲虫'],[87,'爱心'],[86,'弹药']]){
  const btn=document.createElement('button');btn.textContent=label
  btn.onclick=()=>{filterKinds('');$('kind').value=id;$('kind').onchange()}
  $('quick').append(btn)
 }
 $('filter').oninput=e=>filterKinds(e.target.value)
 $('configure').onclick=openSpecial
 $('cancel').onclick=()=>$('editor').close()
 $('bundle').onclick=()=>{
  try{
   const content=JSON.stringify(packageData(),null,2),a=document.createElement('a')
   a.download=stage.map+'.room.json';a.href=URL.createObjectURL(new Blob([content],{type:'application/json'}))
   a.click();setTimeout(()=>URL.revokeObjectURL(a.href),30000)
  }catch(e){alert(e.message)}
 }
}
function filterKinds(q){
 $('filter').value=q
 const ids=types.map((t,i)=>i).filter(i=>title(i).toLowerCase().includes(q.trim().toLowerCase()))
 $('kind').replaceChildren(...ids.map(i=>new Option(title(i),i)))
 $('add').disabled=!ids.length
 adding=false
 if(ids.length){picked=-1;inspect()}else{refresh();draw()}
}
function field(id,label,value,max=9999,min=0){
 const l=document.createElement('label'),input=document.createElement('input')
 l.textContent=label;input.id=id;input.type='number';input.min=min;input.max=max;input.required=true;input.value=value
 l.append(input);$('controls').append(l);return input
}
function pair(){
 const root=$('controls'),b=root.lastChild,a=b.previousSibling,row=document.createElement('div')
 row.className='pairs';row.append(a,b);root.append(row)
}
function selectField(id,label,options,val){
 const l=document.createElement('label'),box=document.createElement('select')
 l.textContent=label;box.id=id
 for(const [k,v] of options)box.add(new Option(v,k))
 box.value=val;l.append(box);$('controls').append(l);return box
}
function openSpecial(){
 const a=actors[picked],e=a.extra||{},station=[16,17].includes(a.type)
 const original=lookup(stage,a.event)||'',tra=original.match(/<TRA(\d{4}):(\d{4}):(\d{4}):(\d{4})/)
 $('caption').textContent=title(a.type)+'　('+a.x+', '+a.y+')'
 $('hint').textContent='当前事件 #'+four(a.event)+'　'+(e.action?'独立配置':original.trim().slice(0,105)||'未绑定')
 $('warn').textContent='';$('controls').replaceChildren()
 const options=[['keep','绑定已有事件']]
 if(!station){
  if(a.type===18)options.push(['door','独立传送'])
  if(a.type===15)options.push(['reward','独立奖励'])
  if(![15,18].includes(a.type))options.push(['talk','自定义对白'])
 }
 const action=selectField('action','事件方式',options,e.action||(!a.event&&options[1]&&[15,18,46].includes(a.type)?options[1][0]:'keep'))
 function fields(){
  while(action.parentNode.nextSibling)action.parentNode.nextSibling.remove()
  $('warn').textContent=''
  if(station){
   $('warn').textContent='自动绑定公共事件 #'+four(a.type)+'，可修改地图中的位置与显示条件。'
   return
  }
  if(action.value==='keep'){
   field('existing','事件编号（0 表示未指定）',e.action?0:a.event)
  }else if(action.value==='door'){
   const target=selectField('target','目标地图',maps.map(s=>[s.id,s.id+' · '+(s.label||s.map)+' / '+s.map]),e.dest??(tra?+tra[1]:stage.id))
   field('tx','落点 X',e.tx??(tra?+tra[3]:0));field('ty','落点 Y',e.ty??(tra?+tra[4]:0));pair()
   const enter=field('enter','目标事件（一般选 90–94）',e.enter??(tra?+tra[2]:90))
   const v=document.createElement('canvas');v.id='targetMap';v.width=980;v.height=368;$('controls').append(v)
   let scale,left,top
   function render(){
    const m=maps[+target.value],bytes=decode(m.raw),[w,h]=validate(bytes),q=v.getContext('2d'),tex=images['t'+m.tileset]
    scale=Math.min(v.width/w,v.height/h);left=(v.width-w*scale)/2;top=(v.height-h*scale)/2
    q.clearRect(0,0,v.width,v.height);q.imageSmoothingEnabled=false
    $('tx').max=w-1;$('ty').max=h-1
    q.fillStyle='#152438';q.fillRect(left,top,w*scale,h*scale)
    for(let i=0;i<w*h;i++){
     const t=bytes[i+8]
     q.drawImage(tex,t%16*16,(t>>4)*16,16,16,left+i%w*scale,top+Math.floor(i/w)*scale,Math.ceil(scale),Math.ceil(scale))
    }
    const x=+$('tx').value,y=+$('ty').value
    q.strokeStyle='#ffda65';q.lineWidth=4;q.beginPath();q.arc(left+(x+.5)*scale,top+(y+.5)*scale,Math.max(9,scale/2),0,7);q.stroke()
    $('warn').textContent=lookup(m,+enter.value)===undefined?'目标事件不存在':'点击预览指定落点，避开实心地形。独立传送将替代该实例原来的剧情条件。'
   }
   target.onchange=()=>{$('tx').value=$('ty').value=0;render()}
   $('tx').oninput=$('ty').oninput=enter.oninput=render
   v.onclick=ev=>{
    const r=v.getBoundingClientRect(),x=Math.floor(((ev.clientX-r.left)*v.width/r.width-left)/scale),y=Math.floor(((ev.clientY-r.top)*v.height/r.height-top)/scale)
    if(x>=0&&x<=+$('tx').max&&y>=0&&y<=+$('ty').max){$('tx').value=x;$('ty').value=y;render()}
   }
   render()
  }else{
   if(action.value==='reward'){
    selectField('reward','奖励类型',[['IT+','道具编号'],['ML+','增加生命上限'],['LI+','恢复生命']],e.reward||'LI+')
    field('amount','编号或数量',e.amount??3,9999,1)
   }
   const msg=document.createElement('textarea');msg.id='msg';msg.placeholder='显示的对白';msg.maxLength=180;msg.value=e.message||'';msg.required=action.value==='talk';$('controls').append(msg)
   field('once','一次性剧情标志（0 可重复，非零请使用独立编号）',e.once||0)
  }
  if(a.type===46)selectField('axis','触发器跟随轴',[[0,'水平移动 · 经过这一行时触发'],[1,'垂直移动 · 经过这一列时触发']],a.bits&4096?1:0)
  if(![15,18,46].includes(a.type)){
   selectField('when','触发方式', [['keep','保留现有标记'],['8192','按键互动'],['256','接触'],['512','死亡']],e.when||'keep')
   field('hp','初始生命（−1 默认）',e.hp??-1,65535,-1);field('damage','接触伤害（−1 默认）',e.damage??-1,65535,-1);pair()
   $('warn').textContent='实例初值可能被行为代码覆盖。敌人设为按键互动会影响接触伤害。'
  }
 }
 action.onchange=fields;fields()
 $('form').onsubmit=ev=>{
  ev.preventDefault()
  try{
   const old=entitySnapshot(),b={...a},custom={hp:-1,damage:-1}
   if(e.once){b.bits&=~16384;b.flag=0}
   if(station){b.event=b.type;b.bits|=8192}
   else if(action.value==='keep'){
    b.event=+$('existing').value
    if(b.event&&lookup(stage,b.event)===undefined)throw Error('此地图和公共脚本均无该事件')
   }else{
    b.event=freeId();custom.action=action.value
    if(action.value==='door')Object.assign(custom,{dest:+$('target').value,enter:+$('enter').value,tx:+$('tx').value,ty:+$('ty').value})
    else{
     custom.message=$('msg').value.trim();custom.once=+$('once').value
     if(/[<#]/.test(custom.message))throw Error('对白中不能使用 < 或 #')
     if(custom.once){b.flag=custom.once;b.bits=(b.bits&~2048)|16384}
     if(action.value==='reward')Object.assign(custom,{reward:$('reward').value,amount:+$('amount').value})
    }
   }
   if([15,18].includes(b.type))b.bits|=8192
   if(b.type===46)b.bits=(b.bits&~4096)|256|(+$('axis').value<<12)
   if($('hp')){
    custom.hp=+$('hp').value;custom.damage=+$('damage').value;custom.when=$('when').value
    if(custom.when!=='keep')b.bits=(b.bits&~8960)|+custom.when
    if(custom.action&&!(b.bits&8960))b.bits|=8192
   }
   delete b.extra
   if(custom.action||custom.hp>=0||custom.damage>=0)b.extra=custom
   buildEvent(b);actors[picked]=b;remember(old);$('editor').close()
  }catch(err){$('warn').textContent=err.message}
 }
 $('editor').showModal()
}
