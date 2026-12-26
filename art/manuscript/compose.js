// Static art proofs only. Coordinates in a nominal 1280 x 720 composition.
const images={}, info={}, src={}, sprites={}
const ink='#10182e', gold='#ffcf6e', ivory='#fff2d3'
let c
function canvas(w,h){
  const a=document.createElement('canvas')
  a.width=w; a.height=h
  c=a.getContext('2d',{willReadFrequently:true})
  c.imageSmoothingQuality='high'
  return a
}
function layer(name,w,h,draw,ends){
  const old=c,a=canvas(w,h)
  draw()
  const bytes=c.getImageData(0,0,w,h).data
  let empty=0, painted=0
  for(let i=3;i<bytes.length;i+=4){
    if(!bytes[i])empty++
    if(bytes[i]>120)painted++
  }
  if(!empty||!painted)throw Error('Check alpha '+name)
  sprites[name]=a
  images['layers/'+name]=a.toDataURL()
  info[name]={w:a.width,h:a.height,ends}
  c=old
}
function proof(name,w,h,draw){
  const a=canvas(w,h)
  draw()
  images['review/'+name]=a.toDataURL()
}
function img(name,x,y,w,h=w){
  c.drawImage(sprites[name]||src[name],x,y,w,h)
}
function local(x,y,s,draw){
  c.save();c.translate(x,y);c.scale(s,s);draw();c.restore()
}
function grad(x,y,x1,y1,...colors){
  const g=c.createLinearGradient(x,y,x1,y1)
  colors.forEach((v,i)=>g.addColorStop(i/(colors.length-1),v))
  return g
}
function path(d,fill,line,width=1){
  const p=typeof d==='string'?new Path2D(d):d
  if(fill){c.fillStyle=fill;c.fill(p)}
  if(line){c.lineWidth=width;c.strokeStyle=line;c.stroke(p)}
}
function oval(x,y,w,h,fill,line,width){
  const p=new Path2D()
  p.ellipse(x,y,w,h,0,0,Math.PI*2)
  path(p,fill,line,width)
}
function glow(color,blur,draw){
  c.save();c.shadowColor=color;c.shadowBlur=blur;draw();c.restore()
}
function label(str,x,y,size,align='left',color=ivory,max=900,style='bold',outline=0){
  c.save()
  c.font=style+' '+size+'px Georgia, serif'
  c.textAlign=align;c.textBaseline='middle'
  if(outline){c.lineJoin='round';c.lineWidth=outline;c.strokeStyle='#130d12';c.strokeText(str,x,y,max)}
  if(color!==ink){c.shadowColor='#080612';c.shadowBlur=3;c.shadowOffsetY=1}
  c.fillStyle=color;c.fillText(str,x,y,max);c.restore()
}
// Preserve brush tips and fixed left ends while changing the width.
function stretch(name,x,y,w,h){
  const a=sprites[name], [l,r]=info[name].ends
  const k=Math.min(h/a.height,w/(l+r+1))
  c.drawImage(a,0,0,l,a.height,x,y,l*k,h)
  c.drawImage(a,l,0,a.width-l-r,a.height,x+l*k,y,w-(l+r)*k,h)
  c.drawImage(a,a.width-r,0,r,a.height,x+w-r*k,y,r*k,h)
}
function cut(key,name,x,y,w,h,ends){
  layer(name,w,h,()=>{
    c.drawImage(src[key],x,y,w,h,0,0,w,h)
    // Remove the faint haze in the gutters of the command icon sheet.
    if(key==='icons'){
      const p=c.getImageData(0,0,w,h)
      for(let i=3;i<p.data.length;i+=4)p.data[i]=Math.max(0,p.data[i]-200)*255/55
      c.putImageData(p,0,0)
    }
  },ends)
}
function sources(){
  cut('jonah','jonah-bell',0,0,src.jonah.width,src.jonah.height)
  for(const key of ['elias','mairi','mateo','daniel'])cut(key,key,0,0,src[key].width,src[key].height)
  cut('banners','tab',36,66,1190,266,[214,215])
  cut('banners','tab-selected',36,370,1190,266,[214,215])
  cut('banners','row',15,680,1225,217,[148,218])
  cut('banners','row-selected',15,970,1225,217,[148,218])
  cut('ornaments','rays',9,0,610,610)
  // Share the gold bezel and tint the textured inset independently per class.
  for(const key of ['medallion','enamel'])layer(key,384,384,()=>{
    c.beginPath();c.arc(192,192,key==='enamel'?167:188,0,2*Math.PI);c.clip()
    if(key==='enamel')c.filter='grayscale(1) brightness(1.2)'
    img('rays',-113,-114,610)
  })
  cut('ornaments','bible',650,124,585,391)
  cut('ornaments','lily',2,764,625,380)
  cut('ornaments','armor',700,645,484,586)
  cut('paper','parchment',15,60,1224,534,[221,221])
  cut('paper','scroll-end',94,641,158,554)
  cut('paper','archaeologist',294,690,465,483)
  cut('paper','rosette',809,708,437,429)
  const names=['attack','items','inspect','gifts','orders','lock','knight','scholar','prodigal']
  names.forEach((n,i)=>cut('icons',n,20+i%3*399,12+Math.floor(i/3)*396,399,396))
  for(const [n,k,i,rows] of [['intent-hero','StatusAtlas',15,4],['intent-strike','StatusAtlas',13,4],['intent-done','StatusAtlas',4,4],['intent-hold','StatusAtlas',12,4],
    ['blessed','StatusAtlas',10,4],['intervention','StatusAtlas',9,4],
    ['prayer','MerchantAtlas',12,4],['rebuke','GearAtlas',6,3]]){
    const w=src[k].width/4,h=src[k].height/rows
    cut(k,n,w*(i%4),h*Math.floor(i/4),w,h)
  }
  const pig=src.CastSwineBound_00
  cut('CastSwineBound_00','cast-out',0,0,pig.width,pig.height)
}
function star(x,y,r){
  local(x,y,r/40,()=>{
    for(let i=0;i<8;i++){
      c.rotate(Math.PI/4)
      const h=i%2?39:24
      path('M-5 0 L0 -'+h+' L5 0 Z','#ffc748')
      path('M0 0 L0 -'+h+' L5 0 Z','#fff7be')
    }
    oval(0,0,4,4,'white')
  })
}
function decorations(){
  layer('intent-bow',96,96,()=>{
    const bow='M8 27 Q87 7 69 88 L8 27 M18 78 L78 18 M59 22 L78 18 L74 37'
    path(bow,null,ink,11);path(bow,null,gold,5)
  })
  layer('star',164,164,()=>star(82,82,80))
  layer('selection-light',640,224,()=>{
    const g=c.createRadialGradient(0,0,0,0,0,111)
    g.addColorStop(0,'#fffacd');g.addColorStop(.55,'#ffc926bc');g.addColorStop(1,'#ff990000')
    c.translate(320,112);c.scale(2.85,1);c.fillStyle=g;c.fillRect(-112,-112,224,224)
  })
  for(const type of ['primary','secondary','gap']){
    layer('target-'+type,640,200,()=>{
      c.translate(320,100)
      if(type!=='primary') c.setLineDash(type==='gap'?[8,18]:[42,15])
      const color=type==='primary'?'#ff9a00':type==='secondary'?'#15dcff':'#bcaa9c'
      glow(color,18,()=>oval(0,0,247,56,null,color,10))
      glow(color,8,()=>oval(0,0,247,56,null,ivory,4))
      c.setLineDash([])
      if(type==='primary'){
        star(0,56,34);star(247,0,40);star(-247,0,40)
      }
    })
  }
  layer('cursor',96,96,()=>path('M8 8 L87 48 L8 88 L28 48 Z',ink,'#fff2bb',4))
  layer('vine',240,720,()=>{
    const d='M226 43 Q42 16 48 124 C57 240 2 268 41 375 Q69 456 33 547 Q8 675 124 675 L220 678'
    path(d,null,'#5d3519',13)
    path(d,null,grad(0,0,0,720,gold,'#fff5ac','#ce811b',gold,'#fff4bb'),7)
    for(let i=0;i<7;i++)local([47,45,35,34,48,44,31][i],160+i*76,1,()=>{
      if(i%2)c.scale(-1,1)
      path('M0 8 Q-42 -12 -31 -47 Q-9 -37 0 8',grad(-32,0,0,0,'#ac5611','#ffed94','#de811c'),'#79450f',2)
      path('M0 8 L-28 -37',null,'#ffc55e',2)
    })
    img('rosette',20,1,98,96);img('rosette',14,617,98,96)
    star(196,42,30);star(196,678,30)
  })
  for(const [key,col,lit] of [['hp','#881b1b','#fd4941'],['faith','#06455a','#30e7db']]){
    layer(key+'-track',560,112,()=>{
      path('M34 5 H526 Q529 22 553 39 Q528 59 526 76 H34 Q31 60 7 39 Q31 21 34 5 Z',grad(0,0,0,80,'#151224',col,col),gold,4)
      const p=new Path2D();p.roundRect(32,76,496,31,15);path(p,ink,gold,4)
    },[52,52])
    layer(key+'-fill',480,20,()=>{
      const p=new Path2D();p.roundRect(0,0,480,20,10);path(p,grad(0,0,0,20,ivory,lit,lit,col))
    })
  }
  layer('resource-ink',1040,400,()=>{
    const d='M30 215 Q126 -42 564 34 C795 76 834 127 1030 86 Q946 118 915 218 Q899 321 1024 330 C736 298 751 418 365 379 Q23 384 30 215Z'
    c.save();c.clip(new Path2D(d));img('row',-24,-10,1360,425);c.restore()
    path(d,null,grad(0,0,0,400,gold,'#fff8bf','#a65d0b',gold),5)
  })
  layer('initiative',1100,234,()=>{
    img('row',-90,0,1186,234)
    path('M2 18 Q185 1 430 12 T987 11 M2 217 Q200 207 483 221 T965 217',null,gold,4)
  },[154,220])
  layer('tooltip',840,145,()=>{
    img('row',0,0,840,145)
    path('M60 140 Q81 116 290 131 T717 122',null,gold,4);star(405,137,8)
  },[107,159])
}

function resources(x,y,k=1,faith=34,hp=17,armor=8){
  local(x,y,k,()=>{
    glow('#1a1108',12,()=>img('resource-ink',65,50,434,176))
    img('rays',-1,-5,225)
    c.save()
    c.beginPath();c.arc(111,107,63,0,Math.PI*2);c.clip()
    img('jonah-bell',34,42,147)
    c.restore()
    oval(111,107,64,64,null,gold,2)
    img('lily',4,142,201,97)
    label('Minister',212,92,29)
    star(356,92,8)
    ;[['hp','HP',hp,17],['faith','Faith',faith,34]].forEach(([name,text,n,m],i)=>{
      const y=112+45*i
      stretch(name+'-track',194,y,201,40)
      c.save();c.beginPath();c.rect(208,y+29,173*n/m,8);c.clip()
      img(name+'-fill',208,y+29,173,7);c.restore()
      label(text,215,y+15,18)
      label(n+' / '+m,371,y+15,18,'right')
    })
    img('armor',397,112,62,82)
    label(armor+' / 8',428,158,17,'center')
  })
}
function ribbon(x,y,k,mode){
  local(x,y,k,()=>{
    const haste=mode==='haste', bank=mode==='bank'
    glow('#120f18',7,()=>stretch('initiative',0,0,502,90))
    star(34,44,34)
    label('Round '+(haste?3:bank?4:1)+'    ✦    World Fear 0    ✦    Next roll R5',76,21,17,'left',ivory,350)
    label(haste?'Enemy now    ›    Hero next':bank?'Hero now    ›    Initiative roll next':mode==='boss'?'Hero now    ›    Enemy skips':'Hero now    ›    Enemy next',76,46,19,'left',gold)
    label(haste?'Haste incoming!  Stop with Hard or higher.':bank?'Hero +1   ·   Answers +1':'Even roll   ·   Fast, correct answers help',76,69,16,'left',haste?'#ffb471':ivory,351)
  })
}
const skills=[
  ['Blessed','blessed',4],['Cast Out','cast-out',6],['Divine Intervention','intervention',4],
  ['Healing Prayer','prayer',8],['Rebuke Darkness','rebuke',3]
]
function row(x,y,w,choice,state='idle'){
  const [name,icon,cost]=choice
  const on=state==='selected'||state==='pressed',off=state==='disabled'
  local(x,y+(state==='pressed'?2:0),1,()=>{
    if(on)img('selection-light',-36,-20,w+42,88)
    c.save()
    if(off)c.filter='grayscale(.86) brightness(.74)'
    if(state==='pressed')c.filter='brightness(.87)'
    if(state==='hover')c.filter='brightness(1.7)'
    stretch(on?'row-selected':'row',0,0,w,49)
    if(state==='hover')c.filter='none'
    if(icon==='cast-out')img(icon,23,-3,50,46)
    else img(icon,30,8,34,33)
    c.restore()
    if(off)img('lock',10,15,18)
    if(on)img('cursor',7,16,16)
    if(state==='hover')star(18,24,9)
    const paint=off?'#c6c5bd':on?ink:state==='hover'?gold:ivory
    label(name,74,26,19,'left',paint,w-201)
    label(cost+' Faith',w-46,26,18,'right',paint,73)
  })
}
function list(x,y,k,boss=false){
  local(x,y,k,()=>{
    const w=boss?360:393
    skills.forEach((s,i)=>row(10,i*47,w,s,i===1?(boss?'disabled':'selected'):'idle'))
    img('vine',-12,-15,89,266)
    stretch('tooltip',30,234,w-26,63)
    label(boss?'Fallen angels are immune to Cast Out.':'Try to bind the Warrior and Bowman',55,253,16,'left',ivory,w-100,'italic bold')
    label(boss?'Select a possessed foe or unclean spirit.':'2 enemy phases  ·  3 on a critical',55,275,16,'left',gold,w-96,'italic')
  })
}
function tab(x,y,w,title,icon,state){
  const on=state==='selected'||state==='pressed'
  local(x,y+(state==='pressed'?3:0),1,()=>{
    if(on)img('selection-light',-14,-20,w+18,114)
    c.save()
    if(state==='disabled')c.filter='grayscale(1) brightness(.78)'
    if(state==='hover')c.filter='brightness(1.65)'
    if(state==='pressed')c.filter='brightness(.83)'
    img(on?'tab-selected':'tab',0,0,w,79)
    if(state==='hover')c.filter='none'
    if(icon)img(icon,w*.13,icon==='bible'?19:14,w*.235,icon==='bible'?29:36)
    c.restore()
    if(on)star(w*.5,11,21)
    star(w*.57,67,7)
    if(state==='disabled')img('lock',w*.26,32,18)
    label(title,icon?w*.59:w*.49,40,20,'center',on?ink:state==='hover'?gold:ivory,w*(icon ? .43 : .72))
  })
}
function commands(x,y,w){
  const tabs=[['Attack','attack'],['Specials','bible'],['Gifts','gifts'],['Items','items'],['Inspect','inspect']]
  tabs.forEach(([title,key],i)=>tab(x+i*w/5,y,w/5+7,title,key,i===1?'selected':'idle'))
}
function actor(key,x,y,h,top,bottom,flip=false){
  const a=src[key],size=h*a.height/(bottom-top)
  c.save();c.translate(x,y)
  const g=c.createRadialGradient(0,0,0,0,0,h*.49)
  g.addColorStop(0,'#221323ad');g.addColorStop(1,'#21152500')
  local(0,0,1,()=>{c.scale(1,.23);oval(0,0,h*.5,h*.5,g)})
  if(flip)c.scale(-1,1)
  img(key,-size/2,-bottom*size/a.height,size)
  c.restore()
}
function plate(name,x,y,kind,selected=false){
  const w=93
  if(selected)path('M'+(x-10)+' '+(y-31)+' h20 l-10 17 Z','#ffae11',ivory,1.6)
  label(name,x,y,19,'center',ivory,170,'bold',3.4)
  for(let i=0;i<2;i++){
    const p=new Path2D()
    p.roundRect(x-w/2,y+13+i*9,w,7,4)
    path(p,'#19142c','#211014',2)
    const f=new Path2D()
    f.roundRect(x-w/2+1,y+14+i*9,(w-2)*(i && !kind ? .5 : 1),5,3)
    path(f,grad(0,y+14+i*9,0,y+19+i*9,...(i?(kind?['#70fcff','#009fa8']:['#e394ff','#a540d6']):['#ff705a','#ce102e'])))
  }
  const icon=kind?'hero':name==='Bowman'?'bow':name==='Warrior'?'strike':'done'
  glow('#130e12',3,()=>img('intent-'+icon,x-(name.length>10?102:76),y-8,26))
}
function battle(w,h,boss=false){
  const k=h/720,W=w/k
  local(0,0,k,()=>{
    const bh=Math.max(720,W*src.Genesis.height/src.Genesis.width)
    const bw=bh*src.Genesis.width/src.Genesis.height
    img('Genesis',(W-bw)/2,(720-bh)*.26,bw,bh)
    c.fillStyle=grad(0,440,0,720,'#07102000','#0c182a26','#020c1fa6')
    c.fillRect(0,440,W,280)
    ribbon(0,4,.96,boss?'boss':W>1500?'bank':'normal')
    for(const [i,name] of (boss?['Menu']:['Menu','Leave']).entries()){
      const x=W-121-i*112
      img('tab',x,5,118,52);label(name,x+55,32,17,'center')
    }
    const a=W*.208
    actor('GiltBibleVestmentGuard_00',a,454,205,68,352,true)
    plate('Minister',a,197,true)
    if(!boss){
      const t=W*.69,b=W*.865
      img('target-primary',t-96,402,192,60)
      img('target-secondary',b-73,294,146,46)
      actor('BoardWarrior',t,438,160,93,322)
      actor('BoardBowman',b,322,123,88,322)
      plate('Warrior',t,235,false,true);plate('Bowman',b,150,false)
      const f=W>1500?1.5:1
      list((a+t-395*f)/2,f===1?198:111,f)
    }else{
      img('target-primary',W*.75-91,207,182,60)
      glow('#9812df',8,()=>actor('Watch_00',W*.75,241,149,108,344))
      plate('Fallen Angel',W*.75,45,false,true)
      actor('BoardWarrior',W*.66,456,148,93,322);plate('Warrior',W*.66,264,false)
      actor('BoardProphet',W*.89,455,148,90,318);plate('False Prophet',W*.89,264,false)
      const scale=Math.min(1,(W*.45-154)/365)
      list(W*.429-184*scale,202,scale,true)
    }
    const r=Math.min(1,W/1170)
    resources(0,716-240*r,r)
    if(W>1500)local(539,589,1.45,()=>commands(0,0,(W-568)/1.45))
    else if(W>1110)commands(495,571,W-517)
    else local(412,580,(W-414)/704,()=>commands(0,0,688))
  })
}

function board(w,h,title){
  c.fillStyle=grad(0,0,w,h,'#121c34','#22375a','#10182c');c.fillRect(0,0,w,h)
  star(51,47,26);label(title,96,48,33)
  path('M36 87 H'+(w-36),null,gold,1)
}
function sheet(){
  board(1536,980,'Invisible Wars    /    Minister     ·     Combat artwork')
  resources(36,108,1.22,16,9,5)
  ribbon(687,126,1.18,'haste')
  ;['knight','bible','scholar','archaeologist','prodigal'].forEach((key,i)=>{
    img(key,700+145*i,274,71,key==='bible'?52:68)
    label(['Future Knight','Minister','Bible Scholar','Archaeologist','Prodigal Son'][i],733+i*145,365,16,'center')
  })
  path('M36 427 H1500',null,'#b09a76',1)
  ;['idle','hover','selected','pressed','disabled'].forEach((s,i)=>{
    const y=461+75*i
    label(s[0].toUpperCase()+s.slice(1),46,y+29,20,'left',gold)
    tab(171,y-8,197,'Specials','bible',s)
    row(401,y+4,418,skills[1],s)
  })
  label('Review parchment',887,465,22,'left',gold)
  stretch('parchment',902,500,553,202)
  img('scroll-end',884,485,49,235);img('scroll-end',1422,485,49,235)
  ;['primary','secondary','gap'].forEach((key,i)=>{
    img('target-'+key,864+i*204,749,193,61)
    label(['Target','Neighbor','Gap'][i],960+i*204,830,18,'center')
  })
  stretch('tooltip',175,854,654,90)
  label('Cast Out needs 6 Faith. You have 4.',222,899,21)
  ;['attack','gifts','items','orders','inspect','lock','star','rosette'].forEach((key,i)=>img(key,871+i*80,882,52))
}
function continuity(){
  board(1600,854,'Hero portraits    /    Origin artwork and combat insignia')
  const cast=[
    ['Pastor Jonah Bell','Minister','MinisterOrigin1','jonah-bell','bible'],
    ['Elias Vale','Future Warrior','Bread3','elias','knight','#188e94'],
    ['Màiri Fraser','Bible Scholar','Mairi1','mairi','scholar','#804da9'],
    ['Dr. Mateo Quispe','Archaeologist','Mateo4','mateo','archaeologist','#cc904e'],
    ['Daniel Ríos','Prodigal Son','ProdigalSonOrigin1','daniel','prodigal','#a43446']
  ]
  cast.forEach(([name,role,scene,portrait,emblem,tint],i)=>{
    const x=48+i*304
    if(tint){
      img('medallion',x+16,148,256)
      c.save();c.beginPath();c.arc(x+144,276,111,0,Math.PI*2);c.clip()
      img('enamel',x+16,148,256);c.globalCompositeOperation='multiply'
      c.fillStyle=tint;c.fillRect(x,140,288,280);c.restore()
    }else img('rays',x-33,98,354)
    img(portrait,x+9,145,270)
    img(emblem,x+2,335,91,emblem==='bible'?62:91)
    label(name,x+144,474,26,'center')
    label(role,x+144,514,22,'center',gold,280,'italic')
    img(scene,x,573,288,162)
    label(scene,x+144,777,18,'center',ivory,280,'normal')
  })
}
function options(){
  board(1680,800,'Combat options    /    Layout studies')
  label('Specials    ·    2–6 of 6',58,145,23,'left',gold)
  const choices=skills.slice(1)
  choices.splice(3,0,['Offering','rebuke',0])
  choices.forEach((s,i)=>row(54,185+55*i,461,s,i===0?'selected':'idle'))
  img('vine',27,165,106,311)
  stretch('tooltip',68,465,442,71)
  label('Try to bind the Warrior and Bowman',98,490,17,'left',ivory,335,'italic bold')
  label('2 enemy phases  ·  3 on a critical',98,514,16,'left',gold,328,'italic')
  label('Attack    ·    Warrior',597,145,23,'left',gold)
  stretch('row',591,178,740,61)
  label('18 / 18 HP     ·     Guard 2     ·     Soak 1     ·     Level 9     ·     Strike 5',629,209,18)
  ;['Easy','Medium','Hard','Very Hard'].forEach((name,i)=>{
    const x=584+202*i
    tab(x,254,205,name,null,i===1?'selected':'idle')
    label(['Miss  ·  Strike 1','Hit  ·  Strike 2','Hit  ·  Strike 3','Crit  ·  Strike 4'][i],x+96,355,17,'center')
  })
  label('Defense    ·    Companion commands',598,425,23,'left',gold)
  ;['Block','Reactions','Gifts','Items','Orders','Inspect'].forEach((text,i)=>{
    tab(583+i*173,455,175,text,[null,null,'gifts','items','orders','inspect'][i],i===1?'selected':'idle')
  })
  path('M46 581 H1634',null,'#b09a76',1)
  label('Turn order',54,643,23,'left',gold)
  label('80%    /    100%    /    150%',54,688,16)
  ;[.8,1,1.5].forEach((k,i)=>local([265,638,1050][i],674,k*.81,()=>ribbon(0,-45,1,i===2?'haste':'normal')))
}
function render(){
  proof('minister',1920,1080,()=>battle(1920,1080))
  proof('wide',1680,720,()=>battle(1680,720))
  proof('boss',1024,768,()=>battle(1024,768,true))
  proof('artwork',1536,980,sheet)
  proof('options',1680,800,options)
  proof('heroes',1600,854,continuity)
}
async function run(){
  await Promise.all(Object.entries(inputs).map(async ([k,url])=>{
    const a=new Image();src[k]=a
    await new Promise((ok,bad)=>{a.onload=ok;a.onerror=()=>bad(Error(k));a.src=url})
  }))
  sources();decorations()
  render()
  return {images,info}
}
run().catch(e=>({error:e.stack})).then(result=>{
 const pre=document.createElement('pre')
 pre.textContent=JSON.stringify(result)
 document.body.replaceChildren(pre)
})
