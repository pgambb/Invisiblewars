"""Blender 4.2 -b -P art/blender/elias.py -- proof (or full0 then full1)."""
import sys, json, math as m, bpy as b
from pathlib import Path
from mathutils import Vector as V, Matrix as M
from bpy_extras.object_utils import world_to_camera_view as project
sys.path.insert(0,str(Path(__file__).parent))
import celestial as c
from celestial import shell,facet,rod,gem,material,bone,rot
out=c.root/'art/blender/Elias'
out.mkdir(exist_ok=True)
unity=c.root/'Invisible Wars/Assets/Content/Resources/PrototypeArt'
batch=sys.argv[-1]
if batch not in ('proof','full0','full1','guard'):raise ValueError('Choose proof, full0 or full1')
full=batch.startswith('full') or batch=='guard'
c.setup_scene()
s=c.s;cam=c.cam;c.bound=[];c.joints={};c.title='Elias Vale'
steel,silver,teal,cloth,gold,dark,ivory,black,hide,shadow,light,edge=[material(h) for h in '44566B A2ADBD 175C60 197477 C99A50 242532 F5F1DE 090F18 39292B 273747 406678 D4E1EE'.split()]
ice=material('B9F5FF',.58);white=material('ffffff',1.65)
variants=[]
def option(bit,on,start):
    variants.extend((o,bit,on) for o,_ in c.bound[start:])
def count():return len(c.bound)
def plate(g,a,y,pts,th=.05,bulge=.035,name='Steel'):
    return facet(g,a,[(x,y,z) for x,z in pts],th,name,bulge)
def band(g,a,z,w,h,d,y=0,x=0,drop=0):
    return shell(g,a,[(z,w,d,y,x,drop),(z+h,w,d,y,x,drop)],12,edge=.009)
base=bone('Root',(0,0,2))
body=bone('Breastplate',(0,0,2.35),base)
head=bone('Helmet',(0,0,4),body)
shell(body,dark,[(2,.45,.33),(3.5,.72,.39),(3.87,.59,.36),(4.2,.3,.29)])
for i in range(3):
    z=2.43+i*.31;w=.53+i*.07
    shell(body,light,[(z,w,.4,0,0,.14),(z+.065,w+.055,.45,0,0,.14),(z+.43,w+.058,.39,0,0,.14)],10)
shell(body,steel,[(3.04,.69,.44,0,0,-.15),(3.49,.95,.58,0,0,-.1),(3.79,.88,.47),(3.97,.48,.32)])
for d in [-1,1]:
    facet(body,light,[(0,-.57,3.59),(.43*d,-.54,3.94),(.9*d,-.31,3.71),(.7*d,-.39,3.37),(.38*d,-.52,3.18),(0,-.52,3.36)],.09,'Cuirass',.085)
rod(body,gold,(0,-.52,3.58),(0,-.695,3.58),.136,.145,4,'Socket')
gem(body,gold,0,-.68,3.58,.214,.27,.09);gem(body,white,0,-.746,3.58,.127,.154,.055)
band(base,hide,2.19,.635,.25,.455)
plate(base,gold,-.469,[(-.45,2.4),(.45,2.4),(.4,2.23),(-.4,2.23)],.12)
gem(base,gold,0,-.53,2.31,.235,.192,.092)
shell(base,dark,[(1.8,.58,.36),(2.21,.62,.42)])
for d in [-1,1]:
    facet(base,teal if d>0 else cloth,[(.005*d,-.46,2.23),(.22*d,-.44,2.23),(.33*d,-.58,1.12),(.025*d,-.64,.88-.09*d)],.032,'Split tabard',.052)
    for i in range(2):
        z=2.12-i*.25
        facet(base,steel,[(d*x,y,z+dz) for x,y,dz in [(.34,-.42,0),(.59,-.25,.13),(.87+.08*i,-.15,-.21),(.38,-.46,-.37)]],.44,'Tasset',.04)
    leg=bone('Thigh'+str(d),(.37*d,0,1.93),base)
    shin=bone('Boot'+str(d),(.61*d,0,1.2),leg)
    rod(leg,dark,(.36*d,0,2),(.61*d,0,1.17),.315,.25)
    shell(shin,steel,[(.24,.24,.24,0,.75*d),(.48,.216,.22,0,.73*d),(.97,.309,.318,0,.64*d),(1.22,.24,.254,0,.61*d)],8)
    shell(shin,shadow,[(.02,.315,.48,-.117,.78*d),(.22,.31,.45,-.12,.78*d),(.38,.247,.28,0,.75*d)],8,edge=.023)
    shell(shin,steel,[(.26,.303,.37,-.045,.762*d),( .47,.24,.26,0,.73*d)],8)
    plate(shin,silver,-.292,[(d*(.606+x),z) for x,z in [(-.26,1.18),(-.13,1.42),(.12,1.47),(.275,1.19),(.2,1.03),(-.04,.96)]],.19,.143,'Knee')
# Helmet and gorget
shell(head,steel,[(3.99,.34,.36),(4.31,.49,.46),(4.71,.506,.51),(4.92,.365,.383),(5.01,.19,.22)],12)
for d in [-1,1]:
    rod(head,shadow,(.42*d,.02,4.37),(.548*d,.02,4.37),.156,.131,6)
    rod(head,steel,(.535*d,.02,4.37),(.565*d,.02,4.37),.09,.079,6)
    def cheek(a,pts):
        return facet(head,a,[(x*d,y,z) for x,y,z in pts],.133,'Salvation',.012)
    cheek(black,[(0,-.57,4.61),(.387,-.389,4.63),(.353,-.37,4.39),(0,-.572,4.32)])
    cheek(ice,[(.057,-.57,4.44),(.279,-.47,4.525),(.238,-.484,4.458),(.064,-.56,4.404)])
    cheek(silver,[(0,-.62,4.57),(.479,-.355,4.61),(.414,-.345,4.78),(0,-.54,4.806)])
    cheek(steel,[(0,-.59,4.332),(.37,-.398,4.43),(.465,-.25,4.29),(.28,-.32,4.03),(0,-.493,4.004)])
    cheek(light,[(0,-.62,4.331),(.28,-.48,4.393),(.189,-.47,4.05),(0,-.52,4.01)])
for i,a in enumerate([teal,cloth]):
    shell(body,a,[(3.81+.126*i,.485,.443,0,0,.08),(3.93+.11*i,.586,.541,0,0,.071),(4.026+.085*i,.504,.46)],12)
for i in range(2):
    g=bone('Silk'+str(i),(0,.33,3.96),body)
    rows=[]
    for j,(y,z) in enumerate([(.31,4),(.96,4.07),(1.68,4.21),(2.29,4.13),(3.37,3.82)]):
        z-=i*j*.154;y-=i*j*.096;x=.16*i+.09*m.sin(j*2)-j*.151;w=.174 if j in (1,2,3) else .085
        rows.extend([(x,y,z-w),(x+.066,y+.08,z),(x,y+(.3 if j==4 else 0),z+w)])
    silk=c.mesh('Wind silk',g,cloth if not i else teal,rows,[(j,j+1,j+4,j+3) for j in range(11) if j%3!=2])
    silk.modifiers.new('Hem','SOLIDIFY').thickness=.023
for d in [-1,1]:
    p=V((.89*d,0,3.59));q=V((1.23*d,-.115,2.88));r=V((1.31*d,-.69,2.31)) if d<0 else V((1.139,-.964,2.76))
    arm=bone('Arm'+str(d),p,body);el=bone('Elbow'+str(d),q,arm);hand=bone('Grip'+str(d),r,el)
    rod(arm,dark,p,q,.302,.216)
    for z,a,w in [(3.35,gold,.46),(3.429,shadow,.466),(3.515,silver,.478)]:
        shell(arm,a,[(z,w,.52,0,d*.992,.106),(z+.148,w*.99,.501,0,d*.977,.082),(z+.416,w*.55,.31,0,d*.897,.016)],8,edge=.019)
    start=count()
    shell(arm,gold,[(3.61,.488,.536,0,d*.979,.117),(3.71,.458,.52,0,d*.953,.122)],8)
    option(2,True,start)
    def bracer(a,k,l,u,v):rod(el,a,q.lerp(r,k),q.lerp(r,l),u,v)
    bracer(dark,-.12,1,.219,.17);bracer(gold,.073,.169,.26,.272);bracer(steel,.166,.8,.284,.199);bracer(silver,.72,.83,.214,.207)
    start=count();bracer(gold,.38,.54,.273,.253);option(2,True,start)
    rod(hand,dark,r+V((0,0,-.147)),r+V((0,0,.15)),.161,.17)
    for j in range(4):
        z=(j-1.5)*.072
        rod(hand,shadow,r+V((d*.114,-.086,z)),r+V((-.055*d,-.135,z)),.056,.044,6,'Finger')
        rod(hand,dark,r+V((-.055*d,-.135,z)),r+V((-.117*d,-.021,z)),.044,.046,6)
    rod(hand,steel,r+V((-.155*d,-.018,.096)),r+V((-.036*d,-.17,.028)),.064,.06)
    if d<0:
        blade=bone('Spirit',r,hand)
        def h(z):return r+V((0,0,z))
        rod(blade,hide,h(-.46),h(.297),.071)
        for i in range(11):rod(blade,dark,h(-.43+i*.066),h(-.415+i*.066),.075)
        rod(blade,gold,h(-.515),h(-.404),.099,.112)
        facet(blade,gold,[r+V((x,-.084,z)) for x,z in [(-.49,.18),(-.445,.323),(0,.392),(.445,.323),(.49,.18),(.426,.152),(.305,.222),(-.305,.222)]],.168,'Quillons')
        for upgraded in (False,True):
            start=count();w=.169 if upgraded else .144;length=2.55 if upgraded else 2.36
            facet(blade,silver,[r+V((x,-.034,z)) for x,z in [(-w,.318),(-w*.86,length-.414),(0,length),(w*.86,length-.414),(w,.318)]],.068,'Double edge',.009)
            for side in [-1,1]:
                facet(blade,ice,[r+V((x,side*.044-.008,z)) for x,z in [(-.028,.348),(-.021,length-.44),(0,length-.278),(.021,length-.44),(.028,.348)]],.016,'Fuller',.003)
            if upgraded:
                rod(blade,gold,h(.309),h(.551),.174,.11,6)
            option(1,upgraded,start)
    else:
        shield=bone('Faith',r,hand)
        rod(shield,hide,r-V((0,0,.32)),r+V((0,0,.32)),.052)
        for j in [-1,1]:
            rod(shield,gold,r+V((0,0,.28*j)),r+V((0,-.262,.28*j)),.051)
            rod(shield,hide,r+V((-.29,-.218,.194*j)),r+V((.265,.282,.18*j)),.048)
            rod(shield,hide,r+V((.265,.282,.18*j)),r+V((.48,-.203,.194*j)),.048)
        for rnd in (False,True):
            start=count()
            outline=[(.9*m.sin(t*m.tau/16),.9*m.cos(t*m.tau/16)) for t in range(16)] if rnd else [(0,1),(.76,.669),(.686,-.29),(.45,-.657),(0,-1.076),(-.45,-.657),(-.686,-.29),(-.76,.669)]
            for k,y,a in [(1,-.319,gold),(.961,-.372,gold),(.864,-.4,teal)]:
                facet(shield,a,[r+V((x*k,y,z*k)) for x,z in outline],.131,'Faith rim',.036)
            option(4,rnd,start)
        for w,z1,z2 in [(.086,-.61,.641),(.418,.136,.302)]:
            facet(shield,ivory,[r+V((x,-.476,z)) for x,z in [(-w,z1),(w,z1),(w,z2),(-w,z2)]],.071,'Cross',.014)
if batch=='guard':
    import elias_guard
    elias_guard.prepare(c)
actor=c.rig()
def equip(mask):
    for o,bit,on in variants:o.hide_render=o.hide_viewport=(bool(mask&bit)!=on)
    b.context.view_layer.update()
def pose(clip,i,n):
    s.frame_set(n)
    def key(k,mat):
        p=actor.pose.bones[k];p.matrix_basis=mat
        for path in ('location','rotation_quaternion'):p.keyframe_insert(data_path=path,frame=n)
    swing=clip=='Attack';step=clip=='Walk';up=clip=='Overhead';fall=clip=='Fall';victory=clip=='Victory'
    a=[0,.12,.3,.67,.95,1,.88,.64,.25,0][i] if swing else 0
    g=([0,.35,.78,1,.82,.55,0][i] if clip=='Guard' else 0)
    recoil=[.29,1,0][i] if clip=='Hit' else 0
    t=(i+1)/3 if up else 0
    v=i/4 if victory else 0
    f=i/5 if fall else 0
    phase=m.sin(m.tau*i/6)
    key(base,M.Translation((0,-.226*a+f*.52,-.166*t-1.65*f**2-.092*g+.08*abs(phase)*step))@rot(-1.46*f))
    key(body,rot(.14*a-.24*recoil+.11*g+.1*t,0,-.16*a-.12*g))
    key(head,rot(-.093*a+.13*t-.26*v,0,-.21*a+.13*g))
    key('Arm-1',rot(-1.04*a-.96*v+.06*g,-.1*a,+.12*a))
    key('Elbow-1',rot(-.21*a-.21*v))
    ang=[2.18,1.18,.31,.59,2.24,2.97,3.58,3.18,2.64,2.18][i] if swing else 2.18-.17*g-.93*v-.25*t
    key('Grip-1',rot(ang,.71*(1-a)*(1-v),-.51*(1-a)+.46*a))
    key('Arm1',M.Translation((-.17*t,0,.195*t))@rot(-.41*g-1.83*t+.27*a,.2*t,-.11*g))
    key('Elbow1',rot(.41*g+.24*t))
    key('Grip1',rot(-.05,-.13,-.115+.27*g))
    for j in range(2):
        d=2*j-1
        key('Thigh'+str(d),rot(d*(.41*phase*step+.135*a+.04*t)))
        key('Boot'+str(d),rot(-.18*t-.27*max(0,-phase*d)*step))
        key('Silk'+str(j),rot(.091*m.sin(i*1.047+j*1.7)+.21*a-.141*g+.24*t+.097*v+.082*recoil,0,.08*m.cos(i+j)))
    s.frame_set(n)
def view(angle,scale=8.56,z=2.46):
    cam.location=(13*m.sin(angle),-13*m.cos(angle),z+1.86)
    cam.rotation_euler=(V((0,0,z))-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.ortho_scale=scale
frames={}
n=1
for clip,num in [('Guard',7),('Attack',10),('Overhead',3),('Fall',6),('Hit',3),('Idle',6),('Victory',5),('Walk',6)]:
    s.timeline_markers.new(clip,frame=n)
    for i in range(num):
        pose(clip,i,n);frames[clip,i]=n;n+=1
s.frame_end=n-1;s.frame_set(1);equip(0)
view(-.48,6.15)
s.render.resolution_x=s.render.resolution_y=960
if batch in ('proof','full0'):
    for side,angle in [('Quarter',-.48),('Front',0),('Rear',m.pi),('Side',-1.57)]:
        view(angle,7.5 if side=='Side' else 6.15)
        c.render(out/(side+'.png'),960)
view(.63)
cam.data.shift_x=-.037
if not full:sys.exit(0)
# Off-axis breeze keeps both scarf tails readable on the battle camera side.
for (clip,i),n in frames.items():
    s.frame_set(n)
    for j in range(2):
        p=actor.pose.bones['Silk'+str(j)]
        wind=-.356-.062*j
        if clip=='Fall':wind-=i*.116
        p.matrix_basis=rot(0,0,wind)@p.matrix_basis
        p.keyframe_insert(data_path='rotation_quaternion',frame=n)
s.frame_set(1)
import shutil
marks=[]
masks=c.root/'Invisible Wars/Assets/Resources/Elias'
masks.mkdir(exist_ok=True)
def prefix(mask):
    return ('KnightTempered' if mask&1 else 'KnightBlade')+('Bronze' if mask&2 else '')+('Round' if mask&4 else '')
if batch=='guard':
    elias_guard.bake(c,actor,equip,prefix,(ice,white,silver,ivory,gold))
    sys.exit(0)
def pass_frames(mask,matte):
    equip(mask);pre=prefix(mask)
    for (clip,i),frame in frames.items():
        if matte and clip=='Walk':continue
        s.frame_set(frame)
        key=f'{pre}{clip}_{i:02}'
        path=(masks if matte else unity)/(key+'.png')
        if not matte and (clip,i) in [('Attack',5),('Guard',3)]:
            o=next(o for o,_ in c.bound if o.name.startswith('Double edge' if clip=='Attack' else 'Faith rim') and not o.hide_render)
            points=[project(s,cam,o.matrix_world@v.co) for v in o.data.vertices]
            point=min(points,key=lambda p:p.x) if clip=='Attack' else sum(points,V())/len(points)
            assert 0<point.x<1 and 0<point.y<1,point
            marks.append(dict(clip=pre+clip,x=round(point.x,5),y=round(point.y,5)))
        c.render(path,256 if matte else 384)
        if not mask and not matte:
            alias={'Walk':f'BoardHeroWalk_{i:02}','Hit':f'WarriorHit_{i:02}','Fall':f'WarriorFall_{i:02}'}.get(clip)
            if clip=='Guard' and i==0:alias='BoardHeroIdle'
            if alias:shutil.copyfile(path,unity/(alias+'.png'))
if batch=='full0':
    b.context.preferences.filepaths.save_version=0
    b.ops.wm.save_as_mainfile(filepath=str(out/'Elias.blend'))
    view(-.36,5.85);c.render(unity/'FutureWarriorPortrait.png',512)
    view(.63);cam.data.shift_x=-.037
(c.root/'work/HeroReview').mkdir(parents=True,exist_ok=True)
start=int(batch[-1])
for mask in range(start,8,2):pass_frames(mask,False)
(c.root/'work/HeroReview'/f'marks{start}.json').write_text(json.dumps(marks))
if start==1:
    contacts=sum([json.loads((c.root/'work/HeroReview'/f'marks{i}.json').read_text()) for i in (0,1)],[])
    assert len(set(x['clip'] for x in contacts))==16
    (unity/'KnightContacts.json').write_text(json.dumps({'attacks':sorted(contacts,key=lambda x:x['clip'])},indent=2)+'\n')
s.render.engine='BLENDER_WORKBENCH'
s.display.shading.color_type='OBJECT';s.display.shading.light='FLAT'
s.display.shading.show_cavity=False;s.display.shading.show_shadows=False
s.display.shading.show_object_outline=False;s.display.render_aa='8'
s.view_settings.exposure=0
for o,group in c.bound:
    a=o.data.materials[0]
    o.color=(1,0,0,1) if a in (ice,white) and group!='Spirit' else (0,1,0,1) if group=='Spirit' and a in (ice,silver) else (0,0,1,1) if a==ivory else (1,0,1,1) if a==gold and group not in ('Spirit','Faith') else (0,0,0,1)
for mask in range(start,8,2):pass_frames(mask,True)

