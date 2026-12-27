"""Build only the isolated Pass 4 lab, reusing the release snapshot and Pass 3 fixtures."""
from pathlib import Path
here=Path(__file__).resolve().parent
setup=(here.parent/'Pass3/prepare.py').read_text(encoding='utf8').replace('psalmist-pass3','psalmist-pass4')
exec(compile(setup,'Pass3/prepare.py','exec'))
s=(out/'Sim.cs').read_text(encoding='utf8')
def part(a,b,cs):
    section(a,b,(here/cs).read_text(encoding='utf8')+'\n')
part('    internal int crossed','    void RecoverLife','Effects.cs')
# Preserve the copied Hit hook for actual post-mitigation hostile HP loss.
edit('z.song=a;z.remain=3;',"""if(a!='S'||z.song!='S'||z.remain==0)energy=0;
                z.song=a;z.remain=3;""")
edit('z.remain--;','if(--z.remain==0)energy=0;')
edit("z.shield=(Performing&&z.song=='S'?(z.notes>=3?3:2):0)+(z.notes>=4?1:0);",
     """refugePool=Performing&&z.song=='S'?(z.notes>=3?3:2):0;
                z.shield=refugePool+(z.notes>=4?1:0);""")
edit('int[] chance=profile switch{0=>','int[] chance=profile switch{3=>new[]{0,100,100,100,100},0=>')
edit('if(asked)Initiative.RecordAnswer(ok,false,.5,1);',"""int oldNotes=z?.notes??0;
            bool expireBarrier=def&&z!=null&&z.barrier>0;
            emergencyAttempt=false;
            if(asked&&z!=null)ok=ChooseAnswer(ok,def);
            if(asked)Initiative.RecordAnswer(ok,false,.5,1);""")
edit('Notes(ok,v);','''Notes(ok,v);
                    if(!ok&&oldNotes==5&&z.notes<5)Praise();
                    if(z.notes<0||z.notes>5||energy<0||energy>4)throw new Exception("state");''')
edit("if(z.cast=='R'&&Level>=3&&before>primary.HP&&z.echo.Next(100)<30){","""int actual=before-primary.HP;
                            if(z.cast=='R')Reprisal(primary,actual);
                            if(z.cast=='R'&&Level>=3&&actual>0&&z.echo.Next(100)<30){""")
edit('(before-primary.HP)/2,"echo"','actual/2,"echo"')
edit('if(!emergency||z.nextBand!=Round+4)z.barrier=0;','if(expireBarrier)z.barrier=0;')
edit('levels=Enumerable.Range(1,15)','levels=Enumerable.Range(4,12)')
s=s[:s.index('    record Setting(')]+(here/'Trials.cs').read_text(encoding='utf8')
(out/'Sim.cs').write_text(s,encoding='utf8')
