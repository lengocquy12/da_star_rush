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
    export('Starbow')

if '--nyx' not in sys.argv and '--lyra' not in sys.argv:starbow()
