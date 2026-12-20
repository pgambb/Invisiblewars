"""Blender 4.2 -b -P art/blender/planted_guard.py. Bake articulated Construct guards."""
from pathlib import Path
from math import sin, cos, radians as rad, tau, sqrt, acos, degrees
import bpy as b
from mathutils import Vector as V, Euler, Matrix

base=Path(__file__).resolve().parent
assets=base.parents[1]/'Invisible Wars/Assets/Resources'
out=base/'Guard'
out.mkdir(exist_ok=True)
b.context.preferences.filepaths.save_version=0
down=V((0,0,-1))

def node(name,parent):
    o=b.data.objects.new(name,None)
    b.context.scene.collection.objects.link(o)
    o.parent=parent
    return o

def hinge(a,bend,axis):
    delta=bend-a
    return down.rotation_difference(delta.normalized()).to_euler('XYZ',axis.rotation_euler)

def joint(a,c,pole,u,v):
    line=c-a
    n=line.normalized()
    k=(u*u-v*v+line.length_squared)/(2*line.length)
    assert abs(u-v)<line.length<u+v
    return a+n*k+(pole-n*pole.dot(n)).normalized()*sqrt(u*u-k*k)

def key(o):
    for prop in ('location','rotation_euler','scale'):
        o.keyframe_insert(data_path=prop)

def bake(name,boxer,count):
    b.ops.wm.open_mainfile(filepath=str(base/'Cast'/(name+'.blend')),use_scripts=False)
    s=b.context.scene
    s.frame_set(1)
    d=s.objects
    root=d['Fighter root']
    for o in list(s.objects):o.animation_data_clear()
    neutral={o.name:(o.location.copy(),o.rotation_euler.to_quaternion()) for o in root.children}
    pelvis=node('Pelvis',root)
    spine=node('Chest',pelvis)
    for o in list(root.children):
        if o==pelvis:continue
        o.parent=pelvis if o.name.startswith('Hip') else spine
        o.location.z-=1.02
    # The shin and foot used to be a single rigid piece. Give each boot its own toe pivot.
    legs=[]
    for sign,suffix in ((-1,''),(1,'.001')):
        hip=d['Hip'+suffix]
        shin=d['Knee hinge'+suffix] if boxer else node('Knee',root)
        shin.parent=root
        foot=node('Toe plant',root)
        for o in list((shin if boxer else hip).children):
            if o.type!='MESH' or o.hide_render:continue
            low=min(v.co.z for v in o.data.vertices)-(.48 if boxer else 0)
            if low<-.98:
                o.parent=foot
                o.location+=V((0,.332,1.01-(.48 if boxer else 0)))
            elif not boxer and low<-.64:
                o.parent=shin
                o.location.z+=.48
        assert len(foot.children)==1,(name,foot.children[:])
        foot.location=(sign*(.313 if boxer else .28),sign*(.137 if boxer else .116)-.332,0)
        legs.append((sign,hip,shin,foot))
    head=d['Head']
    cloth=[o for o in spine.children if o.name.startswith(('Draped cloak','Scarf tail','Split coat tail'))]
    rest={o:o.location.copy() for o in spine.children}
    s.render.fps=30
    s.frame_start=1;s.frame_end=count
    s.render.resolution_x=s.render.resolution_y=384
    s.render.resolution_percentage=100
    s.display.render_aa='8'
    initial=root.matrix_world.copy()
    samples=[]
    for i in range(count+1):
        s.frame_set(i+1)
        t=tau*i/count
        power=1 if boxer else .84
        sway=sin(t)*(.033 if boxer else .029)
        breath=sin(t-.74)
        pelvis.location=(sway*.33,-sway,.919+power*(.010*cos(2*t-.46)+.003*breath))
        spine.rotation_euler=(rad(-5-power*2.2*sin(t-.38)),rad(-power*1.6*sin(t+.15)),rad(power*3*sin(t-.62)- (0 if boxer else 9)))
        spine.scale.z=1+.006*breath
        key(pelvis);key(spine)
        head.rotation_euler=(rad(-10 if boxer else -5),0,rad(-13 if boxer else -14))
        head.rotation_euler=(spine.rotation_euler.to_matrix().transposed()@head.rotation_euler.to_matrix()).to_euler()
        head.location=rest[head]+V((-.012*sin(t),.034*sin(t),-.006*cos(2*t-.6)))
        key(head)
        for o in cloth:
            o.location=rest[o]+V((.009*sin(t-.82),.014*sin(t-.85),.004*cos(2*t-1)))
            key(o)
        row=[]
        for sign,hip,shin,foot in legs:
            foot.rotation_euler.x=rad(2+2*(.5+.5*sin(t-.64))**3) if sign>0 and boxer else 0
            ankle=foot.location+foot.rotation_euler.to_matrix()@V((0,.332,.14))
            a=pelvis.location+hip.location
            knee=joint(a,ankle,V((sign*.47,-1,0)),.48,.39)
            hip.rotation_euler=hinge(a,knee,hip)
            shin.location=knee
            shin.rotation_euler=hinge(knee,ankle,shin)
            for o in (hip,shin,foot):key(o)
            row.append(degrees(acos((knee-a).normalized().dot((ankle-knee).normalized()))))
            arm=d['Weapon shoulder' if sign>0 else 'Guard shoulder']
            arm.location=rest[arm]+V((0,sign*.019*sin(t+.26),sign*.014*cos(t-.27)))
            if boxer:
                hand=d[arm.name+' fist'];lower=d[arm.name+' forearm']
                adjust=(.5+.5*cos(t-.5+sign))**6
                hand.location=(sign*(.228+.018*sin(2*t+sign)), -.453-.046*sign*sin(t+.38)-.045*adjust, .78+sign*.044+.046*adjust+.021*cos(2*t-.66+sign))
                hand.rotation_euler=(rad(-9),rad(12*sign),rad(sign*9+4*sin(t)))
                elbow=joint(arm.location,hand.location,V((sign*.19,0,-1)),.422,.414)
                lower.location=elbow
                arm.rotation_euler=hinge(arm.location,elbow,arm)
                lower.rotation_euler=hinge(elbow,hand.location,lower)
                arm.scale.z=.422/.38;lower.scale.z=.414/.32
                key(lower);key(hand)
            else:
                arm.rotation_euler=(rad((-48 if sign<0 else -43)+3*sin(t+sign*.6)),rad(sign*(17+2*breath)),rad(-sign*10+3*cos(t+sign)))
            key(arm)
        b.context.view_layer.update()
        assert root.matrix_world==initial
        samples.append(row)
    for o in s.objects:
        if o.animation_data:
            for curve in o.animation_data.action.fcurves:
                points=curve.keyframe_points
                assert abs(points[0].co.y-points[-1].co.y)<.0001, o.name
                curve.modifiers.new('CYCLES')
    for _,_,_,foot in legs:
        shoe=foot.children[0]
        tip=min(shoe.data.vertices,key=lambda v:v.co.y).co.copy()
        origin=None
        for f in range(1,count+2):
            s.frame_set(f)
            pos=shoe.matrix_world@tip
            if origin is None:origin=pos.copy()
            assert (origin-pos).length<.001,(pos,origin)
    print('PLANTED',name,[round(max(x)-min(x),3) for x in zip(*samples)],flush=True)
    s.frame_set(1)
    b.ops.wm.save_as_mainfile(filepath=str(out/(name+'.blend')))
    teal=b.data.materials.new("Deep teal cloak")
    teal.diffuse_color=(.09,.30,.29,1)
    # Five eased recovery samples lead from the existing action-ready upper body
    # to frame one. Preserve the contact targets and solve both elbows again.
    for j in range(5):
        s.frame_set(1)
        mix=(1+cos(tau*(j+1)/12))*.5
        spine.rotation_euler.rotate_axis('X',rad(5*mix))
        if not boxer:spine.rotation_euler.rotate_axis('Z',rad(9*mix))
        for sign,label in [(1,'Weapon shoulder'),(-1,'Guard shoulder')]:
            arm=d[label]
            if boxer:
                hand=d[label+' fist'];lower=d[label+' forearm']
                hand.location=hand.location.lerp(neutral[hand.name][0]-V((0,0,1.02)),mix)
                elbow=joint(arm.location,hand.location,V((sign*.19,0,-1)),.422,.414)
                arm.rotation_euler=hinge(arm.location,elbow,arm)
                lower.location=elbow
                lower.rotation_euler=hinge(elbow,hand.location,lower)
            else:
                arm.rotation_euler=arm.rotation_euler.to_quaternion().slerp(neutral[label][1],mix).to_euler()
        # Keep transition samples outside the saved cyclic action.
        if j==0:recovery=[]
        recovery.append([(o,o.matrix_basis.copy()) for o in s.objects if o.animation_data])
    for o,_ in recovery[0]:
        for curve in o.animation_data.action.fcurves:
            curve.modifiers.clear() if hasattr(curve.modifiers,'clear') else curve.modifiers.remove(curve.modifiers[0])
    for j,pose in enumerate(recovery):
        s.frame_set(count+1+j)
        for o,m in pose:
            o.matrix_basis=m
            key(o)
    for prefix in (['LinenWrap','HideBracer','LinenWrapCloak','HideBracerCloak'] if boxer else ['BoardWarrior']):
        if boxer:
            for o in s.objects:
                if o.name.startswith('Wound linen'):o.hide_render=prefix.startswith('Hide')
                if o.name.startswith(('Leather cuff','Cuff binding')):o.hide_render=prefix.startswith('Linen')
                if o.name.startswith('Reinforced shoulder'):o.hide_render='Cloak' not in prefix
                if o.name.startswith('Draped cloak') and 'Cloak' in prefix:o.data.materials[0]=teal
        for mask in ([False,True] if boxer else [False]):
            s.display.shading.color_type='OBJECT' if mask else 'MATERIAL'
            s.display.shading.light='FLAT' if mask else 'STUDIO'
            s.display.shading.show_cavity=not mask
            if mask:
                for o in s.objects:
                    if o.type=='MESH':o.color=(1,0,0,1) if o.name.startswith(('Knuckle','Closed fist','Folded thumb','Wound linen','Leather cuff','Cuff binding')) else (0,1,0,1) if o.name.startswith(('Cut stone','Draped cloak')) else (0,0,0,1)
            s.render.resolution_x=s.render.resolution_y=192 if mask else 384
            for i in range(count+5):
                s.frame_set(i+1)
                s.render.filepath=str(assets/('FaithZones' if mask else 'CombatGuard')/f'{prefix}Stance_{i:02}.png')
                b.ops.render.render(write_still=True)
bake('Warrior',False,48)
bake('ProdigalBrawler',True,36)

