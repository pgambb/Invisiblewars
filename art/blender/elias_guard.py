"""Guard-only rig extension shared by all eight equipment combinations."""
import math as m
from mathutils import Matrix as M,Vector as V
from planted_guard import joint,assets,out
from cast_guards import pose_save
def prepare(c):
    c.bone('Pelvis',(0,0,2),'Root')
    for k,(v,parent) in list(c.joints.items()):
        if parent=='Root' and k!='Pelvis':c.joints[k]=v,'Pelvis'
    c.joints={k:c.joints[k] for k in ("Root","Pelvis",*c.joints)}
    for i,(o,g) in enumerate(c.bound):
        if g=='Root':c.bound[i]=o,'Pelvis'
        if g.startswith('Boot') and max(v.co.z for v in o.data.vertices)<.52:
            c.bound[i]=o,'Root'
def bake(c,actor,equip,prefix,materials):
    ice,white,silver,ivory,gold=materials
    s=c.s
    actor.animation_data_clear()
    s.timeline_markers.clear()
    s.frame_end=44;s.render.fps=20
    for i in range(45):
        s.frame_set(i+1)
        t=i*m.tau/44
        w=-m.cos(t);a=-m.cos(t-.39);r=-m.cos(t-.65)
        def key(k,x):
            p=actor.pose.bones[k]
            p.matrix_basis=x
            for path in ('location','rotation_quaternion'):p.keyframe_insert(data_path=path)
        shift=V((-.122*w,-.094*w,-.106-.041*m.cos(2*t-.3)))
        rot=c.rot
        key('Root',M.Identity(4))
        key('Pelvis',M.Translation(shift))
        key('Breastplate',rot(-.039*a,-.035*a,.052*r))
        key('Helmet',rot(.034*a,.032*a,-.042*r))
        key('Arm-1',rot(.065*r,0,.02*a))
        key('Elbow-1',rot(-.025*a))
        key('Grip-1',rot(2.18+.052*r,.71,-.51))
        key('Arm1',rot(-.096*r,0,-.04*r))
        key('Elbow1',rot(.045*r))
        key('Grip1',rot(-.05,-.13,-.115+.04*r))
        for j in range(2):
            d=j*2-1
            u=V((.37*d,0,1.93));k=V((.61*d,0,1.2));b=V((.75*d,0,.38))
            knee=joint(u+shift,b,V((.41*d,-1,0)),(k-u).length,(b-k).length)
            thigh=(k-u).rotation_difference(knee-u-shift)
            shin=(b-k).rotation_difference(b-knee)
            key('Thigh'+str(d),thigh.to_matrix().to_4x4())
            key('Boot'+str(d),(thigh.inverted()@shin).to_matrix().to_4x4())
            key('Silk'+str(j),rot(.083*m.sin(t-.77+j*1.34),0,-.356-.062*j+.067*m.cos(t+j)))
        c.b.context.view_layer.update()
        assert actor.pose.bones['Root'].location.length<1e-5
    equip(0)
    pose_save(s,'Elias',[actor])
    for zone in range(2):
        if zone:
            s.render.engine='BLENDER_WORKBENCH'
            s.display.shading.color_type='OBJECT';s.display.shading.light='FLAT'
            s.display.shading.show_cavity=False;s.display.shading.show_shadows=False
            s.display.shading.show_object_outline=False;s.display.render_aa='8'
            s.view_settings.exposure=0
            for o,g in c.bound:
                mat=o.data.materials[0]
                o.color=(1,0,0,1) if mat in (ice,white) and g!='Spirit' else (0,1,0,1) if g=='Spirit' and mat in (ice,silver) else (0,0,1,1) if mat==ivory else (1,0,1,1) if mat==gold and g not in ('Spirit','Faith') else (0,0,0,1)
        for mask in range(8):
            equip(mask)
            for i in range(44):
                s.frame_set(i+1)
                c.render(assets/('Elias' if zone else 'CombatGuard')/f'{prefix(mask)}Stance_{i:02}.png',256 if zone else 384)
