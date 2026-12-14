"""Render transparent combat flipbooks. Run with Python and Pillow."""
from math import cos, pi, sin
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "Invisible Wars/Assets/Content/Resources/AbilityEffects"
SIZE, FRAMES, COLS = 192, 30, 6
GOLD, IVORY = "#ffc65a", "#fff6cf"
BLUE, TEAL, VIOLET = "#7fbfff", "#69f1d8", "#b28aff"
SKILLS = ("Riposte", "DrivingStrike", "CrossReference", "ScanWeakness", "FaultLine",
          "ImprovisedWeapon", "Deliverance", "Offering", "ExposeWeakness", "Discernment",
          "GuidedSurvey", "HealingPrayer", "RebukeDarkness", "Dodge", "BackpackSacrifice",
          "Resurrection")


def frame(skill, t):
    ink = Image.new("RGBA", (SIZE, SIZE))
    d = ImageDraw.Draw(ink)

    def polar(r, a, x=96, y=96):
        return x + cos(a)*r, y + sin(a)*r

    def star(x, y, r, color):
        d.polygon([(x,y-r),(x+r*.23,y-r*.22),(x+r*.76,y),(x+r*.22,y+r*.17),
                   (x,y+r),(x-r*.22,y+r*.17),(x-r*.76,y),(x-r*.22,y-r*.22)], fill=color)

    def ellipse(x, y, rx, ry, color, width=2):
        d.ellipse((x-rx,y-ry,x+rx,y+ry), outline=color, width=width)

    def ring(r, color, segments=8):
        for i in range(segments):
            a = i*2*pi/segments+t*.65
            d.line([polar(r,a+.49*j/8*2*pi/segments) for j in range(9)], fill=color,width=2)

    if skill == "Resurrection":
        rise = min(1, t/.64)
        # Light gathers at the ground, ascends, then unfolds into mirrored feather fans.
        ellipse(96,154,10+65*rise,3+11*rise,GOLD,3)
        for i in range(9):
            x = 96+(i-4)*5
            height = (128-abs(i-4)*18)*sin(pi*min(1,t/.90))
            d.line((x,148,x,148-height), fill=IVORY if i%3==0 else GOLD,width=2)
        spread = min(1,max(0,(t-.17)/.43))
        for side in (-1,1):
            for j in range(8):
                root = (96+side*(7+j*1.4),120+j*1.8)
                tip = (96+side*(32+j*6.9)*spread,100-(7-j)*8*spread-j*3)
                d.polygon([root,(tip[0]-side*7,tip[1]+21),tip,
                           (tip[0]-side*1.8,tip[1]+18)],fill=IVORY if j%2 else GOLD)
        if t>.30:
            flare = min(1,(t-.30)/.25)
            star(96,68,18*flare,IVORY)
            ellipse(96,52,21*flare,5*flare,GOLD)
        for i in range(22):
            a = 2*pi*i/22
            x,y = polar((12+69*t)*(1 if i%3 else .72),a,96,95)
            star(x,y,1+3*sin(pi*t)**2,IVORY if i%2 else GOLD)
    elif skill in ("ScanWeakness","ExposeWeakness","GuidedSurvey"):
        r = 58-31*t
        hue = {"ScanWeakness":"#ff766a","ExposeWeakness":GOLD,"GuidedSurvey":TEAL}[skill]
        ring(r,hue,4)
        for i in range(4):
            a=i*pi/2
            d.line([polar(r-7,a),polar(r+10,a)],fill=IVORY,width=2)
        if skill=="ExposeWeakness":
            d.line([(104,68),(94,90),(101,91),(88,121)],fill=GOLD,width=4)
        elif skill=="GuidedSurvey":
            d.polygon([(96,76),(102,96),(96,116),(90,96)],outline=IVORY,width=2)
        else:
            y=75+42*t
            d.line((75,y,117,y),fill=hue,width=2)
    elif skill in ("Riposte","DrivingStrike","ImprovisedWeapon","Dodge"):
        hue = {"Riposte":BLUE,"DrivingStrike":GOLD,"ImprovisedWeapon":"#ffa168","Dodge":TEAL}[skill]
        for j in range(3):
            x=39+85*t+j*7
            if skill=="ImprovisedWeapon":
                y=129-58*sin(pi*t)
                d.line([(x-23,y+7),(x,y)],fill=hue,width=2)
                d.polygon([(x-5,y),(x-1,y-6),(x+6,y-3),(x+4,y+4)],fill=IVORY)
            elif skill=="DrivingStrike":
                d.polygon([(x-40,105+j*5),(x+12,85+j*5),(x-16,102+j*5)],fill=hue)
            else:
                y=52+j*9
                d.arc((x-45,y,x+28,y+78),45,174,fill=hue,width=3 if j==1 else 2)
                if skill=="Riposte": d.line((x-27,119,x+26,74), fill=IVORY,width=2)
    elif skill in ("CrossReference","Discernment","BackpackSacrifice"):
        hue = VIOLET if skill=="Discernment" else GOLD
        y=99-12*t
        if skill=="BackpackSacrifice":
            size=16*(1-t)
            d.rounded_rectangle((96-size,y-size,96+size,y+size),radius=3,outline=hue,width=2)
            ring(20+42*t,TEAL)
        else:
            for side in (-1,1):
                d.polygon([(96,y-8),(96+side*21,y-14),(96+side*21,y+9),(96,y+15)],outline=hue,width=2)
                for row in range(3):
                    d.line((96+side*4,y-4+row*4,96+side*16,y-8+row*4),fill=IVORY)
        for i in range(7):
            x,y2=polar(25+26*t,i*2*pi/7)
            star(x,y2,3,hue)
    elif skill=="FaultLine":
        for side in (-1,1):
            path=[(96,111)]
            for j in range(1,1+int(8*t)):
                path.append((96+side*j*8,112-j*2+(-1)**j*5))
                d.line([path[-1],(path[-1][0]+side*3,path[-1][1]-9)],fill=GOLD,width=2)
            if len(path)>1: d.line(path,fill=IVORY,width=3)
    elif skill in ("Deliverance","RebukeDarkness"):
        for j in (-1,0,1):
            x=96+j*20
            d.line([(x+12,38+9*abs(j)),(x-5,82),(x+8,78),(x-9,126)],fill=IVORY if j==0 else VIOLET,width=3)
        ring(18+44*t,GOLD if skill=="Deliverance" else VIOLET)
    else:
        hue=TEAL if skill=="HealingPrayer" else GOLD
        for i in range(9):
            a=i*2*pi/9
            x,y=polar(22+15*sin(t*pi),a+t*.7,96,116-42*t)
            star(x,y,3+i%3,hue)
        if skill=="HealingPrayer":
            d.line((96,76,96,108),fill=IVORY,width=4)
            d.line((85,87,107,87),fill=IVORY,width=4)
        else:
            ellipse(96,121-48*t,13,5,GOLD)
            star(96,103-48*t,10,IVORY)
    glow = ink.filter(ImageFilter.GaussianBlur(3))
    glow.alpha_composite(ink)
    alpha = min(1,t*9,(1-t)*6)
    glow.putalpha(glow.getchannel("A").point(lambda a:round(a*max(0,alpha))))
    return glow


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for skill in SKILLS:
        sheet=Image.new("RGBA",(COLS*SIZE,FRAMES//COLS*SIZE))
        for i in range(FRAMES):
            sheet.paste(frame(skill,i/(FRAMES-1)),(i%COLS*SIZE,i//COLS*SIZE))
        sheet.save(OUT/(skill+".png"))

