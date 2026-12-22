"""Reproducible low-poly legendary props. Blender 4.2, transparent fixed framing."""
import bpy as b,math as m,json
from pathlib import Path
from mathutils import Vector as V
from bpy_extras.object_utils import world_to_camera_view
base=Path(__file__).resolve().parent;out=base/'LegendaryProps';out.mkdir(exist_ok=True)
assets=base.parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeArt/LegendaryProps';assets.mkdir(exist_ok=True)
b.context.preferences.filepaths.save_version=0
def mat(name,color):
 x=b.data.materials.new(name);x.diffuse_color=(*color,1);return x
def cylinder(name,a,z,r,material,vertices=12):
 a=V(a);z=V(z);delta=z-a
 b.ops.mesh.primitive_cylinder_add(vertices=vertices,radius=r,depth=delta.length,location=(a+z)/2)
 o=b.context.object;o.name=name;o.rotation_euler=V((0,0,1)).rotation_difference(delta).to_euler();o.data.materials.append(material);return o
def scene():
 b.ops.wm.read_factory_settings(use_empty=True);s=b.context.scene;s.render.engine='BLENDER_WORKBENCH';s.render.film_transparent=True
 s.display.shading.light='STUDIO';s.display.shading.show_shadows=True;s.display.shading.show_cavity=True;s.display.shading.color_type='MATERIAL';s.display.render_aa='16'
 s.render.resolution_x=768;s.render.resolution_y=512;s.render.resolution_percentage=100
 b.ops.object.camera_add(location=(6,-12,8));cam=b.context.object;cam.rotation_euler=(V((0,0,0))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=8;s.camera=cam
 return s
s=scene();wood=mat('Heartwood',(.47,.26,.10));dark=mat('Bark grooves',(.14,.065,.025));rope=mat('Hemp',(.56,.42,.23))
cylinder('Massive ancient timber',(-3,0,0),(3,0,0),.62,dark,14)
for i in range(14):
 angle=i*m.tau/14
 a=(-3+.06*m.sin(i),.60*m.cos(angle),.60*m.sin(angle));z=(3+.06*m.cos(i),a[1],a[2])
 cylinder('Uneven bark ridge',a,z,.14,mat('Bark '+str(i),(.25+.035*(i%4),.115+.018*(i%3),.045)),5)
for end in [-1,1]:
 x=end*3.02;cylinder('Cut end',(x,0,0),(x+end*.02,0,0),.60,wood,14)
 for r in [.13,.25,.38,.51]:
  for i in range(24):
   a=i*m.tau/24;z=(i+1)*m.tau/24
   cylinder('Growth ring',(x+end*.025,r*m.cos(a),r*m.sin(a)),(x+end*.025,r*m.cos(z),r*m.sin(z)),.012,dark,5)
 for j in range(4):
  x=end*2.25+(j-1.5)*.07
  for i in range(24):
   a=i*m.tau/24;z=(i+1)*m.tau/24
   cylinder('Rope binding',(x,.70*m.cos(a),.70*m.sin(a)),(x,.70*m.cos(z),.70*m.sin(z)),.047,rope,6)
 # Editable suspension ropes; runtime draws the continuation to its virtual pivot.
 o=cylinder('Suspension rope',(end*2.25,0,.7),(end*2.25,0,9),.045,rope,8);o.hide_render=True
for x,y,z in [(-1,.35,.45),(1,-.4,.3),(.4,.2,-.5)]:cylinder('Broken branch stub',(x,y,z),(x+.3,y*2,z*2),.16,dark,7)
for i in range(7):cylinder('Loose bark',(-2+i*.7,-.64,-.2),(-1.7+i*.7,-.71,-.38),.04,wood,4)
b.context.view_layer.update()
anchors=[world_to_camera_view(s,s.camera,V((end*2.25,0,.7))) for end in [-1,1]]
(out/'LogAnchors.json').write_text(json.dumps([[v.x,v.y] for v in anchors]))
b.ops.wm.save_as_mainfile(filepath=str(out/'SwingingTimber.blend'));s.render.filepath=str(assets/'SwingingTimber.png');b.ops.render.render(write_still=True)
s=scene();s.camera.location=(0,-12,5);s.camera.rotation_euler=(V((0,0,0))-s.camera.location).to_track_quat('-Z','Y').to_euler();s.camera.data.ortho_scale=5.8
wood=mat('Weathered dark shaft',(.17,.09,.045));iron=mat('Forged iron',(.32,.36,.40));bronze=mat('Weathered bronze',(.40,.25,.10));leather=mat('Leather grip',(.27,.15,.075))
cylinder('Roman spear shaft',(-2.2,0,0),(1.4,0,0),.06,wood)
for i in range(20):cylinder('Leather grip wrap',(-.6+i*.038,0,0),(-.58+i*.038,0,0),.082,leather)
for x in [-2.15,-.65,.2,1.25]:cylinder('Bronze fitting',(x,0,0),(x+.08,0,0),.087,bronze)
verts=[(1.3,0,0),(1.65,0,.24),(2.35,0,0),(1.65,0,-.24),(1.65,-.065,0),(1.65,.065,0)]
faces=[(0,1,4),(1,2,4),(2,3,4),(3,0,4),(1,0,5),(2,1,5),(3,2,5),(0,3,5)]
mesh=b.data.meshes.new('Leaf spearhead');mesh.from_pydata(verts,[],faces);o=b.data.objects.new('Forged leaf-shaped spearhead',mesh);s.collection.objects.link(o);o.data.materials.append(iron)
b.ops.wm.save_as_mainfile(filepath=str(out/'SpearOfJesus.blend'));s.render.filepath=str(assets/'SpearOfJesus.png');b.ops.render.render(write_still=True)
print('PASS legendary prop sources and textures')
