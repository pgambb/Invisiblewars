"""Blender 4.2 -b -P art/blender/elior.py [-- proof]. Build the bridge guardian from the planted staff rig."""
import bpy as b, math as m,sys
from pathlib import Path
from mathutils import Vector as V, Matrix as M
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import key,node,hinge,joint,assets
b.ops.wm.open_mainfile(filepath=str(base/'Guard/BandedStaffMantle.blend'),use_scripts=False)
s=b.context.scene; d=s.objects
root=d['Fighter root'];head=d['Head'];staff=d['Staff between hands'];chest=d['Torso'];pelvis=d['Pelvis']
def mat(h):
 a=b.data.materials.new(h);a.diffuse_color=tuple((i/255)**2.2 for i in bytes.fromhex(h))+(1,);return a
def facet(parent,material,pts,depth=.04):
 p=list(map(V,pts));n=len(p)
 if (p[1]-p[0]).cross(p[2]-p[0]).y>0:p.reverse()
 a=b.data.meshes.new("Fold")
 a.from_pydata(p+[v+V((0,depth,0)) for v in p]+[sum(p,V())/n-V((0,depth*.66,0))],[],[(i,(i+1)%n,2*n) for i in range(n)]+[(i,n+i,n+(i+1)%n,(i+1)%n) for i in range(n)]+[tuple(range(2*n-1,n-1,-1))])
 a.materials.append(material);o=b.data.objects.new("Fold",a);s.collection.objects.link(o);o.parent=parent;return o
for o in list(head.children):
 if o.name.startswith(('Silver','Fold.012','Fold.013','Fold.014','Plate.004','Link.002','Link.004')):o.hide_render=True
for old,new in [('54366e','262433'),('9b87ac','524553'),('Sage wool','34303d'),('Rolled linen','8e6242'),('Fittings','bc8547'),('544a50','281f22')]:
 for a in list(b.data.materials):
  if a.name.split('.')[0]==old:a.diffuse_color=mat(new).diffuse_color
bronze=mat('bf8443');light=mat('ffea9e');cloak=mat('292431')
for i in range(16):
 a=i*m.tau/16;x=.17*m.cos(a);y=.165*m.sin(a)
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=1)
 o=b.context.object;o.parent=head;o.location=(x,y,.268+.041*m.sin(i*8));o.scale=(.105,.119,.113+.04*m.cos(i));o.data.materials.append(mat(['261d21','342628','42302d'][i%3]))
b.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1)
o=b.context.object;o.parent=head;o.location=(0,.003,.32);o.scale=(.224,.217,.126);o.data.materials.append(mat('322427'))
for o in list(d):
 if o.type=='MESH' and o.active_material and o.active_material.name in ['Shoulder and hem','Ivory enamel','Equipment','Dyed cloth']:
  o.active_material=bronze if 'Knee' in o.name else mat('594036')
for side in [-1,1]:
 facet(chest,cloak,[(0,-.34,.70),(side*.28,-.22,.88),(side*.57,-.12,.67),(side*.37,-.30,.58),(0,-.37,.59)],.11)
 for j in range(2):
  facet(chest,bronze,[(side*.36,-.30,.62-j*.05),(side*.56,-.13,.72-j*.05),(side*.54,-.13,.68-j*.05),(side*.36,-.30,.59-j*.05)])
 facet(staff,bronze,[(0,0,1.07),(.135*side,0,1.27),(.115*side,0,1.42),(.068*side,0,1.275),(0,0,1.17)])
facet(staff,light,[(-.079,-.03,1.32),(0,-.03,1.49),(.079,-.03,1.32),(0,-.03,1.20)],.09)
wings=[]
for side in (-1,1):
 wing=node("Spirit wing",chest);wing.location=(side*.21,.22,.60);wings.append(wing)
 for layer in range(3):
  for j in range(10):
   t=j/9
   p=V((side*(.035+t*.66),.11-layer*.08,.02+t*.64+.052*layer))
   q=V((side*(.12+1.23*t),.31-layer*.09,-.96+.97*t*t))
   v=(q-p)*(1-.28*layer);u=V((-v.z,0,v.x)).normalized()*.134
   facet(wing,mat(['fbf1cf','dbc39a','fff9eb'][(j+layer)%3]),[p-u*.48,p+u*.46,p+v*.4+u,p+v*.74+u*.8,p+v,p+v*.65-u,p+v*.3-u],.063)
s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100;s.display.render_aa='8'
s.camera.data.ortho_scale=3.88
dest=assets/'Elior';dest.mkdir(exist_ok=True)
proof=sys.argv[-1]=='proof'
initial=root.matrix_world.copy()
for clip,count,offset in [('Guard',44,1),('Ghost',44,51),('Strike',16,101),('Catch',12,121),('Pray',18,141),('Rise',18,161),('Hurt',9,181)]:
 s.timeline_markers.new(clip,frame=offset)
 for i in range(count):
  f=offset+i;s.frame_set(f)
  t=m.tau*i/count;w=m.sin(i*m.pi/(count-1))**2
  ghost=clip in ('Ghost','Rise')
  for side,wing in zip((-1,1),wings):
   wing.scale=(1,)*3 if ghost else (.0001,)*3
   wing.rotation_euler=(.14*m.sin(t-.5),side*(.25*m.cos(t)-.37*w*(clip=='Rise')),side*(.45+.31*m.sin(t)))
   key(wing)
  # Preserve the source cyclic leg solution and bake the weapon and two-arm reach in chest space.
  s.frame_set(1+i%44)
  rest=chest.rotation_euler.copy();neck=head.rotation_euler.copy()
  s.frame_set(f)
  if clip not in ('Guard','Ghost'):
   chest.rotation_euler=rest;head.rotation_euler=neck
   chest.rotation_euler.x+=w*{'Strike':.24,'Catch':.09,'Hurt':-.31,'Pray':.14,'Rise':-.11}[clip]
   chest.rotation_euler.z+=.33*w*(clip=='Strike')
   head.rotation_euler.x+=w*(.34 if clip=='Pray' else -.13)
   key(chest);key(head)
  attack=w*(clip=='Strike');block=w*(clip=='Catch');pray=w*(clip=='Pray')
  staff.rotation_euler=(.40*attack+.15*block,-.27+1.35*block-1.03*attack+.27*pray,0)
  staff.location=V((.12-.18*block-.12*pray,-.52-.17*attack,.79+.41*block+.36*attack+.18*pray))
  key(staff)
  for sign,label in [(1,'Weapon shoulder'),(-1,'Guard shoulder')]:
   upper=d[label];hand=d['Glove.001' if sign>0 else 'Glove'];lower=d[label+' elbow']
   end=staff.location+staff.rotation_euler.to_matrix()@V((0,0,(.048 if sign>0 else .47)-.19*attack-.35*block))
   end=chest.matrix_basis.inverted()@(end-pelvis.location)
   a=upper.location.copy();length=max(.47,(a-end).length*.504)
   mid=joint(a,end,V((sign*.72,.08,-.55)),length,length)
   lower.location=mid;hand.location=end
   upper.rotation_euler=hinge(a,mid,upper);lower.rotation_euler=hinge(mid,end,lower)
   upper.scale.z=length/.30;lower.scale.z=length/.28
   for o in [upper,lower,hand]:key(o)
  for o in [*wings,staff,*[d[k] for k in ['Glove','Glove.001','Weapon shoulder','Guard shoulder','Weapon shoulder elbow','Guard shoulder elbow']]]:
   if o.animation_data:
    for curve in o.animation_data.action.fcurves:
     for mod in list(curve.modifiers):curve.modifiers.remove(mod)
  b.context.view_layer.update()
  assert root.matrix_world==initial
  if not proof or i==count//2:
   s.render.filepath=str((base.parents[1]/'work' if proof else dest)/f'{clip}_{i:02}.png')
   b.ops.render.render(write_still=True)
s.frame_end=189;s.frame_set(1)
if not proof:b.ops.wm.save_as_mainfile(filepath=str(base/'Guard/Elior.blend'))
