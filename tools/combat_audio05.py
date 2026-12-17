"""Transient sound design for confirmed events. Generate PCM without sample dependencies."""
from pathlib import Path
import wave, math, struct, random
root=Path(__file__).resolve().parents[1]/'UnityProject/Assets/_Project/Resources/Arcade'
rng=random.Random(534)
def make(key,length,notes,slide,rough):
    rate=32000
    with wave.open(str(root/(key+'.wav')),'wb') as f:
        f.setparams((1,2,rate,0,'NONE','NONE'))
        buf=bytearray()
        for n in range(round(length*rate)):
            t=n/rate
            v=rough*(rng.random()-.5)*math.exp(-41*t)
            for hz,offset,decay in notes:
                d=t-offset
                if d<0:continue
                env=min(1,d*320)*math.exp(-decay*d)*min(1,(length-t)*55)
                v+=env*math.sin(math.tau*hz*(d+.5*slide*d*d))
            buf.extend(struct.pack('<h',round(24600*math.tanh(v*.8))))
        f.writeframes(buf)
make('HealPing',.27,[(880,0,18),(1320,.055,21)],.45,.05)
make('LinkLost',.39,[(540,0,12),(380,.11,14)],-1.52,.19)
make('ShieldCrack',.36,[(130,0,22),(1920,.01,19),(2600,.055,27),(3100,.094,32)],-.68,1.7)
make('Gauntlet',.22,[(125,0,19),(71,.014,21),(540,.009,74)],-2,2.0)
make('ScopeBell',.34,[(370,0,16),(740,.055,13),(1480,.084,17)],.55,.15)
make('ReturnVeil',.31,[(260,0,14),(190,.043,19),(720,0,21)],-1.42,.5)
