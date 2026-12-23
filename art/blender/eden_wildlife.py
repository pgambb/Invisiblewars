"""Original articulated Eden sheep and dove. Blender 4.2; fixed camera and ground origin."""
import bpy as b, math as m, json
from pathlib import Path
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Invisible Wars/Assets/Resources/EdenWildlife'
OUT.mkdir(parents=True,exist_ok=True)
b.ops.wm.read_factory_settings(use_empty=True);s=b.context.scene
s.render.engine='CYCLES';s.cycles.samples=12;s.cycles.use_denoising=True
s.render.resolution_x=s.render.resolution_y=256;s.render.resolution_percentage=100
s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA';s.render.film_transparent=True
s.world=b.data.worlds.new('Daylight');s.world.use_nodes=True;s.world.node_tree.nodes['Background'].inputs[0].default_value=(.55,.65,.8,1);s.world.node_tree.nodes['Background'].inputs[1].default_value=.5
s.view_settings.view_transform='Standard';b.context.preferences.filepaths.save_version=0

def mat(name,c):
 a=b.data.materials.new(name);a.diffuse_color=(*c,1);return a
wool=mat('Warm cream fleece',(.79,.73,.58));skin=mat('Brown muzzle and legs',(.24,.17,.11));eye=mat('Dark eye',(.012,.009,.007));feather=mat('Warm grey feathers',(.6,.64,.68));tip=mat('Flight feathers',(.23,.28,.34));beak=mat('Ochre beak',(.6,.35,.12))
def joint(name,p,parent=None):
 o=b.data.objects.new(name,None);s.collection.objects.link(o);o.location=p
 if parent:o.parent=parent
 return o
def ell(name,p,scale,a,parent=None):
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1);o=b.context.object;o.name=name;o.location=p;o.scale=scale;o.data.materials.append(a)
 if parent:o.parent=parent
 return o
sheep=joint('Sheep ground root',(0,0,0))
ell('Fleece body',(0,0,.63),(.58,.29,.32),wool,sheep)
for i in range(11):
 t=i*m.tau/11;ell('Fleece curls',(.4*m.cos(t),.19*m.sin(t),.76),(.19,.14,.17),wool,sheep)
head=joint('Grazing neck',(.4,0,.73),sheep)
ell('Wool crown',(.13,0,.07),(.23,.21,.23),wool,head);ell('Muzzle',(.3,0,-.04),(.2,.13,.13),skin,head)
for side in [-1,1]:
 ell('Ear',(.12,side*.24,.09),(.16,.11,.055),skin,head);ell('Eye',(.27,side*.137,.065),(.026,.018,.026),eye,head)
legs=[]
for x in [-.34,.32]:
 for y in [-.17,.17]:
  j=joint('Walking leg',(x,y,.49),sheep);ell('Shank',(0,0,-.18),(.06,.055,.22),skin,j);ell('Hoof',(.035,0,-.43),(.09,.065,.055),skin,j);legs.append(j)
ell('Tail',(-.57,0,.68),(.18,.1,.12),wool,sheep)
bird=joint('Dove ground root',(0,0,0));ell('Dove body',(0,0,.16),(.3,.14,.14),feather,bird);ell('Dove head',(.27,0,.25),(.13,.11,.12),feather,bird);ell('Beak',(.41,0,.24),(.085,.035,.035),beak,bird)
for side in [-1,1]:ell('Bird eye',(.31,side*.1,.28),(.017,.013,.017),eye,bird)
ell('Tail feathers',(-.37,0,.18),(.23,.13,.04),tip,bird)
wings=[]
for side in [-1,1]:
 j=joint('Articulated wing',(0,side*.1,.22),bird);wings.append(j)
 ell('Wing coverts',(-.03,side*.17,0),(.23,.26,.045),feather,j)
 for i in range(5):ell('Primary feather',(-.15+i*.07,side*(.37+.02*i),0),(.055,.26-.02*i,.022),tip,j)
b.ops.object.camera_add(location=(0,-7,4.2));camera=b.context.object;target=Vector((0,0,.5));camera.rotation_euler=(target-camera.location).to_track_quat('-Z','Y').to_euler();camera.data.type='ORTHO';camera.data.ortho_scale=2.15;s.camera=camera
b.ops.object.light_add(type='AREA',location=(-3,-4,6));b.context.object.data.energy=450;b.context.object.data.shape='DISK';b.context.object.data.size=5
s.frame_set(0);b.context.view_layer.update();p=world_to_camera_view(s,camera,Vector((0,0,0)))
(OUT/'pivot.json').write_text(json.dumps({'x':p.x,'y':p.y,'canvasWorldHeight':2.15}))
def hide(root,value):
 root.hide_render=value
 for o in root.children_recursive:o.hide_render=value
for clip in ['SheepWalk','SheepGraze','BirdFlight']:
 folder=OUT/clip;folder.mkdir(exist_ok=True);hide(sheep,clip=='BirdFlight');hide(bird,clip!='BirdFlight')
 for i in range(12):
  t=i*m.tau/12
  head.rotation_euler.y=(.48+.27*m.sin(t)) if clip=='SheepGraze' else .035*m.sin(t)
  for k,j in enumerate(legs):j.rotation_euler.y=.33*m.sin(t+(0 if k in [0,3] else m.pi)) if clip=='SheepWalk' else 0
  for k,j in enumerate(wings):j.rotation_euler.x=(1 if k==0 else -1)*(.25+.95*m.sin(t))
  for j in [head,*legs,*wings]:j.keyframe_insert(data_path='rotation_euler',frame=(0 if clip=='SheepWalk' else 12 if clip=='SheepGraze' else 24)+i)
  s.render.filepath=str(folder/f'{i:02}.png');b.ops.render.render(write_still=True)
hide(sheep,False);hide(bird,False);bird.location.x=2
b.ops.wm.save_as_mainfile(filepath=str(ROOT/'art/blender/EdenWildlife.blend'))
