"""Blender 4.2. Run with -b -P art/blender/celestial.py -- 0 [proof|full].
Each action is a marked take in the .blend timeline. Units are meters."""
import bpy as b, math as m, sys, random
from pathlib import Path
from mathutils import Vector as V, Matrix as M
args=sys.argv[sys.argv.index('--')+1:]
root=Path(__file__).resolve().parents[2]
review=root/'work/balance-v2/angels'
review.mkdir(exist_ok=True,parents=True)
styles=[
 ('Genesis','35424a','ad8050','29373c','3d2925','9823ff','d0b899','blade',1),
 ('Noah','382729','be5a24','2e2025','261918','ff3904','78503c','fire',1),
 ('Abraham','815128','e2ad53','574339','382321','ffad19','e4cf99','blade',1),
 ('Jacob','741f2c','aa8353','362833','27161e','cc1652','9c6660','twins',1),
 ('Joseph','637080','938572','212339','222435','8052fc','abb6bb','mask',1),
 ('Lucifer','e3d9b8','e6ab41','bdb5a2','e2ad55','ffe087','faf4db','light',1),
 ('Nebo','434351','b6a992','222634','252334','664aff','756384','hammer',1.16)]
def color(h):return tuple((q/255)**2.2 for q in bytes.fromhex(h))+(1,)
def material(h,em=0):
    mat=b.data.materials.new(h)
    mat.diffuse_color=color(h)
    mat.use_nodes=True
    n=mat.node_tree.nodes.get('Principled BSDF')
    n.inputs['Base Color'].default_value=color(h)
    n.inputs['Roughness'].default_value=.55
    n.inputs['Specular IOR Level'].default_value=.24
    if em:
        n.inputs['Emission Color'].default_value=color(h)
        n.inputs['Emission Strength'].default_value=em
    return mat
def tint(h,f):return ''.join('%02x'%min(255,int(c*f)) for c in bytes.fromhex(h))
def bone(name,p,parent=None):
    joints[name]=(V(p),parent)
    return name
def mesh(name,group,a,v,f):
    data=b.data.meshes.new(name)
    data.from_pydata(v,[],f);data.update()
    o=b.data.objects.new(name,data)
    s.collection.objects.link(o)
    data.materials.append(a)
    bound.append((o,group))
    return o
def shell(g,a,rows,n=10,name='Plate',edge=0):
    # z, width, depth, y offset, x offset, dipped front
    v=[];f=[]
    for row in rows:
        z,w,d,y,x,drop=(list(row)+[0]*6)[:6]
        for i in range(n):
            t=i*m.tau/n
            v.append((x+w*m.sin(t),y-d*m.cos(t),z-drop*max(0,m.cos(t))**4))
    for j in range(len(rows)-1):
        for i in range(n):
            k=j*n+i;l=j*n+(i+1)%n
            f.append((k,l,l+n,k+n))
    f.extend([tuple(range(n-1,-1,-1)),tuple(range(len(v)-n,len(v)))])
    o=mesh(name,g,a,v,f)
    if edge:
        mod=o.modifiers.new('Edge','BEVEL');mod.width=edge;mod.segments=1
    return o
def facet(g,a,pts,th=.04,name='Facet',bulge=.022):
    pts=[V(p) for p in pts]
    c=sum(pts,V())/len(pts)
    n=len(pts)
    if (pts[1]-pts[0]).cross(pts[2]-pts[0]).y>0:pts.reverse()
    verts=pts+[p+V((0,th,0)) for p in pts]+[c-V((0,bulge,0))]
    faces=[(i,(i+1)%n,2*n) for i in range(n)]+[(i,n+i,n+(i+1)%n,(i+1)%n) for i in range(n)]+[tuple(range(2*n-1,n-1,-1))]
    return mesh(name,g,a,verts,faces)
def rod(g,a,p,q,r,r2=None,n=8,name='Link'):
    p,q=V(p),V(q)
    axis=(q-p).normalized()
    u=axis.orthogonal().normalized();w=axis.cross(u)
    vv=[pt+rad*(m.cos(i*m.tau/n)*u+m.sin(i*m.tau/n)*w) for pt,rad in [(p,r),(q,r if r2 is None else r2)] for i in range(n)]
    return mesh(name,g,a,vv,[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)]+[tuple(range(n-1,-1,-1)),tuple(range(n,2*n))])
def gem(g,a,x,y,z,w,h,depth):
    facet(g,a,[(x,y,z+h),(x-w,y,z),(x,y,z-h),(x+w,y,z)],.04,'Cut stone',depth)
def body():
    bone('Root',(0,0,.09))
    bone('Spine',(0,0,1.86),'Root')
    bone('Head',(0,0,3.44),'Spine')
    g='Spine'
    shell(g,dark,[(1.58,.44,.31),(2.27,.44,.31),(2.86,.69,.38),(3.19,.74,.36),(3.37,.39,.28)])
    shell(g,steel,[(1.98,.43,.34),(2.4,.485,.34),(2.98,.774,.45),(3.23,.722,.4),(3.42,.326,.294)],12,'Cuirass')
    shell(g,gold,[(1.92,.52,.38),(2.02,.52,.38)],12,'Girdle')
    shell(g,steel,[(3.33,.39,.31),(3.55,.32,.29)],10,'Gorget')
    shell(g,gold,[(3.35,.395,.32),(3.4,.395,.32)],10)
    gem(g,gold,0,-.397,1.98,.168,.145,.05)
    for k in range(3):
        z=2.12+k*.202;w=.465+k*.059
        shell(g,steel,[(z,w,.364+k*.023,0,0,-.11),(z+.184,w+.049,.385+k*.024,0,0,-.11)],10,'Lame')
        shell(g,gold if k==0 else rim,[(z,w+.01,.37+k*.023,0,0,-.11),(z+.034,w+.018,.377+k*.023,0,0,-.11)],10)
    for d in (-1,1):
        def front(a,pts,dy=0):return facet(g,a,[(d*x,y+dy,z) for x,y,z in pts])
        front(steel,[(.01,-.483,3.21),(.48,-.355,3.33),(.77,-.24,3.07),(.63,-.34,2.8),(.27,-.46,2.72),(.03,-.46,2.88)])
        front(gold,[(.02,-.501,3.17),(.47,-.39,3.38),(.62,-.28,3.36),(.1,-.52,3.096)])
        front(gold,[(.22,-.49,2.762),(.54,-.392,2.82),(.47,-.44,2.756),(.28,-.49,2.727)])
        for j in range(3):
            z=1.96-j*.207
            front(steel,[(.15,-.36,z),(.49+.078*j,-.24,z),(.684+.083*j,-.31,z-.34),(.3,-.402,z-.22)])
            front(gold,[(.298,-.416,z-.225),(.69+.083*j,-.325,z-.35),(.63+.083*j,-.345,z-.28),(.33,-.414,z-.185)])
        for j in range(2):
            x=.34+j*.24
            front(fire if kind==1 else dark,[(x,-.514,3.15), (x+.066,-.51,3.012),(x+.01,-.509,3.03),(x+.095,-.51,2.889),(x+.044,-.51,3.006),(x+.091,-.51,3.0)])
    gem(g,gold,0,-.52,2.989,.233,.334,.059)
    gem(g,dark,0,-.573,2.989,.186,.271,.038)
    gem(g,crystal,0,-.61,2.989,.141,.214,.095)
    facet(g,cloth,[(-.2,-.395,1.93),(-.315,-.49,.97),(-.13,-.474,1.104),(-.088,-.482,.66),(.02,-.53,.85),(.15,-.47,.81),(.129,-.48,1.205),(.264,-.48,1),(.205,-.402,1.928)],.044,'Torn tabard',.086)
    facet(g,gold,[(-.055,-.47,1.92),(0,-.577,1.38),(.055,-.47,1.92)])
    for d in [-1,1]:
        x=d*.416
        leg=bone('Leg'+str(d),(x,0,1.69),'Root')
        shell(leg,dark,[(.64,.19,.22,.02,x*1.28),(.99,.237,.232,-.08,x*1.15),(1.62,.284,.29,0,x),(1.89,.224,.23,0,x)],8)
        x*=1.28
        shell(leg,steel,[(.17,.221,.245,0,x),(.46,.184,.186,0,x),(.876,.236,.224,-.073,x),(.95,.206,.21,-.066,x)],8,'Greave')
        for z in (.257,.802):
            shell(leg,gold,[(z,.233,.266,-.042,x,0.04),(z+.055,.231,.266,-.042,x,0.04)],8)
        gem(leg,gold,x,-.28,.93,.231,.245,.07);gem(leg,steel,x,-.318,.96,.198,.2,.075)
        shell(leg,steel,[(.049,.259,.402,-.127,x),(.203,.257,.398,-.127,x),(.326,.197,.233,0,x)],8,'Sabatons',.024)
        shell(leg,ink,[(0,.267,.419,-.128,x),(.081,.266,.415,-.127,x)],8)
def face():
    g='Head'
    shell(g,skin,[(3.48,.181,.18,-.143),(3.59,.269,.277,-.054),(3.83,.348,.339,-.022),(4.07,.342,.336,.004),(4.223,.274,.267),(4.29,.084,.12)],10,'Jaw')
    for d in [-1,1]:
        def f(a,p): facet(g,a,[(d*x,y,z) for x,y,z in p],.046,'Face',.008)
        f(ink,[(.023,-.38,3.896),(.29,-.262,3.98),(.215,-.324,3.859),(.088,-.37,3.841)])
        f(eye,[(.056,-.398,3.879),(.246,-.332,3.932),(.18,-.368,3.875),(.091,-.396,3.853)])
        f(hair,[(.009,-.396,3.907),(.239,-.34,4.006),(.32,-.26,4.005),(.089,-.407,3.876)])
        f(skin,[(.094,-.36,3.816),(.292,-.26,3.841),(.22,-.297,3.68)])
        f(skin,[(.297,-.056,3.92),(.409,-.028,3.941),(.354,-.08,3.731),(.287,-.083,3.717)])
        for j in range(4):
            z=4.26-.127*j
            f(hair if j%2==0 else locks,[(.05+.056*j,-.306+.077*j,z+.03),(.287,-.238+.075*j,z-.132),(.388,-.087+.068*j,z-.29),(.433,.403,z-.47),(.264,.571,z-.693),(.305,.39,z+.03)])
        if kind in (2,5,6):
            f(gold,[(.16,-.32,4.07),(.411,-.132,4.362),(.337,-.12,4.018)])
    shell(g,hair,[(3.32,.22,.13,.358),(3.78,.39,.25,.22),(4.181,.389,.386,.06),(4.339,.232,.278,.04)],9,'Mane')
    for j in range(5):
        x=(j-2)*.112
        facet(g,locks if j%2 else hair,[(x-.106,-.28,4.144),(x,-.358,4.018+.044*abs(j-1)),(x+.114,-.284,4.16),(x+.167,-.062,4.34),(x+.079,.183,4.435-.043*abs(j-2)),(x-.104,.03,4.31)],.16,'Swept crest',.096)
    facet(g,skin,[(0,-.382,3.925),(-.069,-.367,3.754),(0,-.444,3.742),(.072,-.367,3.754)],.04,'Nose',.052)
    facet(g,ink,[(-.148,-.325,3.642),(-.02,-.36,3.689),(.14,-.34,3.66),(.02,-.363,3.657)],.015,'Frown',.005)
    for j in range(-2,3):
        x=.123*j
        facet(g,locks if j%2 else hair,[(x-.127,.477,4.116),(x,.626,4.241),(x+.114,.591,4.039),(x+.155,.654,3.692),(x+.071,.68,3.2+.068*abs(j)),(x-.165,.589,3.616)],.092,'Mane',-.115)
    if kind==4:
        facet(g,rim,[(0,-.427,3.83),(-.303,-.302,3.79),(-.23,-.321,3.55),(0,-.421,3.425),(.237,-.313,3.55),(.303,-.302,3.79)],.1,'Veil',.119)
        for x in [-.128,0,.128]:gem(g,ink,x,-.533,3.639,.027,.11,.012)
    if kind==5:gem(g,gold,0,-.4,4.058,.083,.189,.036)
def wing(d):
    suffix=str(d)
    def pt(x,y,z):return V((d*x*span,y,z))
    root=bone('Scapula'+suffix,pt(.38,.247,3.164),'Spine')
    elbow=bone('Elbow'+suffix,pt(1.09,.51,3.71),root)
    wrist=bone('Wrist'+suffix,pt(1.66,.527,4.575),elbow)
    rod(root,wingmat[0],joints[root][0],joints[elbow][0],.226,.267)
    rod(elbow,wingmat[1],joints[elbow][0],joints[wrist][0],.27,.188)
    facet(wrist,wingmat[1],[pt(1.41,.32,4.311),pt(1.59,.32,4.787),pt(1.869,.322,4.629),pt(2.951,.296,3.14),pt(1.12,.373,2.747)],.32,'Wing bow',.074)
    for layer in range(3):
        g=bone(['Primaries','Secondaries','Coverts'][layer]+suffix,pt(1.65,.52,4.484),wrist)
        for j in range(10):
            if layer==0 and (j==6+(1 if d>0 else 0) or (kind==3 and j in [3,8])):continue
            t=j/9
            x=1.145+t*1.31;z=3.49+.87*m.sin(t*2.55)-t*.81
            x+=layer*(1.68-x)*.32;z+=layer*.213
            p=pt(x,.395-layer*.144,z)
            q=pt(.674+t*3.062,.64-layer*.195,1.365-.59*m.sin(2.91*t)+.734*t**6)
            q=p+(q-p)*(1-.244*layer)*rng.uniform(.88,1.066)
            if t>.8:q.z+=.365*layer
            side=V((d*(p.z-q.z),0,d*(q.x-p.x))).normalized()*(.257-layer*.014)
            axis=q-p
            edge=q-axis*.267
            contour=[p-side*.41,p+side*.404,p+axis*.35+side,edge+side*.74]
            if (j+kind+layer)%4==1:contour+=[q-axis*.185+side*.547,q-axis*.21+side*.115,q-axis*.13+side*.4]
            contour+=[q,q-axis*.241-side*.723,p+axis*.38-side]
            facet(g,wingmat[(j+layer+rng.randrange(2))%3],contour,.077,'Feather',.085)
            if layer>0:
                back=[V((v.x,1.01+.115*layer-.054*abs(v.x),v.z)) for v in contour]
                facet(g,wingmat[(j+layer)%3],back,.059,'Dorsal feather',-.077)
            if j%4==1:
                facet(g,gold if kind==5 else wingmat[3],[q,edge+side*.74,edge+side*.59-V((0,.047,0))],.01,'Worn edge')
def arm(d):
    suffix=str(d);x=.831*d
    shoulder=V((x,0,3.12));elbow=V((1.087*d,-.098,2.445));palm=V((1.09*d,-.512,1.866))
    a=bone('Upper'+suffix,shoulder,'Spine')
    fore=bone('Bracer'+suffix,elbow,a)
    hand=bone('Hand'+suffix,palm,fore)
    rod(a,skin,shoulder,elbow,.282,.211)
    rod(a,dark,shoulder,shoulder.lerp(elbow,.62),.325,.31)
    shell(a,steel,[(2.914,.472,.428,0,x,.07),(3.231,.415,.4,0,x),(3.479,.247,.287,0,x-.053*d),(3.51,.117,.17,0,x-.082*d)],8,'Pauldron',.024)
    shell(a,gold,[(2.882,.493,.446,0,x,.07),(2.979,.473,.446,0,x,.066)],8)
    shell(a,gold,[(3.323,.343,.374,0,x),(3.368,.321,.344,0,x)],8)
    facet(a,gold,[(x-d*.398,-.341,3.117),(x-d*.29,-.301,3.371),(x+d*.04,-.219,3.54),(x+d*.329,-.197,3.361),(x+d*.48,-.194,2.93),(x+d*.195,-.401,3.018),(x-d*.093,-.473,2.876)],.13,'Mantle',.088)
    facet(a,steel,[(x-d*.346,-.38,3.149),(x-d*.273,-.36,3.364),(x+d*.034,-.27,3.51),(x+d*.3,-.247,3.344),(x+d*.43,-.23,3.036),(x+d*.175,-.456,3.094),(x-d*.087,-.524,2.962)],.093,'Mantle',.109)
    if kind in (1,3,6):gem(a,steel,x,-.426,3.221,.144,.42,.065)
    rod(fore,steel,elbow,palm,.252,.162)
    for t,r in [(.119,.268),(.786,.213)]:rod(fore,gold,elbow.lerp(palm,t),elbow.lerp(palm,t+.083),r,r*.95)
    rod(hand,dark,palm+V((0,0,.204)),palm-V((0,0,.146)),.178,.153,8,'Gauntlet')
    for i in range(4):
        y=palm.y+(i-1.5)*.082
        kn=V((palm.x+d*.154,y,palm.z-.064))
        bend=V((palm.x+d*.056,y,palm.z-.175))
        rod(hand,steel,kn,bend,.061,.055,6,'Finger')
        rod(hand,steel,bend,V((palm.x-d*.062,y,palm.z-.132)),.055,.04,6,'Grip')
    rod(hand,rim,palm+V((-.115*d,.083,.05)),palm+V((-.151*d,-.135,-.054)),.082,.059,6,'Thumb')
    if d==-1 or style=='twins':
        w=bone('Weapon'+suffix,palm,hand)
        def h(x,y,z=0):return palm+V((x,y,z))
        rod(w,leather,h(0,-.27),h(0,.649),.075,.07,10,'Grip')
        rod(w,gold,h(0,.598),h(0,.724),.121,.073)
        rod(w,gold,h(-.42,-.26),h(.42,-.26),.11,.11,6,'Guard')
        if style=='hammer':
            rod(w,leather,h(0,-.23),h(0,-1.536),.079)
            rod(w,rim,h(-.507,-1.366),h(.507,-1.366),.269,.269,8,'Judgment')
            for sign in [-1,1]:rod(w,gold,h(.427*sign,-1.366),h(.557*sign,-1.366),.327)
        else:
            length=1.746 if style=='twins' else 2.076
            for sign in (-1,1):
                mesh('Keen edge',w,blade if sign==1 else rim,[h(0,-.326,.082),h(.164*sign,-.326),h(.125*sign,-length+.33),h(0,-length),h(0,-length+.35,.063),h(0,-.326,-.057)],[(0,1,2,4),(2,3,4),(1,5,3,2)])
            if kind in (1,5):
                rod(w,fire,h(0,-.343,.066),h(0,-length+.093,.026),.043,.002)
                if kind==1:
                    for i in range(6):
                        y=-.424-i*.218
                        facet(w,fire,[h(-.074,y),h(.082,y),h(.178,y+.145,.306),h(.04,y-.13,.15)],.043,'Flame')
def rig():
    data=b.data.armatures.new('Celestial')
    obj=b.data.objects.new('Celestial • '+title,data)
    s.collection.objects.link(obj)
    b.context.view_layer.objects.active=obj
    b.ops.object.mode_set(mode='EDIT')
    for name,(p,parent) in joints.items():
        bn=data.edit_bones.new(name);bn.head=p;bn.tail=p+V((0,.19,0))
        if parent:bn.parent=data.edit_bones[parent]
    b.ops.object.mode_set(mode='OBJECT')
    for o,key in bound:
        o.parent=obj;o.parent_type='BONE';o.parent_bone=key
        o.matrix_parent_inverse=M.Translation(-data.bones[key].tail_local)
    return obj
def rot(x=0,y=0,z=0):
    return M.Rotation(z,4,'Z')@M.Rotation(y,4,'Y')@M.Rotation(x,4,'X')
def pose(clip,t,num):
    s.frame_set(num)
    def key(name,mat):
        p=actor.pose.bones[name];p.matrix_basis=mat
        for path in ('location','rotation_quaternion','scale'):p.keyframe_insert(data_path=path,frame=num)
    def around(key,r):
        p=joints[key][0]
        return M.Translation(p)@r@M.Translation(-p)
    idle=.5-.5*m.cos(m.tau*t) if clip=='Idle' else 0
    ready=t if clip=='Ready' else 0
    gather=t if clip=='Gather' else 0
    guard=t if clip=='Guard' else 0
    hit=m.sin(m.pi*t) if clip=='Hit' else 0
    fall=t if clip=='Fall' else 0
    strike=clip in ('Strike','Lunge','Heavy')
    swing=min(1,max(0,(t-.2)*2.5)) if strike else 0
    reset=max(0,(t-.6)*2.5) if strike else 0
    weight=1-reset if strike else 0
    lunge=swing*weight if clip=='Lunge' else 0
    heavy=clip=='Heavy'
    key('Root',M.Translation((0,-.449*lunge,.083*gather))@rot(-1.34*fall,0,0))
    key('Spine',M.Translation((0,0,.048*idle))@rot(.149*ready-.24*hit-.124*gather+.277*lunge+.161*weight*swing,-.074*hit,.24*weight*(1-2*swing)))
    key('Head',rot(-.065-.14*hit-.196*gather+.12*ready+.405*fall,0,-.209))
    for d in [-1,1]:
        u=str(d)
        key('Leg'+u,rot(.206*lunge*d,0,.115*d))
        key('Scapula'+u,rot(0,-d*(.067*idle+.135*gather),d*(.43-.52*gather-1.54*guard+.25*fall)))
        key('Elbow'+u,rot(0,d*(.128*gather-.109*ready),d*(.085*idle-.58*guard-.228*lunge)))
        key('Wrist'+u,rot(0,d*(.118*gather+.252*fall),d*(-.58*guard+.156*hit)))
        for j,grp in enumerate(['Primaries','Secondaries','Coverts']):
            key(grp+u,rot(.088*idle-.27*guard,d*(j-1)*.084*gather,-d*.115*guard))
        st='Upper'+u;el='Bracer'+u;ha='Hand'+u
        a,bp,c=[joints[k][0] for k in (st,el,ha)]
        L=(bp-a).length;R=(c-bp).length
        target=c+V((d*.24*gather,-.126*ready,.481*gather+.222*ready+.049*idle))
        wrist=rot(.755-.627*ready-.657*gather,0,d*.287)
        if strike and (d==-1 or style=='twins' or heavy):
            if heavy:
                # Both hand sockets share one sword-space axis throughout the swing.
                wrist=rot(-2.39+2.81*swing,0,0)
                target=V((-.112,-.35-.901*swing,4.398-1.54*swing))
                if d==1:target+=wrist@V((0,.388,0))
            else:
                target=V((d*(1.09-.614*swing),-.42-.808*swing,3.46-.631*swing))
                wrist=rot(-.968+1.117*swing,0,d*(.933-1.139*swing))
                if clip=='Strike':
                    wrist=rot(-.76+.964*swing,0,d*(1.33-1.74*swing))
                    target.x=d*(1.26-1.054*swing)
            target=target.lerp(c,reset)
            wrist=wrist.to_quaternion().slerp(rot(.755,0,d*.287).to_quaternion(),reset).to_matrix().to_4x4()
        v=target-a;dist=v.length;axis=v.normalized()
        pole=V((d*.88,.13,-.75))
        normal=(pole-axis*pole.dot(axis)).normalized()
        mid=(L*L-R*R+dist**2)/(2*dist)
        joint=a+axis*mid+normal*m.sqrt(max(0,L**2-mid**2))
        def link(p,q,r,f):
            v=q-p
            scale=M.Scale((f-r).length/v.length,4,v.normalized())
            return M.Translation(r)@v.rotation_difference(f-r).to_matrix().to_4x4()@scale@M.Translation(-p)
        A=link(a,bp,a,joint);B=link(bp,c,joint,target)
        H=M.Translation(target)@wrist@M.Translation(-c)
        for name,mat in [(st,A),(el,A.inverted()@B),(ha,B.inverted()@H)]:
            p=joints[name][0];key(name,M.Translation(-p)@mat@M.Translation(p))
    for mat,power in [(eye,3+7*gather),(crystal,1.3+9*gather)]:
        socket=mat.node_tree.nodes['Principled BSDF'].inputs['Emission Strength']
        socket.default_value=power;socket.keyframe_insert(data_path='default_value',frame=num)
    b.context.view_layer.update()
    for d in ([-1,1] if style=='twins' else [-1]):
        hand=actor.pose.bones['Hand'+str(d)]
        weapon=actor.pose.bones['Weapon'+str(d)]
        assert (hand.head-weapon.head).length<.0001
        if heavy and reset==0 and d==-1:
            assert ((weapon.matrix@V((0,.388,0)))-actor.pose.bones['Hand1'].head).length<.042
def camera(angle,scale,height):
    cam.location=(13*m.sin(angle),-13*m.cos(angle),height)
    cam.rotation_euler=(V((0,0,2.36))-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.ortho_scale=scale
def render(path,res):
    s.render.resolution_x=s.render.resolution_y=res
    s.render.filepath=str(path)
    b.ops.render.render(write_still=True)
def setup_scene():
    global s,cam
    b.ops.wm.read_factory_settings(use_empty=True)
    s=b.context.scene
    s.render.engine='CYCLES';s.cycles.samples=2;s.cycles.max_bounces=1;s.cycles.use_denoising=True
    s.render.use_persistent_data=True;s.render.film_transparent=True
    s.render.resolution_percentage=100
    s.render.image_settings.color_mode='RGBA'
    s.view_settings.view_transform='Standard';s.view_settings.exposure=-.48
    s.world=b.data.worlds.new('Ash sky');s.world.color=(.355,.34,.39)
    b.ops.object.camera_add();cam=s.camera=b.context.object
    for pos,c,energy,size in [((-4,-5,8),(1,.844,.68),840,4),((3,3,6),(.747,.75,1),850,3),((5,-4,3),(.722,.84,1),274,4)]:
        b.ops.object.light_add(type='AREA',location=pos)
        lamp=b.context.object;lamp.data.color=c;lamp.data.energy=energy;lamp.data.size=size
        lamp.rotation_euler=(V((0,0,2.3))-lamp.location).to_track_quat('-Z','Y').to_euler()
def make(index,mode):
    global s,cam,actor,joints,bound,kind,title,style,span,steel,gold,wingmat,skin,hair,locks,dark,ink,rim,blade,cloth,crystal,fire,leather,eye,rng
    kind=index
    title,metal,trim,feather,mane,accent,fabric,style,span=styles[index]
    rng=random.Random(35+index)
    setup_scene()
    steel,gold,skin,hair,locks,dark,ink,rim,blade,cloth,leather=[material(h) for h in (metal,trim,'d89b71' if index==5 else 'ad7356',mane,tint(mane,1.33),'24232d','130f19',tint(metal,1.44),'c4c1be',fabric,'43292b')]
    wingmat=[material(tint(feather,t)) for t in (.83,1.05,1.29,1.76)]
    eye=material('aa27ff',3);crystal=material('af28ff',1);fire=material(accent,2)
    bound=[];joints={}
    body();face()
    for d in (-1,1):wing(d);arm(d)
    actor=rig()
    if mode=='guard':
        camera(.36,8.52*span,3.17)
        for i in range(35):
            pose('Idle',i/35,i+1)
            s.frame_set(i+1)
            render(root/'Invisible Wars/Assets/Resources/Celestial'/title/f'Watch_{i:02}.png',448)
        return
    n=0;frames=[]
    for clip,count in [('Idle',5),('Ready',6),('Strike',6),('Heavy',6),('Lunge',6),('Guard',5),('Hit',3),('Gather',5),('Fall',6)]:
        s.timeline_markers.new(clip,frame=n+1)
        for i in range(count):
            n+=1
            pose(clip,i/(count-1),n)
            frames.append(f'{clip}_{i:02}')
    s.frame_start=1;s.frame_end=n;s.render.fps=9;s.frame_set(1)
    camera(.46,8.52,3.17)
    s.render.filepath='//Preview.png'
    b.context.preferences.filepaths.save_version=0
    folder=root/'art/blender/Celestial';folder.mkdir(exist_ok=True)
    b.ops.wm.save_as_mainfile(filepath=str(folder/(title+'.blend')),compress=True)
    for label,angle in [] if mode=="contacts" else [('Front',0),('Side',m.pi/2),('Rear',m.pi),('Quarter',.56)]:
        camera(angle,8.48*span,3.04);render(review/(title+label+'.png'),900 if mode!='proof' else 650)
    if mode=='proof':return
    out=(review/'Staging' if mode=='stage' else root/'Invisible Wars/Assets/Resources/Celestial')/title
    out.mkdir(exist_ok=True,parents=True)
    camera(.36,8.52*span,3.17)
    from bpy_extras.object_utils import world_to_camera_view
    import json
    contacts=[]
    for i,frame in enumerate(frames):
        s.frame_set(i+1)
        if frame in ('Strike_03','Heavy_03','Lunge_03'):
            grip=actor.pose.bones['Weapon-1'].matrix
            tip=grip@V((0,-(1.536 if style=='hammer' else 1.746 if style=='twins' else 2.076),0))
            uv=world_to_camera_view(s,cam,tip)
            contacts.append(dict(clip=frame[:-3],style={'Strike':'cut','Heavy':'chop','Lunge':'charge'}[frame[:-3]],x=uv.x,y=uv.y))
        if mode!='contacts':render(out/(frame+'.png'),448)
    (out/'Contacts.json').write_text(json.dumps({'attacks':contacts},indent=2))
if __name__=='__main__':
    for i in args[0].split(','):make(int(i),args[1])
