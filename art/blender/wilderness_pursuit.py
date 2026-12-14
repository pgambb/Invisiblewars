"""Board miniatures for Forty Years in the Wilderness, rendered with the campaign camera."""
import math
from pathlib import Path
import sys
import bpy
from mathutils import Vector
root=Path(__file__).resolve().parent
sys.path.insert(0,str(root))
import generate_prototype_art as art
out=art.UNITY
def begin(size,target):
    s=art.clear_scene()
    s.render.resolution_x=s.render.resolution_y=256
    s.display.render_aa="5"
    s.view_settings.view_transform="Standard"
    art.camera(s,(target[0]+3,target[1]-9,target[2]+3.1),target,size)
    return s
def actor(name,position,scale):
    with bpy.data.libraries.load(str(root/(name+".blend")),link=False) as (src,dst):
        dst.objects=[n for n in src.objects if not n.startswith(("Camera","Light"))]
    objs=[o for o in dst.objects if o and o.type in ('EMPTY','MESH','ARMATURE')]
    roots=[o for o in objs if o.name.startswith("Fighter root")]
    pivot=art.pivot(name+" stage",position)
    parts=[o for o in objs if o in roots or any(o in r.children_recursive for r in roots)]
    assert parts, name
    for o in parts:
        bpy.context.collection.objects.link(o)
        o.animation_data_clear()
        if o in roots:o.parent=pivot
    pivot.scale=(scale,)*3
    return pivot,parts
def mat(name,col):return art.material(name,col)
def ball(name,pos,scale,color,parent=None):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1)
    o=bpy.context.object;o.name=name;o.parent=parent;o.location=pos;o.scale=scale;o.data.materials.append(color);return o
def rod(name,a,b,r,m,parent=None):
    o=art.disk(name,(0,0,0),(0,0,1),r,1,m,parent,10)
    art.position_segment(o,a,b);return o
def render(s,name,i=1): art.render(s,name,i)
def gait(parts,phase,amp=28):
    hips=sorted([o for o in parts if o.name.startswith('Hip')],key=lambda o:o.name)
    for j,o in enumerate(hips):o.rotation_euler.x=math.radians(amp)*math.sin(phase+j*math.pi)
def carriers():
    s=begin(5.2,(0,0,1.55))
    demons=[]
    for x in (-.98,.98):
        pivot,parts=actor("FallenAngel",(x,0,0),.80)
        for o in parts:
            if any(k in o.name.lower() for k in ('feather','wing','blade','sword')):o.hide_render=True
            if 'shoulder' in o.name.lower() and o.type=='EMPTY':
                o.rotation_euler.x=math.radians(-160)
        demons.append((pivot,parts))
    m,parts=actor("Moses",(-1.02,-.04,2.24),.89)
    m.rotation_euler.y=math.pi/2
    for o in parts:
        if 'Carved wood' in o.name:o.hide_render=True
        if 'shoulder' in o.name.lower() and o.type=='EMPTY':o.rotation_euler=(0,.15,0)
    art.save("WildernessCarriers")
    for i in range(6):
        phase=i*math.tau/6
        for j,(p,parts) in enumerate(demons):
            gait(parts,phase+j*.36);p.location.z=.07*abs(math.sin(phase))
        m.location.z=2.24+.07*abs(math.sin(phase));render(s,f"WildCarry_{i:02}")
    s=begin(3.4,(0,0,1.2));p,parts=actor("Moses",(0,0,0),1)
    for o in parts:
        if 'shoulder' in o.name.lower() and o.type=='EMPTY':o.rotation_euler=(0,.12,0)
    for i in range(6):gait(parts,i*math.tau/6);render(s,f"WildEscort_{i:02}")
def props():
    s=begin(3.6,(0,0,.95));gold=mat("Molten gold",(.96,.50,.035));ember=mat("Ember seams",(1,.18,.012));horn=mat("Horn tips",(.95,.80,.38))
    ball("Flanks",(0,0,1.14),(.86,.39,.47),gold);ball("Brow",(.77,0,1.54),(.40,.31,.37),gold);ball("Muzzle",(1.06,-.02,1.38),(.30,.25,.21),ember)
    legs=[]
    for x in (-.56,.50):
        for y in (-.24,.24):
            hip=art.pivot("Hoof stride",(x,y,1.1));legs.append(hip)
            rod("Leg",(0,0,0),(.02,0,-.76),.10,gold,hip);ball("Hoof",(.04,0,-.81),(.14,.12,.11),ember,hip)
    for y in (-.22,.22):
        rod("Horn",(.72,y,1.72),(.66,y*2.2,1.96),.095,horn);rod("Horn tip",(.66,y*2.2,1.96),(.75,y*2.4,2.05),.047,horn)
    rod("Tail",(-.70,0,1.33),(-1.03,0,.83),.055,gold)
    art.save("WildernessCalf")
    for i in range(6):
        for j,l in enumerate(legs):l.rotation_euler.y=.46*math.sin(i*math.tau/6+(j in (0,3))*math.pi)
        render(s,f"WildCalf_{i:02}")
    s=begin(3,(0,0,.82));stone=mat("Sandstone",(.72,.54,.34));ink=mat("Carved marks",(.25,.16,.09))
    for i in range(2):
        pivot=art.pivot("Broken slab",((i-.5)*.73,0,.54));pivot.rotation_euler.y=(-.21,.34)[i]
        art.box("Tablet",(0,0,0),(.69,.20,1.03),stone,.09,pivot)
        for j in range(4):rod("Marks",(-.21,-.12,.35-j*.19),(.13+(j%2)*.06,-.12,.31-j*.19),.022,ink,pivot)
    render(s,"WildTablets")
    s=begin(3,(0,0,.95));wood=mat("Acacia",(.35,.17,.065));bronze=mat("Bronze",(.77,.46,.14))
    rod("Pole",(0,0,0),(0,0,2.18),.065,wood)
    points=[(.22*math.cos(i*.49),.22*math.sin(i*.49),.65+i*.065) for i in range(22)]
    for a,b in zip(points,points[1:]):rod("Coil",a,b,.071,bronze)
    ball("Serpent head",points[-1],(.19,.12,.095),bronze);render(s,"WildPole")
    s=begin(2.25,(0,0,.45));skin=mat("Adder scales",(.32,.40,.13))
    points=[(.62*math.cos(i*.4)*(1-i*.018),.48*math.sin(i*.4),.10+max(i-13,0)*.105) for i in range(21)]
    for a,b in zip(points,points[1:]):rod("Snake",a,b,.10,skin)
    ball("Adder head",points[-1],(.21,.145,.13),skin);render(s,"WildAdder")
    s=begin(3,(0,0,1));grape=mat("Purple fruit",(.38,.095,.40));leaf=mat("Vine",(.29,.43,.14));wood=mat("Carrying pole",(.45,.27,.12))
    for row in range(5):
        for j in range(5-row):
            ball("Grape",((j-(4-row)/2)*.23,-.04*(j%2),1.42-row*.21),(.19,.19,.19),grape)
    ball("Leaf",(.27,0,1.64),(.34,.10,.13),leaf);render(s,"WildGrapes")
    rod("Beam",(-1.1,0,1.9),(1.1,0,1.9),.065,wood)
    for x in (-.92,.92):rod("Support",(x,0,.01),(x,0,1.9),.075,wood)
    rod("Stem",(0,0,1.45),(0,0,1.9),.043,leaf);render(s,"WildVine")
    s=begin(3.4,(0,0,.78));rock=mat("Flint",(.58,.40,.27));foam=mat("Spring",(.22,.78,.89))
    for x in (-.58,.45):ball("Split boulder",(x,0,.66),(.69,.61,.76),rock)
    for j in range(4):
        pts=[(.015+.11*j,-i*.13,1.13+.32*math.sin(i*.32)-i*i*.012) for i in range(10)]
        for a,b in zip(pts,pts[1:]):rod("Torrent",a,b,.047,foam)
    render(s,"WildSpring")
if __name__=="__main__":
    carriers()
    props()
