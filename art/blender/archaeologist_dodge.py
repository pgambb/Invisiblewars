"""Articulated Archaeologist evasions. Blender 4.2 -b -P this file -- [proof|all].
Fixed camera/root; inherited equipment; pelvis/spine/elbows/knees and independent hat.
"""
import bpy as b, math as m, sys
from pathlib import Path
from mathutils import Vector as V, Matrix as M
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import node,hinge,key
out=base/'ArchaeologistDodge';out.mkdir(exist_ok=True)
assets=base.parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeArt/ArchaeologistDodge'
assets.mkdir(exist_ok=True)
b.context.preferences.filepaths.save_version=0
clips={'Sidestep':.8,'Roll':1.3,'NearMiss':1.0,'SaveHat':1.8,'Graze':1.0,'Failed':.8,'PinnedHat':1.9}
proof=sys.argv[-1]=='proof'
def smooth(x):
 x=max(0,min(1,x));return x*x*(3-2*x)
def pulse(t,a,b,c):return smooth((t-a)/(b-a))*(1-smooth((t-b)/(c-b)))
def solve(a,c,pole,u=.48,v=.39):
 delta=c-a;length=max(.1001,min(u+v-.0001,delta.length));n=delta.normalized();k=(u*u-v*v+length*length)/(2*length)
 return a+n*k+(pole-n*pole.dot(n)).normalized()*m.sqrt(max(0,u*u-k*k))
def parent_keep(o,p):
 world=o.matrix_world.copy();o.parent=p;o.matrix_world=world
for variant in (['FieldWhip'] if proof else ['FieldWhip','CopperWhip','FieldWhipVest','CopperWhipVest']):
 b.ops.wm.open_mainfile(filepath=str(base/'Guard'/f'{variant}.blend'),use_scripts=False)
 s=b.context.scene;s.frame_set(1);d=s.objects
 for o in list(d):o.animation_data_clear()
 root=d['Fighter root'];pelvis=d['Pelvis'];chest=d['Torso'];head=d['Head']
 rest={o:o.matrix_basis.copy() for o in d}
 # Preserve upper-arm silhouettes and give the forearms an actual elbow pivot.
 elbows=[]
 for label in ('Guard shoulder','Weapon shoulder'):
  arm=d[label];elbow=node(label+' dodge elbow',arm);elbow.location=(0,0,-.30)
  for o in list(arm.children):
   if o==elbow:continue
   lower=o.name.startswith(('Gauntlet','Glove','Whip grip','Braided leather'))
   if o.type=='MESH' and o.name.startswith('Plate'):
    lower=max(v.co.z for v in o.data.vertices)<-.28
   if lower:parent_keep(o,elbow)
  elbows.append(elbow)
 # The approved hat consists of the shell/band/gem above the face.
 hat=node('Independent adventure hat',head)
 for o in list(head.children):
  if o==hat or o.hide_render or o.type!='MESH':continue
  if min(v.co.z for v in o.data.vertices)>.205:parent_keep(o,hat)
 assert len(hat.children)>=2,'Hat components not found'
 satchel=d['Leather field satchel'];satchelRest=satchel.matrix_basis.copy()
 for clip,duration in clips.items():
  if sys.argv[-1]=='near' and clip!='NearMiss':continue
  if sys.argv[-1]=='hat' and clip not in ('SaveHat','PinnedHat'):continue
  frames=round(duration*20)+1;s.frame_start=1;s.frame_end=frames;s.render.fps=20
  for o in list(d):o.animation_data_clear()
  hatLaunch=None
  for i in range(frames):
   s.frame_set(i+1);t=i/(frames-1)
   for o,mat in rest.items():o.matrix_basis=mat
   for elbow in elbows:elbow.rotation_euler=(0,0,0)
   hat.location=(0,0,0);hat.rotation_euler=(0,0,0)
   dodge=pulse(t,0,.42,1);late=pulse(t,.32,.58,1)
   rolling=clip in ('Roll','SaveHat')
   special=clip in ('SaveHat','PinnedHat')
   rollEnd=.58 if special else .82
   tumble=smooth((t-.16)/(rollEnd-.16))
   crouch=pulse(t,0,.2,.95 if not special else .65)
   lean=dodge*(.64 if clip in ('NearMiss','PinnedHat') else .12)
   if clip=='Failed':dodge=.22*late;lean=-.24*late
   if clip=='Graze':lean=.16*dodge-.22*pulse(t,.42,.56,.9)
   shift= (0 if clip in ('NearMiss','PinnedHat') else -.22*dodge) if not rolling else -.48*pulse(t,.08,.48,.95)
   pelvis.location=rest[pelvis].translation+V((shift,0,-(.16*dodge if not rolling else .40*crouch)))
   pelvis.rotation_euler=(0,0,0)
   chest.rotation_euler=(0,lean,.18*dodge)
   chest.scale=(1,1,1)
   if rolling:
    # Curl before shoulder contact; rotate the curled articulated body, never an upright sprite.
    curl=pulse(t,.08,.3,rollEnd+.12)
    pelvis.rotation_euler.y=-m.tau*tumble
    chest.rotation_euler.y=.70*curl
    pelvis.location.z=.90-.40*curl
    head.rotation_euler.y=.45*curl
   else:head.rotation_euler=(0,-lean*.65,-.13*dodge)
   if special:
    pickup=pulse(t,.57,.73,.96)
    pelvis.location.z-=.55*pickup
    chest.rotation_euler.y+=.55*pickup
    head.rotation_euler.y-=.30*pickup
   for n,suffix in enumerate(('', '.001')):
    sign=-1 if n==0 else 1;hip=d['Hip'+suffix];knee=d['Knee'+suffix];boot=d['Planted boot'+suffix]
    home=rest[boot].translation.copy()
    if rolling and .16<t<rollEnd:
     curl=pulse(t,.08,.3,rollEnd+.12)
     offset=V((sign*.29,-.12,.12-.90+.36*curl))
     ankle=pelvis.location+pelvis.rotation_euler.to_matrix()@offset
     boot.location=ankle-V((0,0,.14));boot.rotation_euler.y=-m.tau*tumble+.45*curl
    else:
     footStep=pulse(t,.04 if n==0 else .19,.42,.96)
     boot.location=home+V((shift*(.6 if n==0 else 1.3),0,.08*m.sin(m.pi*footStep) if clip not in ('NearMiss','PinnedHat') else 0))
     boot.rotation_euler.z=sign*.10*dodge
     ankle=boot.location+V((0,0,.14))
    a=pelvis.location+pelvis.rotation_euler.to_matrix()@hip.location
    pole=pelvis.rotation_euler.to_matrix()@V((sign*.3,-1,0))
    mid=solve(a,ankle,pole)
    hip.rotation_euler=(pelvis.rotation_euler.to_matrix().transposed()@V((0,0,-1)).rotation_difference((mid-a).normalized()).to_matrix()).to_euler()
    knee.location=mid;knee.rotation_euler=hinge(mid,ankle,knee)
   for n,label in enumerate(('Guard shoulder','Weapon shoulder')):
    arm=d[label];arm.rotation_euler=rest[arm].to_euler()
    arm.rotation_euler.y+=(-.6 if n==0 else .4)*dodge
    arm.rotation_euler.x-=.28*dodge
    elbows[n].rotation_euler.y=(-.9 if rolling else -.45)*dodge
   if rolling:
    b.context.view_layer.update()
    bodyMeshes=[o for o in root.children_recursive if o.type=='MESH' and not o.hide_render and o not in hat.children]
    low=min((o.matrix_world@v.co).z for o in bodyMeshes for v in o.data.vertices)
    # Ground contact follows the feet, shoulder and upper back through the roll.
    for part in (pelvis,d['Knee'],d['Knee.001'],d['Planted boot'],d['Planted boot.001']):part.location.z-=low
   if clip=='NearMiss':
    for n,label in enumerate(('Guard shoulder','Weapon shoulder')):
     d[label].rotation_euler.z+=(1 if n==0 else -1)*.36*dodge
   if special:
    # Hat flies ballistically, rests on the ground, then is collected by the reaching hand.
    b.context.view_layer.update()
    headWorld=head.matrix_world.copy()
    detach=.42 if clip=='PinnedHat' else .20
    if detach<t<.73:
     if hatLaunch is None:hatLaunch=headWorld@V((0,0,.25))
     u=min(1,(t-detach)/.22)
     world=hatLaunch.lerp(V((.30,.05,.10)),u)
     world.z+=.35*4*u*(1-u)
     hat.matrix_world=M.Translation(world)@M.Rotation(.35*m.sin(m.pi*u),4,'Y')@M.Translation(V((0,0,-.25)))
    elif .73<=t<.94:
     u=smooth((t-.73)/.21);target=headWorld@V((0,0,.25))
     hat.matrix_world=M.Translation(V((.30,.05,.10)).lerp(target,u))@M.Translation(V((0,0,-.25)))
    # Solve the free hand to the hat during pickup, with knees and spine lowered first.
    b.context.view_layer.update()
    arm=d['Guard shoulder'];elbow=elbows[0]
    goal=chest.matrix_world.inverted()@(hat.matrix_world@V((0,0,.25)))
    origin=arm.location.copy();delta=goal-origin
    if delta.length>.565:goal=origin+delta.normalized()*.565
    middle=solve(origin,goal,V((-.6,-1,0)),.30,.27)
    upper=V((0,0,-1)).rotation_difference((middle-origin).normalized())
    lower=upper.inverted()@V((0,0,-1)).rotation_difference((goal-middle).normalized())
    blend=smooth((t-.60)/.10)*(1-smooth((t-.93)/.07))
    arm.rotation_euler=arm.rotation_euler.to_quaternion().slerp(upper,blend).to_euler()
    elbow.rotation_euler=elbow.rotation_euler.to_quaternion().slerp(lower,blend).to_euler()
   elif clip=='NearMiss':hat.location.z=.045*pulse(t,.38,.45,.58)
   satchel.rotation_euler=satchelRest.to_euler();satchel.rotation_euler.y=.3*m.sin(t*m.tau)*dodge
   for o in (pelvis,chest,head,hat,satchel,*elbows,d['Weapon shoulder'],d['Guard shoulder'],d['Hip'],d['Hip.001'],d['Knee'],d['Knee.001'],d['Planted boot'],d['Planted boot.001']):key(o)
  s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100;s.display.render_aa='8'
  b.ops.wm.save_as_mainfile(filepath=str(out/f'{variant}{clip}.blend'),copy=True)
  indices=[0,round((frames-1)*.42),round((frames-1)*.65),frames-1] if proof else range(frames)
  for i in indices:
   s.frame_set(i+1);s.render.filepath=str((out if proof else assets)/f'{variant}{clip}_{i:02}.png');b.ops.render.render(write_still=True)
  print('DODGE',variant,clip,frames,flush=True)
