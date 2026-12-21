"""Bake 44 samples at 20 fps. Run guard_sources.py first, then -- heroes, foes or elite."""
import bpy as b,sys,math as m
from pathlib import Path
from mathutils import Vector as V, Matrix as M
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import node,hinge,key,joint,assets,out,sword_arm,hold_sword
from generate_prototype_art import box
sources=base.parents[1]/'work/Cast/guardSources'
n=44
task=sys.argv[-1]
def pose_save(s,name,loops):
    for o in loops:
        if not o.animation_data:continue
        for curve in o.animation_data.action.fcurves:
            v=curve.keyframe_points
            assert abs(v[0].co.y-v[-1].co.y)<.001,(name,o.name,curve.data_path)
            curve.modifiers.new('CYCLES')
    s.frame_set(1)
    b.ops.wm.save_as_mainfile(filepath=str(out/(name+'.blend')),copy=True)
def render(s,name,mask=None):
    s.display.render_aa='8'
    s.render.resolution_percentage=100
    for zone in range(2 if mask else 1):
        if zone:
            s.display.shading.color_type='OBJECT'
            s.display.shading.light='FLAT'
            s.display.shading.show_cavity=False
            s.display.shading.show_shadows=False
            if mask!='Elias':
                for o in s.objects:
                    if o.type=='MESH':
                        o.color=(1,0,0,1) if o.name.startswith(mask) else (0,1,0,1) if o.name.startswith(('Cut stone','Draped cloak','Highland cloak')) else (0,0,0,1)
        s.render.resolution_x=s.render.resolution_y=(256 if mask=='Elias' else 192) if zone else 384
        folder=('Elias' if mask=='Elias' else 'FaithZones') if zone else 'CombatGuard'
        for i in range(n):
            s.frame_set(i+1)
            s.render.filepath=str(assets/folder/f'{name}Stance_{i:02}.png')
            b.ops.render.render(write_still=True)
    print('GUARD',name,flush=True)
def palm(o):
    # Grip ridges are local to the glove, not the moving weapon.
    if o.type!='MESH':return
    lo,hi=V(o.bound_box[0]),V(o.bound_box[6])
    size=hi-lo
    mid=(lo+hi)*.5
    for i in range(4):
        box('Finger',mid+V((0,-.44*size.y,(i-1.5)*.231*size.z)),(.86*size.x,.38*size.y,.21*size.z),o.data.materials[0],.009,o)
    box('Thumb',mid+V((.39*size.x,-.45*size.y,.19*size.z)),(.38*size.x,.38*size.y,.55*size.z),o.data.materials[0],.012,o).rotation_euler.y=-.41
def bake(path,name,style):
    b.ops.wm.open_mainfile(filepath=str(path),use_scripts=False)
    s=b.context.scene;d=s.objects
    s.frame_set(s.get('guardFrame',1))
    s.render.fps=20;s.frame_start=1;s.frame_end=n
    root=d['Fighter root']
    for o in list(d):o.animation_data_clear()
    if style=='whip':
        for o in list(d):
            if o.name.startswith('Braided leather') and o.parent is None:
                mat=o.matrix_world.copy()
                o.parent=d['Weapon shoulder'];o.matrix_world=mat
    for o in list(d):
        if o.name.startswith(('Glove','Hand.','Hand ')) and not o.hide_render:palm(o)
    pelvis=node('Pelvis',root)
    chest=node('Torso',pelvis)
    for o in list(root.children):
        if o==pelvis:continue
        o.parent=pelvis if o.name.startswith('Hip') else chest
        o.location.z-=1.02
    legs=[]
    for sign,suffix in ((-1,''),(1,'.001')):
        hip=d['Hip'+suffix]
        shin=node('Knee',root);foot=node('Planted boot',root)
        for o in list(hip.children):
            if o.type!='MESH' or o.hide_render or o.name.startswith('Knee plate'):continue
            low=min(v.co.z for v in o.data.vertices)
            if low<-.98:
                o.parent=foot;o.location.z+=1.01
            elif low<-.64:
                o.parent=shin;o.location.z+=.48
        assert len(foot.children)==1,(name,foot.children[:])
        foot.location=(sign*.312,sign*.137,0)
        legs.append((sign,hip,shin,foot))
    head=d['Head']
    arm=d['Weapon shoulder']
    if style=='sword':elbow,grip=sword_arm(arm)
    if style=='scholar':
        staff=d['Staff between hands']
        staff.parent=root
        staff.rotation_euler=(0,-.27,0)
        staff.location=V((.34,-.52,.0))+staff.rotation_euler.to_matrix()@V((0,0,.82))
    rest={o:o.matrix_basis.copy() for o in chest.children}
    power={'scholar':.49,'minister':.56,'prophet':.69,'archer':.81,'whip':1.08,'heavy':.89}.get(style,1)
    cloth=[o for o in chest.children if o.name.startswith(('Split coat','Long stole','Scarf tail','Draped cloak','Highland cloak'))]
    initial=root.matrix_world.copy()
    for i in range(n+1):
        t=i*m.tau/n;s.frame_set(i+1)
        weight=-m.cos(t)*power
        follow=-m.cos(t-.31)*power
        reach=-m.cos(t-.69)*power
        pelvis.location=(-.057*weight,-.044*weight,.902-power*(.016*m.cos(2*t-.32)+.009))
        chest.rotation_euler=(-.043*follow,-.033*follow,.063*reach)
        chest.scale.z=1+.009*m.sin(t-.38)
        for sign,hip,shin,foot in legs:
            a=hip.location+pelvis.location
            ankle=foot.location+V((0,0,.14))
            knee=joint(a,ankle,V((.49*sign,-1,0)),.48,.39)
            hip.rotation_euler=hinge(a,knee,hip)
            shin.location=knee;shin.rotation_euler=hinge(knee,ankle,shin)
            key(hip);key(shin)
        head.rotation_euler=(chest.rotation_euler.to_matrix().transposed()@rest[head].to_3x3()).to_euler()
        head.location=rest[head].translation+V((.022*follow,.02*follow,0))
        for o in cloth:
            o.location=rest[o].translation+V((.024*m.sin(t-.82),.021*m.sin(t-.91),.009*m.cos(2*t-.5)))
        for sign,label in [(1,'Weapon shoulder'),(-1,'Guard shoulder')]:
            upper=d[label]
            if style=='scholar':
                hand=d['Glove.001' if sign>0 else 'Glove']
                lower=d[label+' elbow']
                end=staff.location+staff.rotation_euler.to_matrix()@V((0,0,(.048 if sign>0 else .47)+.014*reach))
                end=chest.matrix_basis.inverted()@(end-pelvis.location)
                a=upper.location.copy()
                mid=joint(a,end,V((sign*.72,.08,-.55)),.47,.47)
                lower.location=mid;hand.location=end
                upper.rotation_euler=hinge(a,mid,upper);lower.rotation_euler=hinge(mid,end,lower)
                upper.scale.z=.47/.30;lower.scale.z=.47/.28
                key(lower);key(hand)
            elif style=='sword' and sign>0:
                hold_sword(upper,elbow,grip,reach);key(elbow);key(grip)
            elif style not in ('minister','heavy'):
                rise={'archer':.113,'whip':.088,'prophet':.034,'sword':.085}.get(style,.075)
                upper.rotation_euler=(rest[upper].to_quaternion().to_matrix()@M.Rotation(sign*reach*rise,3,'X')@M.Rotation(.052*m.sin(t-.81),3,'Z')).to_euler()
            key(upper)
        for o in [head,chest,pelvis,*cloth]:key(o)
        b.context.view_layer.update()
        assert root.matrix_world==initial
    pose_save(s,name,list(d))
    render(s,name,{'scholar':('Staff shaft','Brass ferrule','Leather grip','Scroll pack'),'minister':('Hinged cover','Leather cover','Page block','Passage','Gilt cover','Embossed cross','Crossbar','Bible spine'),'whip':('Braided leather','Whip grip','Belt clasp')}.get(style))
if task in ('heroes','bible'):
    for p in sorted(sources.glob('*.blend')):
        if task=='bible' and 'Bible' not in p.stem:continue
        for part,role in [('Staff','scholar'),('Bible','minister'),('Whip','whip')]:
            if part in p.stem:bake(p,p.stem,role)

if task in ('foes','elite'):
    for file,name,role in [
        ('Bowman','Bowman','archer'),('FalseProphet','Prophet','prophet'),('FutureThug','Thug','jab'),
        ('Firebrand','Firebrand','sweep'),('PitchBearer','PitchBearer','pot'),('Overseer','Overseer','prophet'),
        ('FalseGuide','FalseGuide','prophet'),('CampInfiltrator','CampInfiltrator','jab'),('RavineAmbusher','RavineAmbusher','chop'),
        ('Hewer','Hewer','chop'),('ScaffoldWrecker','ScaffoldWrecker','chop'),('RopeCutter','RopeCutter','jab')]:
        if task=='foes':bake(base/'Cast'/(file+'.blend'),'Board'+name,role)
    if task=='elite':
        for p in sorted(sources.glob('*.blend')):
            if p.stem.startswith(('Wrecker','Hewer','Cutter')):bake(p,p.stem,'heavy')
        for j,style in enumerate(('chop','prophet','chop','jab','jab','sword'),1):
            name='WildRunner'+str(j)
            bake(base/'Cast'/(name+'.blend'),name,style)
