"""Run from Blender 4.2 with -- heroes, foes or workers. Bake into staging, keeping original animation sources editable."""
import bpy as b, sys, math, runpy, json, shutil
from pathlib import Path
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
import celestial as c,generate_prototype_art as art
from celestial import shell,rod,facet,gem,material
from mathutils import Vector as V
group=sys.argv[-1]
out=base/'Cast'
work=base.parents[1]/'work'/'Cast'/group
for folder in [out,work]:folder.mkdir(parents=True,exist_ok=True)
source=art.UNITY
art.UNITY=work
b.context.preferences.filepaths.save_version=0
def layer(rig):
    s=c.s=b.context.scene
    if s.get('finishedCast'):return
    objs=b.data.objects
    root=objs.get('Fighter root');head=objs.get('Head')
    if not root or not head:return
    c.bound=[]
    def remove(parent,names):
        for o in list(parent.children):
            if o.name.split('.')[0] in names:o.hide_render=o.hide_viewport=True
    def patch(g,a,y,points,width=.036,bulge=.021,name='Fold'):
        return facet(g,a,[(x,y,z) for x,z in points],width,name,bulge)
    def band(g,a,z,w,d,h,y=0,drop=0):
        shell(g,a,[(z,w,d,y,0,drop),(z+h,w,d,y,0,drop)],12)
    def original(name,default):
        o=objs.get(name)
        return o.data.materials[0] if o and o.type=='MESH' and o.data.materials else default
    son=rig.startswith('Prodigal')
    fists=bool(objs.get('Guard shoulder fist'))
    ally=rig=='ManOfValour'
    mairi=rig.startswith('Scholar')
    old=rig.startswith(('Minister','Scholar','Moses')) and not rig.startswith(('MosesGuard','MosesArcher','MosesCommander','MosesChariot'))
    minister=rig.startswith('Minister')
    whip=rig.startswith('Archaeologist')
    egypt=bool(objs.get('Chest and waist'))
    metal=rig in ('Warrior','FutureThug','CampInfiltrator','MosesGuard','MosesCommander')
    occult=rig in ('FalseProphet','FalseGuide','AbrahamDisguise')
    hood=rig.startswith('Scholar') or occult or rig in ('Bowman','Moses')
    skin,hair,coal,hide,brass,bone,trim,iron,copper=[material(h) for h in (
        'ad704b' if son or egypt else 'c48358' if not old else 'c6936b',
        'd6cebb' if old else '583722' if son or whip else '291e21','181421','442e28','d7a451','f2ddac','edcb84','485268','935439')]
    wool=material('a64725') if son else material('3c6474') if ally else original('Padded torso',material('7e4855'))
    coat=material('dfbc7b') if son else material('ae8c69') if ally else original('Chestplate',wool)
    if old:coat=material('d4bd93' if minister else '61529c')
    if whip:coat=material('8b9367')
    if metal:coat=iron
    if mairi:
        skin=material('ce9470');hair=material('544a50')
        wool=material('54366e');coat=material('9b87ac')
    if minister:
        skin=material('945938');hair=material('443131')
    if whip:
        skin=material('a76140');hair=material('292022')
    remove(head,{'Head','Face','Hair','Hair at nape','Nose','Weathered beard','Swept hair','Eyes','Temple curl','Beard','Tailored hood','Bronze cap','Hood crown','Mask','Travel hat brim','Travel hat crown','Speaking mouth','Kohl eye','Helmet crown','Cheek guard','Visor','Visor light','Angled brow'})
    shell(head,skin,[(-.079,.103,.119,-.056),(-.025,.162,.177,-.034),(.106,.198,.202,-.013),(.24,.192,.193),(.34,.152,.155),(.38,.09,.11)],10)
    rod(root,skin,(0,0,1.71),(0,0,1.98),.133)
    if mairi:
        shell(root,wool,[(.197,.446,.274),(.72,.376,.281),(1.095,.306,.237)],12)
        band(root,brass,.213,.449,.277,.033)
        shell(root,bone,[(1.688,.239,.26,0,0,.058),(1.79,.249,.248),(1.844,.206,.222)],12)
        for d in (-1,1):
            facet(root,wool,[(.22*d,.119,1.78),(.323*d,.23,1.65),(.513*d,.63,.328),(.02*d,.764,.273)],.06,'Highland cloak')
            rod(root,brass,(.19*d,.224,1.673),(.24*d,.743,.454),.026)
            for k in range(3):
                tone=material(['796d71','ccc1ba','55484d'][k])
                x=d*(.146+.019*k)
                facet(head,tone,[(-.044,-.235,.262+.015*k),(x*.68,-.249,.301+k*.011),(x,-.26,.218),(x+.018*d,-.254,.151),(x-.004*d,-.253,.077-k*.044),(x-.016*d,-.242,.146),(x-.034*d,-.24,.214)],.074,'Silver waves',.008)
            rod(head,brass,(d*.166,-.222,.065),(d*.17,-.22,.013),.01,.015,6)
    for d in [-1,1]:
        rod(head,skin,(.15*d,0,.106),(.214*d,.011,.124),.061,.047,7)
        def side(a,y,pts,dep=.04):patch(head,a,y,[(d*x,z) for x,z in pts],dep,.005)
        if mairi:
            side(coal,-.216,[(.025,.133),(.133,.148),(.111,.106),(.057,.107)])
            side(bone,-.223,[(.033,.128),(.114,.135),(.096,.11),(.056,.112)])
            side(material('30504e'),-.23,[(.054,.135),(.088,.14),(.086,.111),(.062,.111)])
            side(hair,-.224,[(.024,.171),(.09,.186),(.122,.169),(.093,.174),(.026,.162)])
            side(material('99594b'),-.208,[(.099,.084),(.14,.102),(.115,.081)])
            continue
        side(coal,-.214,[(.022,.134),(.136,.163),(.117,.112),(.042,.11)])
        side(material('ff5221') if metal else material('cd54eb') if occult else bone,-.221,[(.041,.137),(.124,.148),(.107,.123),(.048,.12)])
        if not (occult or metal):side(coal,-.229,[(.058,.14),(.086,.143),(.084,.117),(.06,.119)])
        side(hair,-.226,[(.017,.15),(.119,.194),(.16,.174),(.059,.144),(.021,.141)])
    patch(head,skin,-.215,[(-.018,.15),(.015,.15),(.041,.063),(0,.047),(-.038,.065)],.045,.046)
    patch(head,hide,-.215,[(-.076,.014),(-.012,.025),(.068,.016),(.026,.004),(-.058,.003)],.03,.003)
    if mairi:
        patch(head,material('93414a'),-.224,[(-.065,.014),(-.015,.027),(0,.021),(.02,.026),(.062,.014),(.01,.001),(-.023,.002)],.029,.005)
    if (old and not mairi) or ally or occult or rig in ('Hewer','Overseer','RavineAmbusher','ScaffoldWrecker'):
        for d in (-1,1):
            side(hair,-.204,[(0,.042),(.07,.057),(.165,.094),(.128,-.051),(.014,-(.193 if old else .103)),(0,-.087),(.091,.005)],.106)
        patch(head,hair,-.212,[(-.086,-.015),(.083,-.015),(.066,-.1),(0,-(.186 if old else .102)),(-.066,-.073)],.07,.042)
    if ally:
        shell(head,brass,[(.218,.235,.235),(.33,.215,.215),(.44,.091,.115)],12)
        band(head,copper,.207,.25,.249,.044)
        for d in (-1,1):side(brass,-.212,[(.129,.22),(.221,.23),(.208,.027),(.134,-.028)],.153)
    elif metal:
        shell(head,iron,[(.169,.248,.26),(.294,.235,.252),(.414,.126,.143)],10)
        band(head,brass,.173,.254,.282,.046,0,.032)
        patch(head,iron,-.243,[(0,.102),(.202,.143),(.147,-.018),(0,-.109),(-.147,-.018),(-.202,.143)],.178,.076)
        for d in (-1,1):
            side(brass,-.264,[(.122,.12),(.18,.178),(.227,.165),(.19,-.053),(.158,-.09)],.223)
        gem(head,copper,0,-.275,.215,.054,.096,.034)
    elif hood:
        shell(head,wool,[(.198,.258,.258),(.315,.235,.256),(.454,.113,.141,.049)],10)
        for d in (-1,1):
            side(wool,-.215,[(0,.212),(.124,.367),(.256,.251),(.293,-.084),(.173,-.021),(.145,.182)],.35)
            if not mairi:side(brass,-.22,[(0,.192),(.159,.214),(.185,.133),(.151,.184)],.03)
        if not mairi:gem(head,brass,0,-.26,.28,.044,.061,.021)
    elif whip:
        shell(head,hide,[(.217,.36,.341,-.015),(.244,.365,.345,-.01),(.259,.218,.23),(.405,.19,.179),(.435,.142,.145)],12)
        band(head,copper,.261,.224,.239,.052)
        gem(head,brass,0,-.243,.285,.036,.043,.01)
    elif not egypt and not objs.get('Linen head wrap'):
        shell(head,hair,[(.21,.21,.218),(.312,.219,.215,.018),(.416,.132,.139,.025)],10)
        for d in (-1,1):
            for j in range(3):
                y=-.217+.078*j
                facet(head,hair,[(0,y,.263),(.126*d,y-.009,.376),(.229*d,y+.053,.255),(.169*d,y+.08,.048-.04*j),(.137*d,y,.215)],.185,'Swept locks',.034)
    if not egypt:
        remove(root,{'Padded torso','Chestplate','Chest inlay','Chest lames','Baldric belt','Belt clasp','Travel tunic','Shoulder cloak','Mended seam','Chest insignia','Chest gem','Woven mantle','Long stole'})
        shell(root,coat,[(.815,.37,.25,0,0,.074),(1.128,.298,.227),(1.46,.347,.24),(1.695,.391,.231),(1.816,.249,.162)],12)
        band(root,hide,1.048,.356,.266,.127)
        gem(root,brass,0,-.279,1.103,.097,.079,.032)
        if son or ally:
            for i in range(2):
                facet(root,wool,[(-.409,-.172,1.79),(-.181,-.218,1.851),(.377,-.236,1.527-i*.102),(.31,-.26,1.377-i*.084),(-.315,-.26,1.638-i*.035)],.172,'Draped cloak',.041)
            gem(root,brass,-.211,-.299,1.706,.069,.072,.033)
            for j in range(4):
                x=-.138+j*.057
                rod(root,bone,(x,-.304,1.56-x*.53),(x+.021,-.306,1.601-x*.53),.006)
        else:
            for j in range(3):
                z=1.284+.14*j
                shell(root,coat,[(z,.353,.254,0,0,.101),(z+.153,.327,.236,0,0,.065)],10)
            for d in (-1,1):
                facet(root,coat,[(0,-.288,1.592),(.187*d,-.251,1.799),(.39*d,-.141,1.692),(.29*d,-.225,1.396),(.023*d,-.265,1.469)],.106,'Cuirass',.042)
            gem(root,brass,0,-.336,1.603,.089,.112,.035)
            gem(root,material('ec8f52') if not old else bone,0,-.376,1.603,.052,.073,.016)
        if old or occult:
            if not mairi:shell(root,wool,[(.367,.447,.29),(1.038,.312,.234)],12)
            for d in (-1,1):
                patch(root,brass if mairi else wool,-.303,[(d*.158,1.806),(d*.264,1.752),(d*.223,.536),(d*.103,.417)],.036)
                rod(root,brass,(d*.156,-.321,1.79),(d*.103,-.321,.43),.014)
        band(root,wool,1.734,.289,.257,.111,0,.061)
        for d,suffix in [(-1,''),(1,'.001')]:
            hip=objs['Hip'+suffix]
            remove(hip,{'Thigh','Greave','Boot'})
            shell(hip,hide,[(-.519,.123,.12),(-.23,.149,.168),(.03,.151,.151)],8)
            leg=objs.get('Knee hinge'+suffix) if fists else None
            if not leg:leg=hip
            else:remove(leg,{'Boot','Greave'})
            k=.48 if leg!=hip else 0
            shell(leg,hide if son else coat,[(-.91+k,.108,.106,0,d*.065),(-.59+k,.144,.162,0,d*.032),(-.473+k,.128,.146)],8)
            shell(leg,hide,[(-1.01+k,.152,.249,-.084,d*.075),(-.89+k,.15,.221,-.082,d*.075),(-.796+k,.118,.137,-.026,d*.072)],8,name='Field boot',edge=.012)
            band(leg,brass if metal else copper,-.765+k,.128,.148,.044,0,d*.057)
            arm=objs['Guard shoulder' if d<0 else 'Weapon shoulder']
            if not fists:
                remove(arm,{'Overlapping shoulder plate','Upper arm','Wrapped sleeve'})
                rod(arm,wool,(0,0,.027),(d*.031,0,-.327),.154,.121)
                for j in range(3 if mairi else 2):
                    z=-.212+.092*j if mairi else -.148+.113*j
                    shell(arm,brass if j==0 and not mairi else coat,[(z,.203,.207,0,0,.049),(z+.063,.207,.217),(z+.151,.129,.16)],8)
            else:
                hand=objs[arm.name+' fist']
                for j in range(4):
                    rod(hand,skin,(-.085+j*.054,-.093,.041),(-.085+j*.054,-.112,-.047),.034,.028,6,'Knuckle')
                remove(arm,{'Shoulder cap','Upper arm muscle'})
                shell(arm,skin,[(-.366,.112,.125),(-.23,.156,.165),(-.145,.144,.158),(-.05,.18,.181),(.072,.141,.136),(.11,.076,.079)],9)
    if mairi:
        for o in c.bound:
            if o[1] == head:
                for v in o[0].data.vertices:
                    if v.co.z<.09:v.co.x*=.9
        for armName in ('Guard shoulder','Weapon shoulder'):
            for o in objs[armName].children:
                if o.name.startswith('Gauntlet'):o.data.materials[0]=coat
    if mairi:
        for d in (-1,1):
            patch(root,wool,-.276,[(.274*d,1.074),(.325*d,1.05),(.388*d,.257),(.264*d,.263)],.07,.02)
        for o in root.children:
            if o.name.startswith('Split coat tail'):o.hide_render=True
    for obj,parent in c.bound:
        obj.parent=parent
        if obj.name.startswith('Draped cloak') and fists:obj.data.materials[0]=objs['Shoulder cloak'].data.materials[0]
        if minister and obj.name.startswith('Fold') and parent==root:obj.data.materials[0]=objs['Long stole'].data.materials[0]
    s['finishedCast']=rig
    s.display.shading.light='STUDIO';s.display.shading.color_type='MATERIAL'
    s.display.shading.show_cavity=True;s.display.shading.cavity_type='WORLD'
    s.display.shading.cavity_ridge_factor=.58;s.display.shading.cavity_valley_factor=.82
    s.display.shading.studio_light='paint.sl' if 'paint.sl' in [l.name for l in b.context.preferences.studio_lights] else s.display.shading.studio_light
    s.display.shading.show_object_outline=False;s.display.render_aa='16'
    b.context.view_layer.update()
def save(rig):
    if group!='travel':layer(rig)
    if group=='zones':return
    b.ops.wm.save_as_mainfile(filepath=str(out/(rig+'.blend')),copy=True)

def render(scene,name,frame,folder=None):
    if name=='OverheadHill':return
    if group=='civilians':
        if not name.endswith('Freed'):return
        c.s=scene;c.bound=[]
        root=next(o for o in scene.objects if o.type=='EMPTY' and not o.parent)
        def surface(obj):return b.data.objects[obj].data.materials[0]
        skin=surface('Face');cloth=surface('Woven skirt');hair=surface('Sandal')
        for o in root.children:
            if o.name.startswith(('Face','Eye','Hair','Linen tunic','Woven skirt','Bare lower leg','Sleeve','Bare forearm')):o.hide_render=True
        shell(root,skin,[(1.703,.115,.119,-.032),(1.825,.192,.174,-.038),(2.025,.201,.185),(2.11,.166,.15)])
        shell(root,cloth,[(.546,.441,.285),(.98,.353,.232),(1.15,.31,.21)],12)
        shell(root,surface('Linen tunic'),[(1.12,.312,.226),(1.5,.355,.248),(1.685,.294,.206)])
        rod(root,skin,(0,0,1.573),(0,-.02,1.815),.103)
        shell(root,hair,[(1.978,.203,.191), (2.115,.214,.19),(2.213,.117,.11)],10)
        for d in (-1,1):
            rod(root,skin,(d*.179,0,.798),(d*.2,0,.171),.129,.093)
            rod(root,surface('Linen tunic'),(d*.311,0,1.622),(d*.413,-.01,1.31),.149,.135)
            rod(root,skin,(d*.408,-.01,1.31),(d*.45,-.168,1.02),.105,.078)
            facet(root,hair,[(d*x,-.203,z) for x,z in [(.034,1.938),(.142,1.96),(.102,1.911),(.051,1.916)]],.07)
            rod(root,hair,(d*.032,-.209,1.966),(d*.134,-.184,1.99),.011)
        facet(root,skin,[(-.016,-.19,1.958),(.016,-.19,1.958),(.037,-.215,1.86),(-.032,-.215,1.86)],.024,'Nose',.033)
        rod(root,hair,(-.06,-.216,1.814),(.06,-.216,1.814),.009)
        for obj,parent in c.bound:obj.parent=parent
        scene['finishedCast']=name
        b.ops.wm.save_as_mainfile(filepath=str(out/(name+'.blend')),copy=True)
    if not (source/(name+'.png')).exists() and not (source.parent/'Story'/(name+'.png')).exists():return
    if not scene.get('finishedCast') and group!='travel':layer(current)
    scene.frame_set(frame)
    if scene.get('finishedCast')=='ProdigalBrawler':
        for piece in scene.objects:
            if piece.name.startswith('Draped cloak'):piece.data.materials[0]=scene.objects['Shoulder cloak'].data.materials[0]
    if scene.get('finishedCast')=='MinisterEquipment':
        for piece in scene.objects:
            if piece.name.startswith('Fold') and piece.parent==scene.objects.get('Fighter root'):piece.data.materials[0]=scene.objects['Long stole'].data.materials[0]
    if group=='zones':
        scopes={
          'ProdigalBrawler':('Knuckle','Closed fist','Folded thumb','Wound linen','Leather cuff','Cuff binding'),
          'MinisterEquipment':('Hinged cover','Leather cover','Page block','Passage','Gilt cover','Embossed cross','Crossbar','Bible spine'),
          'ScholarEquipment':('Staff shaft','Brass ferrule','Leather grip','Scroll pack'),
          'ArchaeologistEquipment':('Braided leather','Whip grip','Belt clasp')}
        keys=scopes.get(scene.get('finishedCast'))
        if not keys or name.startswith(('Board','Team','Prodigal','Aid')) or name.endswith('Portrait'):return
        scene.display.shading.color_type='OBJECT';scene.display.shading.light='FLAT'
        scene.display.shading.show_cavity=False;scene.display.shading.show_shadows=False
        for o in scene.objects:
            if o.type=='MESH':
                o.color=(1,0,0,1) if o.name.startswith(keys) else (0,1,0,1) if o.name.startswith(('Cut stone','Draped cloak','Highland cloak')) else (0,0,0,1)
    scene.render.resolution_x=scene.render.resolution_y=192 if group=='zones' else 384
    scene.render.resolution_percentage=100
    scene.render.filepath=str(work/(name+'.png'))
    b.ops.render.render(write_still=True)
art.render=render;art.save=save
def execute(script,rig,*flags):
    global current
    current=rig
    sys.argv=['blender','--',*flags]
    runpy.run_path(str(base/(script+'.py')),run_name='__main__')
def load(rig):
    global current
    current=rig
    b.ops.wm.open_mainfile(filepath=str(base/(rig+'.blend')),use_scripts=False)
    b.context.scene.frame_set(1)
def standard(rig,prefix,hero=False):
    load(rig);save(rig);s=b.context.scene
    render(s,prefix+('Idle' if hero else ''),1)
    for action,frame,count in [('Walk',51,6),('Fall' if hero else 'Defeat',31,5),('Hit',41,3),('Swing',1,4),('Guard',11,3)]:
        for i in range(count):render(s,f'{prefix}{action}_{i:02}',frame+i)
    if hero:
        art.camera(s,(3.1,-8.8,2.85),(0,0,1.6),2.18)
        render(s,rig+'Portrait',1)
if group=='kick':
    from bpy_extras.object_utils import world_to_camera_view
    b.ops.wm.open_mainfile(filepath=str(out/'ProdigalBrawler.blend'))
    s=b.context.scene
    s.frame_set(16)
    shoes=[o for o in s.objects if o.name.startswith('Field boot')]
    if not shoes:shoes=[o for o in s.objects if o.parent and o.parent.name.startswith('Knee hinge') and o.type=='MESH' and not o.hide_render and min(v.co.z for v in o.data.vertices)<-.51]
    assert len(shoes)==2
    edge=min((world_to_camera_view(s,s.camera,o.matrix_world@v.co) for o in shoes for v in o.data.vertices),key=lambda v:v.x)
    print('Kick contact',tuple(edge))
    assert .125<edge.x<.3 and .39<edge.y<.74
    p=work.parent/'heroes/BrawlerContacts.json'
    data=json.loads(p.read_text())
    for row in data['attacks']:
        if row['clip'].endswith('Kick'):row.update(x=round(edge.x,5),y=round(edge.y,5))
    p.write_text(json.dumps(data,indent=2)+chr(10))
if group in ('bible','bibleZones'):
    if group=='bibleZones':group='zones'
    execute('minister_equipment','MinisterEquipment')
    sys.exit(0)
if group=='heroes':
    execute('prodigal_brawler','ProdigalBrawler')
    execute('prodigal_son','ManOfValour','--ally-only')
    execute('overhead_cover','ManOfValour')
    execute('prodigal_team_slash','ProdigalSon')
    for rig in ['Archaeologist','Minister','Scholar']:
        standard(rig,'Board'+rig,True)
        execute(rig.lower()+'_equipment',rig+'Equipment')
    execute('scholar_equipment','ScholarEquipment','--rebuke')
if group=='zones':
    execute('prodigal_brawler','ProdigalBrawler')
    for role in ['Archaeologist','Minister','Scholar']:
        execute(role.lower()+'_equipment',role+'Equipment')
    execute('scholar_equipment','ScholarEquipment','--rebuke')
if group=='scholar':
    standard('Scholar','BoardScholar',True)
    execute('scholar_equipment','ScholarEquipment')
    execute('scholar_equipment','ScholarEquipment','--rebuke')
if group=='egypt':
    execute('exodus_cast','MosesGuard','--soldiers-only')
    load('Moses');save('Moses')
    render(b.context.scene,'MosesRaised',1);render(b.context.scene,'MosesRest',11)
if group=='runners':
    import wilderness_runners as wr
    for j in range(1,7):
        s=wr.dress_runner(j)
        name='WildRunner'+str(j)
        layer(wr.cast[j-1][0]);save(name)
        render(s,name,1)
        for clip,start,n in [('Walk',51,6),('Hit',41,3),('Defeat',31,5)]:
            for i in range(n):render(s,f'{name}{clip}_{i:02}',start+i)
        render(s,name+'Freed',1)
if group=='strikes':
    # Use the same live pose functions for the strike, bow draw and warning holds.
    import wilderness_runners
    import ast
    script=base/'campaign_attacks.py'
    tree=ast.parse(script.read_text(encoding='utf-8-sig'))
    tree.body=tree.body[:next(i for i,o in enumerate(tree.body) if isinstance(o,ast.Assign) and getattr(o.targets[0],'id','')=='selected')]
    ns={'__file__':str(script)}
    exec(compile(tree,str(script),'exec'),ns)
    ns['HERE']=out
    def runner(index):
        b.ops.wm.open_mainfile(filepath=str(out/f'WildRunner{index}.blend'));return b.context.scene
    ns['dress_runner']=runner
    records=json.loads((source/'CampaignAttackContacts.json').read_text(encoding='utf-8-sig'))
    index={x['clip']:x for x in records['attacks']}
    for prefix,rig,kind in ns['CAST']:
        if rig and not (out/(rig+'.blend')).exists():continue
        sys.argv=['blender']
        record=ns['render_cast'](prefix,rig,kind)
        if record:index[record['clip']]=record
        sys.argv=['blender','--warnings']
        ns['render_cast'](prefix,rig,kind)
    (work/'CampaignAttackContacts.json').write_text(json.dumps(dict(attacks=list(index.values())),indent=2)+'\\n')
if group=='legacy':
    standard('AbrahamDisguise','BoardAbrahamDisguise',True)
    for prefix,rig in [('BoardHewer','Hewer'),('BoardScaffoldWrecker','ScaffoldWrecker'),('BoardRopeCutter','RopeCutter')]:
        load(rig)
        for i in range(6):render(b.context.scene,f'{prefix}Attack_{i:02}',1+i)
    for clip,n in [('Hit',3),('Guard',3),('Swing',4)]:
        for i in range(n):
            pose=('Attack' if clip=='Swing' else clip)
            shutil.copyfile(work.parent/'heroes'/f'LinenWrap{pose}_{i:02}.png',work/f'BoardProdigalSon{clip}_{i:02}.png')
if group=='civilians':
    import character_pilot as pilot
    for chapter in (0,1,2):pilot.release_art(art,chapter==1,chapter==2)
if group=='portraits':
    from mathutils import Vector
    for hero,model in {'FutureWarrior':'Elias','BibleScholar':'ScholarEquipment','Minister':'MinisterEquipment','Archaeologist':'ArchaeologistEquipment','ProdigalSon':'ProdigalBrawler'}.items():
        file=base/'Elias/Elias.blend' if model=='Elias' else out/(model+'.blend')
        b.ops.wm.open_mainfile(filepath=str(file),use_scripts=False)
        s=b.context.scene;s.frame_set(1)
        cam=s.camera;cam.animation_data_clear();cam.constraints.clear()
        target=Vector((0,0,3.55 if model=='Elias' else 1.56))
        cam.location=target+Vector((-3.4,6,1))
        cam.rotation_euler=(target-cam.location).to_track_quat('-Z','Y').to_euler()
        cam.data.ortho_scale=4.5 if model=='Elias' else 2
        cam.data.shift_x=0
        s.render.resolution_x=s.render.resolution_y=512
        s.render.filepath=str(work/('FarShoreHero'+hero+'.png'))
        b.ops.render.render(write_still=True)
if group=='travel':
    import wilderness_pursuit as wp
    wp.root=out
    old_actor=wp.actor
    def upgraded(name,position,scale):
        return old_actor('Warrior' if name=='FallenAngel' else name,position,scale)
    wp.actor=upgraded
    wp.carriers()
    execute('wilderness_captors','Warrior')
if group=='foes':
    import character_pilot as pilot
    for roles in [pilot.ROLES,pilot.NOAH_ROLES,pilot.ABRAHAM_ROLES]:
        for prefix,(rig,*_) in roles.items():
            if rig not in ('Scholar','Minister','Archaeologist'):standard(rig,prefix)
if group=='workers':
    for rig in ['Hewer','ScaffoldWrecker','RopeCutter']:execute('hewer_equipment',rig,rig)
print('DONE',group)

