"""Secondary stance rigs for special encounters. Run Blender with -- special."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from cast_guards import *
import generate_prototype_art as art

def egypt(s):
    root=s.objects['Fighter root']
    torso=node('Torso',root)
    legs=[]
    for o in list(root.children):
        if o.name.startswith(('Sandal','Foot')) or o==torso:continue
        if o.name.startswith('Calf'):
            side=1 if o.location.x>0 else -1
            thigh=o.copy();s.collection.objects.link(thigh)
            legs.append((side,o,thigh))
            continue
        o.parent=torso;o.location.z-=.905
    assert len(legs)==2
    for o in list(s.objects):
        if o.name.startswith('Hand'):palm(o)
    saved={o:o.rotation_euler.copy() for o in torso.children if o.type=='EMPTY'}
    for i in range(n+1):
        s.frame_set(i+1)
        t=m.tau*i/n
        torso.location=(-.046*m.cos(t),-.041*m.cos(t),.855-.016*m.cos(2*t-.3))
        torso.rotation_euler=(.036*m.cos(t-.29),.031*m.cos(t-.29),.046*m.cos(t-.54))
        key(torso)
        for side,calf,thigh in legs:
            a=torso.location+V((side*.16,.065*side,0))
            c=V((side*.19,.065*side-.04,.14))
            k=joint(a,c,V((side*.35,-1,0)),.395,.377)
            art.position_segment(calf,k,c);art.position_segment(thigh,a,k)
            key(calf);key(thigh)
        for o,angles in saved.items():
            o.rotation_euler=angles
            o.rotation_euler.x+=(.062 if o.name.startswith('Weapon') else -.058)*m.cos(t-.69)
            key(o)
def monster(s,name):
    swim=name.endswith('Toad')
    for o in list(s.objects):
        if swim and o.name.startswith(('Webbed','Folded','Forearm')):continue
        if not swim and not o.name.startswith(('Mantle','Mask swivel','Claw shoulder','Wing','Weapon shoulder','Guard shoulder')):continue
        if o.type not in ('MESH','EMPTY') or (not swim and o.type!='EMPTY'):continue
        rest=o.matrix_basis.copy()
        for i in range(n+1):
            s.frame_set(i+1)
            t=m.tau*i/n
            o.matrix_basis=rest
            if swim:
                if not o.parent:continue
                h=.043*m.cos(t)
                o.location.z+=h
                if o.name.startswith('Throat'):o.scale.y*=1+.16*m.sin(t-.58)
                if o.name.startswith('Hind leg'):o.location.x+=.038*m.sin(t+o.location.x*2)
            else:
                o.rotation_euler.x+=.056*m.sin(t)
                o.rotation_euler.z+=(.117 if o.name.startswith('Wing') else .042)*m.cos(t+.5)*(1 if o.location.x>0 else -1)
            key(o)
def pair():
    import wilderness_pursuit as wp
    s=wp.begin(5.8,(0,0,1.35))
    wp.root=out
    for j,model in enumerate(('Warrior','Warrior')):
        with b.data.libraries.load(str(out/(model+'.blend'))) as (src,dst):
            dst.objects=[k for k in src.objects if not k.startswith(('Camera','Light'))]
        pivot=node('Fixed captor',None)
        pivot.location=(.68,.28,0) if j else (-.63,-.33,0)
        pivot.scale=(.8,)*3 if j else (1,)*3
        pivot.rotation_euler.z=-.436
        for o in dst.objects:
            s.collection.objects.link(o)
            if o.parent is None:o.parent=pivot
            if o.animation_data:
                for curve in o.animation_data.action.fcurves:
                    for pt in curve.keyframe_points:
                        pt.co.x=1+(pt.co.x-1)*44/66-13*j
                    curve.update()
        if j:
            hand=next(o for o in dst.objects if o.name.startswith('Sword hand'))
            for o in hand.children:
                if o.name.startswith(('Forged blade','Blade fuller','Pommel','Grip ring','Hilt boss','Sword guard','Swept quillon','Inlay','Leather grip')):o.hide_render=True
            wp.rod('Long spear',(0,0,.52),(0,0,-1.23),.043,wp.mat('Spear haft',(.39,.17,.06)),hand)
            wp.ball('Leaf shaped spearhead',(0,0,-1.35),(.103,.071,.24),wp.mat('Spearhead',(.73,.8,.89)),hand)
            wp.art.box('Crimson cloth',(0,-.27,.59),(.64,.08,.24),wp.mat('Crimson',(.58,.08,.07)),.02,next(o for o in dst.objects if o.name.startswith('Chest') and o.type=='EMPTY'))
    s.render.fps=20;s.frame_end=n
    b.ops.wm.save_as_mainfile(filepath=str(out/'WildCaptors.blend'),copy=True)
    render(s,'WildCaptors')

for name in [] if task=="pair" else ['MosesGuard','MosesArcher','MosesCommander','MosesChariot','TorrentToad','RiptideToad','AbyssToad','AngelSwing_00','GroveSpiritSwing_00']:
    src=base/'Cast'/name if name.startswith('Moses') else base/'crossing'/name if name.endswith('Toad') else base/('GroveSpirit' if name.startswith('Grove') else 'FallenAngel')
    b.ops.wm.open_mainfile(filepath=str(src)+'.blend',use_scripts=False)
    s=b.context.scene;s.frame_set(1)
    s.render.fps=20;s.frame_start=1;s.frame_end=n;s.cycles.samples=2
    for o in s.objects:o.animation_data_clear()
    if name.startswith('Moses'):egypt(s)
    else:monster(s,name)
    pose_save(s,name,list(s.objects));render(s,name)
pair()
