"""Floating codex with sewn binding and ten independent bent leaves. Glyphs are isolated letters."""
from pathlib import Path
import bpy as b,math,sys
from math import sin,cos,pi
from mathutils import Vector as V
sys.path.insert(0,str(Path(__file__).parent))
from cast import ease,key,home,out
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene;r=s.render;r.engine='BLENDER_WORKBENCH';r.film_transparent=True;r.fps=30
s.display.render_aa='8';sh=s.display.shading;sh.light='STUDIO';sh.color_type='MATERIAL';sh.show_cavity=True;sh.studio_light='paint.sl'
s.view_settings.view_transform='Standard'
r.resolution_x=r.resolution_y=300;r.resolution_percentage=100
camera=b.data.cameras.new('Reader');cam=b.data.objects.new('Reader',camera);s.collection.objects.link(cam)
s.camera=cam;camera.type='ORTHO';camera.ortho_scale=3.35
cam.location=(4,-8,4);cam.rotation_euler=(-cam.location).to_track_quat('-Z','Y').to_euler()
def mat(name,c):
 m=b.data.materials.new(name);m.diffuse_color=(*c,1);return m
gold=mat('Illuminated gilt',(1,.53,.07));indigo=mat('Indigo vellum',(.105,.043,.27));light=mat('Ivory',(1,.95,.66));edge=mat('Leaf edges',(.88,.56,.18))
def node(n,p=None):
 o=b.data.objects.new(n,None);s.collection.objects.link(o);o.parent=p;return o
def box(p,n,v,dim,m):
 b.ops.mesh.primitive_cube_add(size=1);o=b.context.object;o.name=n;o.dimensions=dim;b.ops.object.transform_apply(location=False,rotation=False,scale=True);o.parent=p;o.location=v;o.data.materials.append(m)
 be=o.modifiers.new('Binding bevel','BEVEL');be.width=.016;be.segments=2;return o
book=node("Scripture");covers=[]
box(book,'Sewn spine',(0,0,-.06),(.16,1.44,.18),indigo)
for y in (-.64,-.48,-.07,.07,.48,.64):box(book,'Spine band',(0,y,-.06),(.185,.045,.2),gold)
for j in (-1,1):
 c=node('Hinged cover',book);covers.append(c)
 box(c,'Gilt edge',(j*.537,0,-.125),(1.056,1.49,.09),gold)
 box(c,'Cover',(j*.54,0,-.18),(1,1.41,.07),indigo)
 box(c,'Leaf block',(j*.515,0,-.02),(.965,1.355,.132),edge)
 box(c,'Open folio',(j*.515,0,.055),(.97,1.36,.03),light)
 for h in range(5):box(c,'Bound signature',(j*.515,0,-.069+h*.028),(.976,1.36,.009),light)
 for v,dim in [((j*.55,0,-.225),(.082,.8,.024)),((j*.55,.17,-.225),(.48,.08,.024))]:box(c,'Gold cross',v,dim,gold)
 for side in (-1,1):box(c,'Trim',(j*.55,.6*side,-.22),(.83,.025,.02),gold)
 for a in (.14,.96):box(c,'Trim',(j*a,0,-.22),(.025,1.21,.02),gold)
leaves=[]
for i in range(10):
 mesh=b.data.meshes.new('Leaf');o=b.data.objects.new('Parchment %d'%i,mesh);s.collection.objects.link(o);o.parent=book
 mesh.from_pydata([(a/12,(j-.5)*1.31,.094+.067*sin(pi*a/12)) for a in range(13) for j in range(2)],[],[(a*2,a*2+2,a*2+3,a*2+1) for a in range(12)])
 mesh.materials.append(light if i%2 else edge)
 o.modifiers.new('Paper','SOLIDIFY').thickness=.009;leaves.append(o)
for i in range(73):
 s.frame_set(i+1);t=i/30;a=ease(t,.47,.67)-ease(t,1.88,2.2)
 book.rotation_euler=(.48+.055*sin(t*5),-.12,-.78+.1*sin(t*4));key(book)
 for j,c in zip((-1,1),covers):c.rotation_euler.y=-j*(1.27-1.14*a);key(c)
 for j,o in enumerate(leaves):
  o.rotation_euler.y=-1.56+(ease(t,.53+.04*j,.682+.04*j)*2-1)*1.37*a
  o.location.z=.07+j*.001;key(o)
s.frame_end=73
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(home/'LivingWord.blend'))
for i in range(13,69):
 s.frame_set(i+1);r.filepath=str(out/f'Book{i:02}.png');b.ops.render.render(write_still=True)
for o in s.objects:o.hide_render=(o!=cam)
cam.location=(0,0,4);cam.rotation_euler=(0,0,0);camera.ortho_scale=1
sh.light='FLAT';sh.show_cavity=False
font=b.data.fonts.load('C:/Windows/Fonts/timesbd.ttf')
r.resolution_x=r.resolution_y=96
for i,char in enumerate('אבגדהוזחטיכלמנסעפצקרשת'):
 m=b.data.curves.new('Letter','FONT');m.body=char;m.font=font;m.align_x=m.align_y='CENTER';m.extrude=.024;m.bevel_depth=.003;m.size=1.38
 o=b.data.objects.new('Letter',m);s.collection.objects.link(o);m.materials.append(mat('Letter light',(1,1,1)))
 r.filepath=str(out/f'Letter{i:02}.png');b.ops.render.render(write_still=True);o.hide_render=True
