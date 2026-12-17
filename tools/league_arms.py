"""Create class equipment using the same FBX grip as Pulse."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parent))
import forge_combat as forge
from forge_combat import Vector,grip,shell,ring,ball,badge,export,sun,glow,ink,pink,grape,violet,mint,gold
forge.source=forge.root/'design/League'
def segment(a,b,r,c):
    span=Vector(b)-Vector(a)
    shell(a,[(0,r*.73),(.15*span.length,r),(.85*span.length,r),(span.length,r*.73)],c,span,n=10)

def starbow():
    grip()
    for s in (-1,1):
        a=(0,.04*s,.035)
        for i,(h,z,w) in enumerate([(.14,.105,.052),(.24,.122,.035),(.35,.085,.028),(.452,-.005,.041),(.504,.021,.014)]):
            b=(0,h*s,z)
            segment(a,b,w,[violet,pink,grape,pink,gold][i])
            segment((.031,a[1],a[2]),(.031,b[1],b[2]),.008,glow)
            a=b
        segment(a,(0,0,-.166),.0035,mint)
        badge((.05,.158*s,.097),.057,(1,0,0))
    segment((0,0,-.2),(0,0,.27),.012,mint)
    shell((0,0,.21),[(0,.052),(.117,.001)],glow,n=6)
    for s in (-1,1):
        for j in (0,1):
            segment((0,s*.234,.12),(0,s*(.302+j*.047),.212-j*.047),.014,pink if j else gold)
        badge((-.051,s*.158,.097),.051,(-1,0,0))
    export('Starbow')

if '--nyx' not in sys.argv and '--lyra' not in sys.argv:starbow()

def sniper():
    grip()
    red='D4193F'
    dark='232037'
    for z,r,d,c in [(-.13,.065,.2,dark),(-.21,.086,.06,red),(.055,.085,.24,dark),
                    (.16,.072,.12,red),(.36,.042,.38,ink),(.44,.047,.027,glow),
                    (.56,.062,.17,red),(.65,.054,.037,dark),(.68,.034,.017,glow)]:
        ring((0,.082,z),r,d,c)
    for s in (-1,1):
        segment((.063*s,.1,.07),(.07*s,.075,.48),.012,red)
        badge((.09*s,.08,.122),.06,(s,0,0))
    for z,c,d,r in [(0,dark,.245,.047),(-.121,red,.032,.055),(.14,red,.071,.064),(.18,glow,.013,.048)]:
        ring((0,.196,z),r,d,c)
    for s in (-1,1):
        segment((s*.049,.087,-.087),(s*.049,.052,-.28),.03,dark)
        segment((s*.049,.052,-.28),(s*.049,.139,-.284),.034,red)
        for i in range(3):
            segment((s*.06,.147,.17+i*.038),(s*.06,.122,.193+i*.038),.011,red)
    export('Night')
    grip()
    ring((0,.095,.07),.055,.264,dark)
    ring((0,.095,.192),.059,.084,red)
    ring((0,.095,.24),.039,.014,glow)
    for s in (-1,1):badge((.055*s,.09,.069),.046,(s,0,0))
    segment((0,.164,-.014),(0,.17,.127),.012,glow)
    export('Sidearm')

if '--nyx' in sys.argv:sniper()

def halo():
    from math import sin,cos,tau
    def p(i,r):return (r*sin(i*tau/24),.153+.035*cos(i*tau/24),r*cos(i*tau/24))
    for j in range(24):
        for radius,col,thick in [(.238,gold,.019),(.201,mint,.007)]:
            segment(p(j,radius),p(j+1,radius),thick,col)
    for j in range(0,24,8):
        a=p(j,.238)
        ball(a,(.051,.051,.051),mint)
        ring(a,.055,.02,gold,(0,1,0))
    ball((0,.164,0),(.048,.069,.048),glow)
    badge((0,.224,0),.073,(0,0,1))
    for j in (0,8,16):
        segment(p(j-2,.215),p(j,.301),.012,gold)
        segment(p(j,.301),p(j+2,.215),.012,gold)
    export('Halo')
if '--lyra' in sys.argv:halo()
