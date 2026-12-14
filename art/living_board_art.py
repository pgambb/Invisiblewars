"""Render the small illustrated scenery atlas with Inkscape."""
from pathlib import Path
from tempfile import TemporaryDirectory
import subprocess
import shutil
import base64
import re
import random
import math

root = Path(__file__).resolve().parents[1]
output = root / "Invisible Wars/Assets/Content/Resources/PrototypeArt/LivingBoardDetails.png"
cells = []

def path(d, fill, stroke="none", width=2):
    return f'<path d="{d}" fill="{fill}" stroke="{stroke}" stroke-width="{width}" stroke-linecap="round" stroke-linejoin="round"/>'

def oval(x,y,rx,ry,color):
    return f'<ellipse cx="{x}" cy="{y}" rx="{rx}" ry="{ry}" fill="{color}"/>'

def line(d, color, width):
    return path(d,"none",color,width)

ink="#43362e"
for costume, trim, scarf in [("#976647","#dbaf70","#d9c8ac"),("#4f7978","#b5bf96","#6b5046"),("#ac694e","#efbc78","#c99861")]:
    for pose in range(5):  # stand, two strides, mallet raised, seated
        sit=pose==4
        y=13 if sit else 0
        legs=[(27,36),(21,42),(33,24),(27,35),(15,45)][pose]
        s=oval(31,60,19 if sit else 13,2.5,"#625242")
        for x,heel in zip([27,34],legs):
            s+=line(f"M{x} 43 L{heel} 57 l5 1",ink,5)
        s+=f'<g transform="translate(0 {y})">'
        s+=path("M26 20 L37 21 Q41 29 43 47 L20 48 Q23 34 23 25 Z" if not sit else "M26 20 L37 21 L41 32 Q47 34 49 44 L14 44 Q15 36 23 32Z",costume,ink)
        s+=line("M24 32 Q31 35 39 32",trim,2)
        s+=oval(31,15,7,8,"#bc8964")+path("M23 16 Q20 3 30 4 Q40 3 39 13 L29 11 L26 24 L21 23 Z",scarf,ink,1.6)
        if scarf=="#d9c8ac": s+=path("M29 17 Q32 21 38 16 Q39 24 32 26Z","#c8bcab")
        if pose==3:
            s+=line("M37 25 L43 28 L46 16","#be8a66",4)+line("M43 22 L49 8","#715338",3)+line("M45 7 L53 10",ink,5)
        elif sit: s+=line("M35 23 L40 29 L47 27","#c09168",4)
        else: s+=line("M37 24 l4 10 l-4 3","#c09168",4)
        cells.append(s+"</g>")
cells.append(path("M7 31 L48 28 L58 34 L55 59 L11 58Z","#b78a57",ink)+path("M40 30 L57 33 L55 59 L39 56Z","#986c45")+path("M3 31 L16 12 L45 6 L62 29 L45 35Z","#ba955a",ink)+line("M9 28 L20 14 M17 29 L28 13 M27 30 L37 12 M38 31 L44 13","#d6b579",2)+path("M20 58 L20 39 Q25 32 31 38 L32 58Z","#493b32"))
cells.append(path("M2 32 L57 25 L62 29 L61 35 L6 42Z","#855432",ink,1.6)+path("M3 32 L57 25 L62 29 L7 36Z","#d3a367")+line("M11 38 L54 32","#a47346",1))
cells.append(oval(30,38,22,9,"#825334")+oval(30,35,20,8,"#d9a65e")+line("M22 32 l3 4 M32 30 l4 5","#f3d295",2))
cells.append(path("M12 60 L14 10 L19 8 L17 60Z M46 60 L46 12 L51 10 L52 60Z","#8b6944",ink,1.5)+path("M9 12 L52 6 L55 11 L10 18Z","#c29562",ink,1.4)+line("M21 14 V44 M44 12 V42","#b29568",1.8))
cells.append(oval(32,32,17,21,"#de9d48")+oval(32,33,8,14,"#ffe59a"))
while len(cells)%8: cells.append("")
cells.append(path("M7 12 Q6 7 12 7 H51 Q57 7 57 14 V33 Q57 39 49 39 H27 L15 47 L17 39 H13 Q7 39 7 32Z","#f4e3bd",ink,2.5)+ "".join(oval(x,23,2.6,2.6,"#796346") for x in (22,32,42)))
# Foliage with a dark core and warm tips; the lookout is drawn behind it.
rng=random.Random(194)
bush=oval(31,55,26,3,"#756649")+line("M28 55 L33 36 M30 51 L13 36 M31 48 L50 30","#71563a",2)
for x,y,r in [(12,44,9),(21,39,11),(32,29,10),(45,34,10),(52,44,9),(28,45,12),(39,43,12)]:
    bush+=oval(x,y,r,r*.84,"#48482b")
    for n in range(85):
        angle=rng.uniform(0,2*math.pi)
        radius=r*math.sqrt(rng.random())
        dx,dy=math.cos(angle)*radius,math.sin(angle)*radius*.89
        colors=["#4f542e","#696d35","#747a40","#93904a"] if dy<1 else ["#45482b","#565932","#646639"]
        bush+=oval(round(x+dx,2),round(y+dy,2),round(rng.uniform(.65,1.8),2),round(rng.uniform(.6,1.3),2),rng.choice(colors))
cells.append(bush)
cells.append(path("M12 29 Q19 26 26 32 Q18 38 12 29Z M37 32 Q45 25 52 29 Q46 37 37 32Z","#f1cd79",ink,2)+oval(21,32,1.3,2,ink)+oval(43,32,1.3,2,ink))
cells.append(line("M50 60 L52 10","#8d744d",2.8)+path("M49 12 L53 1 L55 13Z","#b8b7a3",ink,1)+path("M20 61 L22 33 Q30 26 38 33 L45 60Z","#64574e",ink)+oval(31,22,7,9,"#a17554")+path("M22 23 Q19 8 33 10 Q42 11 40 21 L30 18 L25 25Z","#726d64",ink)+path("M15 36 Q25 31 33 37 L30 48 L23 54 Q16 50 15 36Z","#82715b","#c6b18d",2)+line("M37 34 L44 40 L50 30","#ad8568",4))
for step in range(2):
    sheep=oval(31,58,23,3,"#756847")
    for hip,foot in [(17,13 if step else 20),(22,26 if step else 19),(38,34 if step else 41),(43,46 if step else 40)]:
        sheep+=line(f"M{hip} 40 L{foot} 56 l3 1",ink,3)
    sheep+=path("M6 38 Q4 26 12 24 Q14 16 23 20 Q28 12 35 19 Q45 15 48 24 Q56 28 48 42 Q40 49 18 46 Q8 45 6 38Z","#d0bd91",ink,1.8)
    sheep+=path("M9 31 Q11 23 17 26 Q20 17 25 23 Q29 17 36 21 Q42 19 43 25 Q32 28 27 26 Q20 31 15 29Z","#ecdcba")
    sheep+=path("M43 23 Q49 19 53 24 L58 33 Q57 38 53 37 L46 32Z","#6e5742",ink,1.4)+path("M46 24 L39 28 L40 31 L48 28Z","#9a8260",ink,1.2)+oval(52,27,1.2,1.3,"#322d28")
    cells.append(sheep)
for wing in (0,1):
    cells.append(path("M4 24 Q17 16 28 29 L32 27 L37 28 Q48 16 61 18 Q51 22 42 34 L35 36 L33 42 L29 38 L23 36 Q13 26 4 24Z" if wing==0 else "M5 35 Q15 25 27 29 L32 27 L37 29 Q49 22 60 27 L43 34 L35 36 L32 41 L28 36 L23 35Z","#443d38"))
cells.append(path("M20 58 L20 39 Q25 32 31 38 L32 58Z","#765535",ink,1)+line("M23 38 V56 M27 37 V56","#9d7852",1))
cells.append(line("M32 61 L32 3","#c7a474",2.8))
def render():
    rows=(len(cells)+7)//8
    svg=f'<svg xmlns="http://www.w3.org/2000/svg" width="1024" height="{rows*128}" viewBox="0 0 512 {rows*64}">'
    svg+="".join(f'<g transform="translate({i%8*64} {i//8*64})">{cell}</g>' for i,cell in enumerate(cells))+"</svg>"
    with TemporaryDirectory() as folder:
        src=Path(folder)/"scenery.svg"
        src.write_text(svg,encoding="utf8")
        exe=shutil.which("inkscape") or r"C:/Program Files/Inkscape/bin/inkscape.exe"
        try:
            subprocess.run([exe,str(src),"--export-filename="+str(output)],check=True)
        except (OSError, subprocess.CalledProcessError):
            page=Path(folder)/"render.html"
            uri="data:image/svg+xml;base64,"+base64.b64encode(svg.encode()).decode()
            page.write_text(f"""<canvas width="1024" height="{rows*128}"></canvas><img onload="let c=document.querySelector('canvas');c.getContext('2d').drawImage(this,0,0);document.body.textContent=c.toDataURL()" src="{uri}">""")
            edge=r"C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe"
            html=subprocess.check_output([edge,"--headless","--disable-gpu","--no-first-run","--user-data-dir="+folder+"/profile","--dump-dom",page.as_uri()],stderr=subprocess.DEVNULL).decode()
            output.write_bytes(base64.b64decode(re.search(r"<body>data:image/png;base64,([^<]+)",html)[1]))
if __name__=="__main__":
    render()
