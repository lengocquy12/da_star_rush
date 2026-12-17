"""Create short nonverbal synthetic voices and class cues. No external samples."""
from pathlib import Path
import math, wave, struct
dest=Path(__file__).resolve().parents[1]/'UnityProject/Assets/_Project/Resources/Arcade'
rate=32000
def write(name,fn,seconds):
    pcm=bytearray()
    for i in range(int(seconds*rate)):
        t=i/rate
        level=math.sin(math.pi*t/seconds)**.44*min(1,t*90,90*(seconds-t))
        pcm.extend(struct.pack('<h',int(27300*level*math.tanh(fn(t)))))
    with wave.open(str(dest/(name+'.wav')),'wb') as f:
        f.setparams((1,2,rate,0,'NONE','NONE'));f.writeframes(pcm)
sin=math.sin
pi=math.pi
for j,key in enumerate(('Nova','Pixie','Bolt','NYX','Lyra')):
    for girl in (False,True):
        hz=(206,276,148,179,240)[j]*(1.34 if girl else 1)
        def chirp(t):
            a=2*pi*hz*(t+.019*sin(10*t)+.038*t*t)
            return (.43*sin(a)+.21*sin(2*a)+.34*sin(3*a)+.12*sin(5*a))*(.7+.27*sin(24*t))
        write('Voice'+key+('F' if girl else 'M'),chirp,.34+j*.017)
    for idx,slot in enumerate(('Basic','Q','E','F')):
        hz=(345,523,118,218,440)[j]*(1,.8,1.24,1.032)[idx]
        def phrase(t):
            a=2*pi*hz*(t+.033*sin(11*t)*(1 if j%2 else -1))
            y=sin(a)*.69+sin(1.5*a)*.32+sin(2.01*a)*.11
            if idx>0:y+=.25*sin(a*2.5)*sin(24*t)+.11*sin(a*3)
            if idx==3:y+=.29*sin(a*1.26)+.18*sin(a*4)
            return y*math.exp(-t*(10,4,3,2)[idx])
        write(key+slot,phrase,(.24,.48,.56,1)[idx])
