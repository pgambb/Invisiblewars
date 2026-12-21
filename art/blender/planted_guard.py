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

def sword_arm(arm):
    import sys
    sys.path.insert(0,str(base))
    from generate_prototype_art import box,disk
    mat=b.data.materials
    gold,steel,leather,dark=map(mat.get,('d7a451','Shoulder and hem','Straps','181421'))
    # The old blade ran down the forearm's long axis, with the guard inside
    # the mitten. Keep the shoulder armour, then build outward from the elbow.
    for o in arm.children:
        if o.name.startswith(('Gauntlet','Glove','Forged blade','Blade fuller','Quillons')):
            o.hide_render=o.hide_viewport=True
    elbow=node('Sword elbow',arm)
    elbow.location=(0,0,-.305)
    disk('Elbow joint',(0,0,0),(1,0,0),.114,.20,dark,elbow,8)
    disk('Vambrace',(0,0,-.14),(0,0,1),.122,.255,mat['485268'],elbow,8)
    for z in (-.042,-.254):
        disk('Bracer rim',(0,0,z),(0,0,1),.13,.036,gold,elbow,8)
    disk('Wrist',(0,0,-.29),(0,0,1),.087,.116,dark,elbow,8)
    grip=node('Sword hand',elbow)
    grip.location=(0,0,-.385)
    box('Gloved palm',(0,.046,0),(.197,.137,.225),leather,.036,grip)
    disk('Leather grip',(0,0,0),(0,0,1),.046,.54,leather,grip,10)
    for z in (-.217,-.163,.163,.217):
        disk('Grip ring',(0,0,z),(0,0,1),.05,.018,gold,grip,10)
    for i in range(4):
        z=(i-1.5)*.056
        box('Curled finger',(-.019,-.052,z),(.17,.105,.054),dark,.014,grip)
        box('Knuckle',(-.061,-.096,z),(.081,.041,.048),mat['485268'],.009,grip)
    box('Thumb',(.064,-.076,-.068),(.082,.096,.132),leather,.02,grip).rotation_euler.y=rad(-28)
    disk('Pommel',(0,0,.272),(0,0,1),.082,.09,gold,grip,8)
    disk('Pommel cap',(0,0,.323),(0,0,1),.051,.023,steel,grip,8)
    box('Sword guard',(0,0,-.255),(.49,.104,.082),gold,.019,grip)
    for side in (-1,1):
        box('Swept quillon',(side*.239,0,-.276),(.117,.12,.087),gold,.012,grip).rotation_euler.y=side*rad(31)
    box('Hilt boss',(0,0,-.254),(.136,.141,.136),gold,.017,grip).rotation_euler.y=rad(45)
    box('Inlay',(0,-.077,-.254),(.079,.024,.079),mat['485268'],.009,grip).rotation_euler.y=rad(45)
    # Preserve the original steel silhouette and fuller, recentered on the tang.
    for label in ('Forged blade','Blade fuller'):
        o=b.data.objects[label]
        o.parent=grip
        o.hide_render=o.hide_viewport=False
        for v in o.data.vertices:
            v.co.x-=.076
            v.co.y+=.115
            v.co.z+=.294
    return elbow,grip

def hold_sword(arm,elbow,grip,reach):
    arm.rotation_euler=(rad(-9+5*reach),rad(-24),rad(-8))
    target=Euler((rad(-48+5*reach),rad(5),rad(-6))).to_matrix()
    elbow.rotation_euler=(arm.rotation_euler.to_matrix().transposed()@target).to_euler()
    blade=Euler((rad(-19+4*reach),rad(80-3*reach),rad(20))).to_matrix()
    grip.rotation_euler=(target.transposed()@blade).to_euler()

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
        foot.location=(sign*(.338 if boxer else .33),sign*(.172 if boxer else .16)-.332,0)
        legs.append((sign,hip,shin,foot))
    if not boxer:elbowJoint,swordHand=sword_arm(d['Weapon shoulder'])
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
        # Load, drive, catch and recover. Negative X and Y lead toward the opponent
        # in the source camera. Unity mirrors the boxed hero, including his feet.
        def drive(lag):
            c=-cos(t-lag)
            return c if boxer else c*(1.22-.22*c*c)
        weight=drive(0)
        torso=drive(.26)
        shoulders=drive(.49)
        reach=drive(.71)
        breath=sin(t-.74)
        if boxer:
            pelvis.location=(-.061*weight,-.055*weight,.886+.008*weight-.021*cos(2*t-.28))
        else:
            pelvis.location=(-.057*weight,-.043*weight,.885-.019*cos(2*t-.41))
        spine.rotation_euler=(rad(-6-2.3*torso),rad(-2-(2.4 if boxer else 1.9)*torso),
                              rad((4 if boxer else 3.2)*shoulders-(0 if boxer else 9)))
        spine.scale.z=1+.006*breath
        key(pelvis);key(spine)
        head.rotation_euler=(rad(-10 if boxer else -5),0,rad(-13 if boxer else -14))
        head.rotation_euler=(spine.rotation_euler.to_matrix().transposed()@head.rotation_euler.to_matrix()).to_euler()
        head.location=rest[head]+V((.023*torso,.02*torso,-.006*cos(2*t-.6)))
        key(head)
        for o in cloth:
            o.location=rest[o]+V((.028*sin(t-.82),.04*sin(t-.85),.015*cos(2*t-1)))
            if o.name.startswith('Scarf tail'):
                o.rotation_euler=(rad(7*sin(t-.95)),rad(5*cos(t-.84)),rad(8*sin(t-.83)))
            key(o)
        row=[]
        for sign,hip,shin,foot in legs:
            foot.rotation_euler.x=rad(5.6*(.5-.5*cos(t+.66))) if sign>0 and boxer else 0
            ankle=foot.location+foot.rotation_euler.to_matrix()@V((0,.332,.14))
            a=pelvis.location+hip.location
            knee=joint(a,ankle,V((sign*.47,-1,0)),.48,.39)
            hip.rotation_euler=hinge(a,knee,hip)
            shin.location=knee
            shin.rotation_euler=hinge(knee,ankle,shin)
            for o in (hip,shin,foot):key(o)
            row.append(degrees(acos((knee-a).normalized().dot((ankle-knee).normalized()))))
            arm=d['Weapon shoulder' if sign>0 else 'Guard shoulder']
            arm.location=rest[arm]+V((0,sign*.027*shoulders,-sign*.018*drive(.57)))
            if boxer:
                hand=d[arm.name+' fist'];lower=d[arm.name+' forearm']
                adjust=(.5+.5*cos(t-.5+sign))**6
                hand.location=(sign*(.228+.018*sin(2*t+sign)), -.453+.043*sign*reach-.023*adjust, .78+sign*.044+.046*adjust+.021*cos(2*t-.66+sign))
                hand.rotation_euler=(rad(-9),rad(12*sign),rad(sign*9+4*sin(t)))
                elbow=joint(arm.location,hand.location,V((sign*.19,0,-1)),.422,.414)
                lower.location=elbow
                arm.rotation_euler=hinge(arm.location,elbow,arm)
                lower.rotation_euler=hinge(elbow,hand.location,lower)
                arm.scale.z=.422/.38;lower.scale.z=.414/.32
                key(lower);key(hand)
            elif sign>0:
                hold_sword(arm,elbowJoint,swordHand,reach)
                key(elbowJoint);key(swordHand)
            else:
                arm.rotation_euler=(rad(-49-5*reach),rad(-17-2*breath),rad(10+3*drive(.84)))
            key(arm)
        b.context.view_layer.update()
        assert root.matrix_world==initial
        if not boxer:
            assert (swordHand.matrix_world.translation-d['Leather grip'].matrix_world.translation).length<.0001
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
    print('LOAD',name, samples[0],samples[count//2],flush=True)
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
        spine.rotation_euler.rotate_axis('X',rad(3.7*mix))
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
            elif sign>0:
                hold_sword(arm,elbowJoint,swordHand,-cos(.71)*(1-mix)+mix)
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
if __name__=='__main__':
    bake('Warrior',False,66)
    bake('ProdigalBrawler',True,45)

