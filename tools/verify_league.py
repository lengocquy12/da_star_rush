"""Cross-check measured player and combat data. Usage: python tools/verify_league.py RUN MATRIX.csv"""
import csv
import hashlib
import itertools
import re
import sys
from collections import defaultdict,Counter
from pathlib import Path
from PIL import Image

heroes=['Nova','Pixie','Bolt','NYX','Lyra']
def rows(path):
    with path.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f))
def require(ok,reason):
    if not ok:raise ValueError(reason)
def image(path):
    with Image.open(path) as im:
        require(im.size in ((1280,720),(1920,1080)),path)
        require(im.convert('L').getextrema()[1]-im.convert('L').getextrema()[0]>96,path)
def summarize(matrix):
    games=defaultdict(list)
    data=rows(matrix)
    for r in data:
        games[(r['case'],r['blast'],r['swap'])].append(r)
    require(len(games)==128 and len(data)==640,'matrix coverage')
    result=[]
    for key in ['-'.join(p) for p in itertools.combinations(heroes,2)]+['squad-'+str(i) for i in range(6)]:
        for boost in ('15','20'):
            wins=Counter()
            combined=[]
            for flip in range(4):
                g=games[key,boost,str(flip)]
                require(len(g)==(10 if key.startswith('squad') else 2),key)
                for side in ('0','1'):
                    roles=[p['hero'] for p in g if p['team']==side]
                    require(len(roles)==len(g)//2 and max(Counter(roles).values())<=2,(key,side))
                require(len(set(p['winner'] for p in g))==1,key)
                wins[g[0]['winner']]+=1
                combined+=g
            def total(k):return sum(float(p[k]) for p in combined)
            killed=[float(p['downAt']) for p in combined if float(p['downAt'])>0]
            result.append([key,boost,4,wins['0'],wins['1'],wins['-1'],100*wins['0']/4,round(sum(killed)/max(1,len(killed)),3),
                           round(100*total('hits')/max(1,total('shots')),2),round(total('healing'),2),round(total('ccSeconds'),3)])
    return [['pair','blast','rounds','blueWins','redWins','draws','blueWinPct','meanTimeToDown','hitPct','usefulHealing','controlSeconds']]+result

def verify_experiments(folder):
    lanes=rows(folder/'approach.csv')
    rates=rows(folder/'rates.csv')
    def keys(data,*names):
        return {tuple(r[key] for key in names) for r in data}
    coverage=list(itertools.product('MF',['30','60','120']))
    expected={(sex,hz,lane,d) for sex,hz in coverage for lane in ['open','narrow','blocked']
              for d in ['6','9','11','15']}
    require(len(lanes)==72 and keys(lanes,'look','hz','lane','distance')==expected,'dash cases')
    for sample in lanes:
        clear=sample['lane']!='blocked'
        distance=int(sample['distance'])
        require(int(sample['inReach'])==int(clear and distance<=11),sample)
        require(float(sample['damage'])==(30 if clear and distance<=9 else 0),sample)
        if clear and distance==15:require(abs(float(sample['left'])-6)<.01,sample)
    targets={'Nova':72,'Pixie':72/1.55,'Bolt':92/1.5,'NYX':85/2.4,'Lyra':44,'NovaF':86.4,'BoltF':92*1.15/1.5}
    conditions={(s,h,hero,'base') for s,h in coverage for hero in heroes}
    conditions.update((s,h,hero,'F') for s,h in coverage for hero in ('Nova','Bolt'))
    require(len(rates)==42 and keys(rates,'look','hz','hero','condition')==conditions,'DPS cases')
    for sample in rates:
        target=targets[sample['hero']+('F' if sample['condition']=='F' else '')]
        require(abs(float(sample['damage'])/float(sample['seconds'])-target)<.005,sample)
        require(abs(float(sample['dps'])-target)<.005,sample)
    print('Checked 72 approaches and 42 damage samples.')

def verify(root):
    for mode in ['first','combat','saveProfile','loadProfile','league','teams','classFilm']:
        log=(root/mode/'Player.log').read_text(encoding='utf8',errors='replace')
        require('PROBE finished '+mode in log and not re.search('FEEL FAIL|Exception:|Shader error|Mixer parameter missing',log),mode)
        print(mode,log.count('FEEL PASS'))
        if mode=='league':
            require(log.count('FEEL PASS Same movement')==5 and log.count('FEEL PASS Same combat')==5,'parity')
            for key in [h+s for h in heroes for s in 'MF']:
                require('FEEL CLASS '+key+' Q=1 E=1 F=1' in log,key)
                for pic in ['Lobby-'+key,key+'-Start',key+'-36',key+'-66',key+'-107',key+'-146']:
                    image(root/mode/(pic+'.png'))
        if mode=='teams':
            image(root/mode/'Result.png')
            image(root/mode/'Match.png')
            image(root/mode/'Respawn.png')
            image(root/mode/'Replace.png')
            for check in ('No live switch','KO selection','Respawn class, rig, gear and F cooldown','Score reset'):
                require('FEEL PASS '+check in log,check)
            times=sorted(float(r['ms']) for r in rows(root/mode/'frames.csv'))
            require(len(times)==320 and times[0]>0 and 'FEEL MATCH F=10 frames=320' in log,'team render')
            print('5v5 FPS %.2f p95 %.2f p99 %.2f'%(320000/sum(times),times[303],times[316]))
        if mode=='classFilm':
            require(log.count('FEEL CLASS ')==5 and 'FEEL REEL complete frames=1344' in log,'showcase')
            clip=root/'StarRush_v0.5.7_Gameplay.mp4'
            if not clip.exists():clip=root/'StarRush_v0.4.6_Gameplay.mp4'
            with clip.open('rb') as f:print('MP4',hashlib.file_digest(f,'sha256').hexdigest())
if __name__=='__main__':
    table=summarize(Path(sys.argv[2]))
    if sys.argv[1]=='--table':
        csv.writer(sys.stdout,lineterminator='\n').writerows(table)
    else:
        verify_experiments(Path(sys.argv[2]).parent)
        verify(Path(sys.argv[1]))
        print('Verified 128 rounds and 640 participant records.')
