"""Original Star Rush score and sound design. Rebuild with Python, numpy and scipy."""
from pathlib import Path
import numpy as np
from scipy.signal import butter, sosfilt
from scipy.io.wavfile import write

RATE=32000
OUT=Path(__file__).resolve().parents[1]/'UnityProject/Assets/_Project/Resources/Arcade'
OUT.mkdir(parents=True,exist_ok=True)
rng=np.random.default_rng(503)
tau=2*np.pi

def clock(sec):
    return np.arange(round(RATE*sec))/RATE

def band(t,lo,hi):
    n=sosfilt(butter(2,(lo,hi),fs=RATE,btype='band',output='sos'),rng.normal(size=len(t)))
    return n/(n.std()+1e-6)

def synth(t,f,tail,attack=.004,bend=0,timbre=.2):
    x=tau*(f*t+bend*(1-np.exp(-8*t))/8)
    return (np.sin(x)+timbre*np.sin(2.007*x)+.07*np.sin(3*x))*(1-np.exp(-t/attack))*np.exp(-t/tail)

def save(name,x,peak=.8):
    fade=min(len(x)//4,320)
    x[:fade].T[:]*=np.linspace(0,1,fade)
    x[-fade:].T[:]*=np.linspace(1,0,fade)
    x=x/max(1e-6,abs(x).max())
    write(OUT/(name+'.wav'),RATE,np.int16(np.tanh(x*1.22)*peak*36000))
    print(name,round(len(x)/RATE,2))

def effect(name,tones,whoosh=0,span=.55,gap=.055,bend=0,decay=.12,low=500):
    t=clock(span)
    env=np.sin(t*np.pi/span)**2
    x=band(t,low,low*3.1)*env*whoosh
    for i,f in enumerate(tones):
        n=round(i*gap*RATE)
        x[n:]+=synth(t[:len(t)-n],f,decay,bend=bend,timbre=.32)/(1+i*.12)
    echo=round(RATE*.099)
    if span>.32:x[echo:]+=.2*x[:-echo]
    save(name,x)

effect('Rush',[330,494,659,988,1318],.34,.85,bend=-136,decay=.19,low=1250)
effect('RushOut',[988,740,659],.12,.57,.06,-10,.11)
effect('Barrier',[147,294,440,587,880],.12,1,.046,190,.28,160)
effect('Shatter',[1174,880,659,587,294],.22,.77,.041,34,.14,1900)
effect('Absorb',[140,293,588],.23,.48,.022,320,.123,230)
effect('Dodge',[128,245],.82,.36,.012,390,.047,560)
effect('Pad',[165,330,494,784,988,1568],.17,.85,.06,-135,.19,990)
effect('Jump',[280,520],.24,.32,.048,-164,.092)
effect('Land',[84,128],.42,.23,.009,43,.055,185)
effect('Step',[138],.28,.115,.01,105,.028,430)
effect('Stride',[107,194],.35,.147,.026,102,.039,530)
effect('Ready',[784,1175],0,.38,.082,0,.065)
effect('Reject',[247,196],0,.16,.052,0,.029)
effect('Click',[932,1397],0,.125,.018,-59,.028)
effect('Star',[988,1319,1976],.04,.52,.048,-10,.1)
effect('Gate',[494,659,988],.09,.45,.062,-90,.12)
effect('Finish',[587,740,880,1108,1175,1760],.06,1.2,.092,0,.26)
effect('Wave',[196,147],.27,.38,.048,96,.081,290)

t=clock(12)
save('Wind',band(t,90,510)*(.6+.25*np.cos(t*tau/6))+.16*band(t,750,2300))
park=.024*band(t,550,3900)
for at,f in [(1.1,1830),(1.29,2110),(3.7,2600),(7.12,1890),(7.35,1600),(8.8,2330),(11.3,2200)]:
    k=round(at*RATE)
    a=clock(.21)
    park[k:k+len(a)]+=.42*np.sin(tau*(a*f+1340*a*a-1130*a**3))*np.sin(np.pi*a/.21)**3
save('Park',park)
save('Motor',.25*band(t,85,170)+np.sin(tau*t*81+.3*np.sin(6*t))*(.62+.16*np.sin(tau*t*1.5))+.25*np.sin(tau*t*243))
save('Air',band(t,600,2900)*(.8+.2*np.sin(t*np.pi*5)))

def score(name,bpm,roots,melody,busy):
    # Sixteen bars, bass pickups, glass lead, offbeat stabs and a syncopated drum kit.
    beat=60/bpm
    x=np.zeros((round(beat*64*RATE),2))
    def add(at,y,pan=0):
        k=round(at*beat*RATE)%len(x)
        a=y[:,None]*np.sqrt([1-pan,1+pan])
        n=min(len(x)-k,len(y))
        x[k:k+n]+=a[:n]
        if n<len(y):x[:len(y)-n]+=a[n:]
    def note(at,key,length,vol,pan=0,kind='lead'):
        t=clock(length*beat)
        hz=440*2**((key-69)/12)
        if kind=='lead':
            y=synth(t,hz,.255,.006,7,.24)+.18*synth(t,hz*2,.115,.003,0,.35)
        elif kind=='pad':
            y=(synth(t,hz,.59,.029,0,.25)+synth(t,hz*1.006,.52,.023,0,.15))*.55
        else:y=synth(t,hz,.212,.004,24,.32)
        y*=np.minimum(1,(t[-1]-t)/.036)*vol
        add(at,y,pan)
        if kind=='lead':add(at+.75,y*.17,-pan-.14)
    for bar in range(16):
        root,third=roots[bar%8]
        chord=[root+12,root+third+12,root+19,root+22 if third==3 else root+23]
        start=bar*4
        for i,k in enumerate(chord):
            for pos in ([.5,1.75,2.5,3.5] if busy else [0,2.5]):
                note(start+pos,k,.52 if busy else 1.6,.085,(i%2-.5)*.94,'pad')
        for j in ([0,.75,1.5,2,2.75,3.5] if busy else [0,1.5,2,3.5]):
            note(start+j,root+(0 if j==1.5 else -5 if j==3.5 else -12),.64,.32,0,'bass')
        for n,key in enumerate(melody[bar%8]):
            if key:
                pitch=key+(12 if bar>7 and n in (2,6) else 0)
                note(start+n*.5,pitch,1 if n%4==0 else .68,.18,.13 if n%2 else -.19)
        for j in range(8):
            t=clock(.1 if j%2 else .055)
            add(start+j/2,band(t,6200,11900)*np.exp(-t*65)*(.042 if j%2 else .021),.43)
        for j in ([0,1,2,3] if busy else [0,2,2.75]):
            t=clock(.31)
            add(start+j,synth(t,49,.084,.0014,152,.11)*.45)
        for j in [1,3]:
            t=clock(.17)
            add(start+j,(band(t,1050,8300)*.17+synth(t,195,.038,bend=70)*.19)*np.exp(-20*t),-.22)
        if bar%4==3:
            for n in range(4):note(start+3+n*.25,chord[n]+12,.43,.085,n*.22-.4)
    save(name,x,.8)

score('Lobby',108,[(50,4),(52,4),(49,3),(54,3),(47,3),(52,4),(45,4),(45,4)],
[[78,0,76,73,74,0,69,0],[71,0,76,80,83,0,0,80],[76,0,73,0,68,71,73,0],[78,0,76,73,0,69,73,0],
 [74,0,78,0,81,0,78,74],[76,0,0,71,80,76,0,0],[73,0,76,0,81,0,0,0],[0,0,76,73,71,0,0,0]],False)
score('Track',132,[(48,4),(50,4),(47,3),(52,3),(48,4),(50,4),(43,4),(52,3)],
[[76,79,0,83,84,0,79,0],[78,0,81,0,86,81,78,0],[74,0,71,74,78,0,0,74],[76,0,79,83,0,79,78,0],
 [76,0,72,76,79,0,84,0],[81,0,78,74,0,78,81,0],[83,0,81,79,74,0,71,0],[76,0,0,71,76,0,0,0]],True)
# Keep the existing loops bit-identical. New generators use a separate random sequence.
rng=np.random.default_rng(504)
effect('Pulse',[344,692],.15,.23,.016,980,.059,800)
effect('Switch',[550,880],.19,.26,.058,-196,.058,900)
effect('Refill',[246,370,493,659,784,987],.18,1.15,.164,-64,.121,780)
effect('Dry',[185,123],.045,.195,.07,38,.041,500)
effect('Contact',[659,1174],.05,.23,.037,86,.048)
effect('Pop',[392,784,987,1318],.135,.54,.061,142,.093,370)
effect('Bubble',[178,489,780],.085,.47,.047,-128,.123,740)
effect('Glove',[113,220,441],.36,.35,.018,312,.079,186)
