"""Render synchronized two-fighter performances and passing wilderness travelers."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
from wilderness_pursuit import *

def captors():
    s=begin(5.8,(0,0,1.35))
    fighters=[actor("FallenAngel",(0,0,0),v) for v in (1,.80)]
    for j,(pivot,parts) in enumerate(fighters):
        for o in parts:
            if "feather" in o.name.lower() or "wing" in o.name.lower():o.hide_render=True
        weapon=next(o for o in parts if "weapon shoulder" in o.name.lower() and o.type=="EMPTY")
        haft=mat("Spear haft",(.39,.17,.06));steel=mat("Bright spearhead",(.76,.83,.85))
        if j:
            rod("Long spear",(.07,-.24,-.23),(.07,-.24,-1.68),.045,haft,weapon)
            ball("Leaf shaped spearhead",(.07,-.24,-1.87),(.085,.045,.27),steel,weapon)
            art.box("Crimson shoulder cloth",(0,-.27,1.61),(.64,.08,.24),mat("Red ochre",(.69,.12,.06)),.07,pivot)
        if j==0:
            shoulder=next(o for o in parts if "guard shoulder" in o.name.lower() and o.type=="EMPTY")
            shield=mat("Hammered bronze",(.62,.29,.065))
            ball("Guard buckler",(.02,-.20,-.54),(.40,.10,.51),shield,shoulder)
    for clip,count in [("Idle",1),("Attack",12),("Guard",8),("Hit",3),("Defeat",5)]:
        for i in range(count):
            t=i/max(1,count-1)
            for j,(pivot,parts) in enumerate(fighters):
                # Offset the two attacks so the first fighter recovers as the second reaches contact.
                u=max(0,min(1,(t-(.29 if j else 0))/.70))
                lunge=math.sin(math.pi*u)**2 if clip=="Attack" else 0
                guard=math.sin(math.pi*t/2) if clip=="Guard" else 0
                hit=math.sin(math.pi*(i+1)/4) if clip=="Hit" else 0
                fall=t if clip=="Defeat" else 0
                pivot.location=((-.63 if j==0 else .68)-lunge*(.60 if j==0 else 2.18)-guard*(.88 if j else -.09)+hit*.18,
                                (.28 if j else -.33)-(.95*lunge if j else 0)+guard*(.23 if j else -.25),
                                lunge*(.32 if j else -.12)-guard*(.08 if not j else .01))
                pivot.rotation_euler=(0,math.radians(-28*lunge-12*guard+12*hit+79*fall),math.radians(-25+35*math.sin(2*math.pi*u) if clip=="Attack" else -25))
                gait(parts,u*math.tau if clip=="Attack" else 0,36)
                for k,o in enumerate(sorted([o for o in parts if "shoulder" in o.name.lower() and o.type=="EMPTY"],key=lambda a:a.name)):
                    swing=(-90*math.sin(2*math.pi*u)+32*lunge)*(1 if k==0 else -.72)
                    o.rotation_euler=(math.radians(-18+swing-guard*(81 if k==0 else 58)+hit*18),math.radians((22+124*lunge-23*math.sin(u*math.tau) if k==1 else -16+guard*76)),math.radians((1 if k else -1)*(15+28*lunge)))
            render(s,"WildCaptors" if clip=="Idle" else "WildCaptors"+clip+"_"+str(i).zfill(2))

def travelers():
    for n in range(3):
        s=begin(4.7,(0,0,1.15))
        p,parts=actor(["FalseGuide","CampInfiltrator","Moses"][n],(-.68,0,0),.83)
        for o in parts:
            if any(w in o.name.lower() for w in ("blade","weapon","sword","knife")):o.hide_render=True
        if n==0:
            child,child_parts=actor("FalseGuide",(-.05,-.36,0),.45)
            for o in child_parts:
                if any(w in o.name.lower() for w in ("staff","weapon","sword","blade")):o.hide_render=True
        if n==1:
            p2,parts2=actor("FalseGuide",(.64,.16,0),.76)
            for carrier in (p,p2):ball("Water jar",(.32,-.09,1.28),(.33,.25,.42),mat("Clay ochre",(.67,.30,.11)),carrier)
        else:
            fur=mat("Fleece" if n else "Donkey hide",(.86,.82,.66) if n else (.47,.40,.33))
            for x in ([.64,1.34] if n else [.77]):
                ball("Body",(x,0,.64),(.48,.27,.32),fur)
                ball("Head",(x-.37,-.04,.91),(.19,.17,.22),fur)
                for side in (-.10,.10):ball("Ear",(x-.34,side,1.12),(.055,.053,.14 if not n else .065),fur)
                for dx in (-.25,.24):
                    for y in (-.14,.14):rod("Leg",(x+dx,y,.56),(x+dx+.04,y,.15),.059,fur)
                if not n:art.box("Packed blanket",(x,0,.91),(.49,.62,.26),mat("Woven umber",(.51,.22,.07)))
        for i in range(6):
            gait(parts,i*math.tau/6)
            if n==0:gait(child_parts,i*math.tau/6+.8)
            if n==1:gait(parts2,i*math.tau/6+1)
            render(s,"WildTravel"+str(n)+"_"+str(i).zfill(2))
def rocks():
    s=begin(3.5,(0,0,.55))
    stone=mat("Sandstone",(.52,.37,.23))
    for x,y,z,scale in [(-.70,.08,.41,(.55,.48,.47)),(.14,.21,.58,(.81,.54,.62)),(.78,-.14,.32,(.47,.38,.37))]:
        ball("Trail boulder",(x,y,z),scale,stone)
    render(s,"WildGateStones")
    p,parts=actor("Moses",(0,.08,.72),.67)
    render(s,"WildMosesLedge")
captors()
travelers()
rocks()
