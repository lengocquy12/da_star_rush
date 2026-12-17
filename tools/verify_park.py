"""Reconcile fixed-step scene trials, map events and summarize separate Player measurements."""
import argparse
import csv
import itertools
import math
import re
import statistics
from collections import Counter,defaultdict
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'evidence/Phase05'
OUT.mkdir(exist_ok=True)
names='Nova Pixie Bolt NYX Lyra'.split()
lineups=['Cân bằng','Tấn công nhanh','Cận chiến','Kiểm soát','Tầm xa','Hai Lyra']

def read(path):
    with path.open(encoding='utf-8-sig') as f:
        return list(csv.DictReader(f))

def save(name,rows):
    with (OUT/name).open('w',newline='',encoding='utf8') as f:
        csv.writer(f,lineterminator='\n').writerows(rows)

def check(test,detail):
    if not test:
        raise ValueError(detail)

def mean(vs):
    vs=list(vs)
    return round(statistics.fmean(vs),3) if vs else ''

def trials(src):
    expected=set()
    for i,j in itertools.combinations(range(5),2):
        for d,w,flip,seed in itertools.product([5,15,30],range(2),range(2),range(101,106)):
            for power in ([15,20] if 1 in [i,j] else [15]):
                expected.add(f'duel-{i}-{j}-{d}-{w}-{flip}-{seed}-{power}-Normal')
    for a,side,seed in itertools.product(range(6),range(2),range(101,104)):
        expected.add(f'team-{a}-0-0-0-{side}-{seed}-15-Normal')
    for tier,side in itertools.product(['Easy','Hard'],range(2)):
        expected.add(f'team-0-0-0-0-{side}-101-15-{tier}')
    found={p.stem for p in src.glob('*.csv')}
    check(found==expected,('coverage',len(found),sorted(expected-found)[:3],sorted(found-expected)[:3]))
    plays=defaultdict(list)
    roles=defaultdict(list)
    teamrows=[['trial','kind','seed','side','blast','tier','score0','score1','winner','duration','downAt','timeout','nearSpawn','stuck','mvp']]
    events=defaultdict(Counter)
    total=Counter()
    for key in sorted(found):
        g=read(src/(key+'.csv'))
        first=g[0]
        team=first['kind']=='team'
        check(len(g)==(10 if team else 2) and all(r['build']=='0.5.7' for r in g),key)
        ev=read(src/(key+'.events'))
        scored=[e for e in ev if e['event']!='spawn' and int(e['other'])>=0]
        check(len(scored)==sum(int(r['k']) for r in g)==int(first['blue'])+int(first['red']),key)
        check(sum(int(e['mask']).bit_count() for e in scored)==sum(int(r['a']) for r in g),key)
        near=sum(int(e['near']) for e in ev)
        stuck=sum(float(r['stuck']) for r in g)
        i,j,swap,win,mvp=map(int,(first['first'],first['second'],first['side'],first['winner'],first['mvp']))
        name=lineups[i] if team else names[i]+' vs '+names[j]
        bucket=(first['kind'],first['blast'],first['tier'],name)
        plays[bucket].append((first,-1 if win<0 else win^swap,near,stuck))
        for r in g:
            roles[bucket[:3]+(r['hero'],)].append(r)
        if team:
            check(max(int(first['blue']),int(first['red']))>=30 or float(first['seconds'])==300,key)
            check(mvp>=0 and float(g[mvp]['points'])>=max(float(r['points']) for r in g)-.01,key)
            for e in ev:
                point=round(float(e['x'])),round(float(e['z']))
                events['spawn' if e['event']=='spawn' else 'death'][point]+=1
            for e in read(src/(key+'.trace')):
                if e['reason']=='unstick':
                    events['stuck'][round(float(e['x'])),round(float(e['z']))]+=1
        teamrows.append([key]+[first[k] for k in 'kind seed side blast tier blue red winner seconds downAt timeout'.split()]+[near,round(stuck,3),g[mvp]['hero'] if mvp>=0 else ''])
        total[bucket[:3]]+=1
    save('games.csv',teamrows)
    results=[['mode','blast','level','matchup','games','wonA','wonB','ties','timeouts','meanTime','meanFirstKO','nearSpawn','stuckSec']]
    for bucket,items in sorted(plays.items()):
        by=Counter(w for r,w,n,s in items)
        results.append([*bucket,len(items),by[0],by[1],by[-1],sum(int(r['timeout']) for r,w,n,s in items),
            mean(float(r['seconds']) for r,w,n,s in items),mean(float(r['downAt']) for r,w,n,s in items if float(r['downAt'])>0),
            sum(n for r,w,n,s in items),round(sum(s for r,w,n,s in items),2)])
    save('results.csv',results)
    records=[['mode','blast','level','hero','appearances','mvp','firstSight','travel','dealt','heal','controlled','Q','E','F','K','D','A','score','hits','attempts','altHits','altShots','stuckSec','detours']]
    for key,rows in sorted(roles.items()):
        def summed(k):return round(sum(float(r[k]) for r in rows),2)
        lost=summed('hits')-summed('altHits')
        basic=summed('shots')-summed('altShots')
        check(0<=lost<=basic and summed('altHits')<=summed('altShots'),key)
        records.append([*key,len(rows),sum(r['mvp']==r['id'] for r in rows),
            *[mean(float(r[k]) for r in rows if float(r['firstSight'])>=0) for k in ('firstSight','walk')],
            *[summed(k) for k in 'dealt healing controlled q e f k d a points'.split()],lost,basic,
            *[summed(k) for k in 'altHits altShots stuck detours'.split()]])
    save('role-stats.csv',records)
    check(len(read(src/'ranges.txt'))==12,'distance boundaries')
    (OUT/'ranges.csv').write_bytes((src/'ranges.txt').read_bytes())
    chart(events)
    print('Verified',dict(total),'events',{k:sum(v.values()) for k,v in events.items()})

def chart(events):
    body=['<svg xmlns="http://www.w3.org/2000/svg" width="1100" height="875" viewBox="0 0 1100 875">',
          '<rect width="1100" height="875" fill="#0d1a38"/>',
          '<g fill="#edf6ff" font-family="Segoe UI, sans-serif">',
          '<text x="68" y="57" font-size="32" font-weight="bold">Sky Park    /    40 trận đấu đội</text>',
          '<text x="68" y="94" font-size="18">Gộp theo ô 1 mét   •   Bán kính tăng theo số sự kiện   •   Trục X ngang, Z dọc</text>',
          '<rect x="70" y="132" width="960" height="640" rx="12" fill="#142d58" stroke="#659bd5"/>']
    for i in range(-4,5):
        body.append(f'<path d="M{550+i*100} 132v640" stroke="#284370"/><text x="{540+i*100}" y="795">{i*10}</text>')
    for j in range(-3,4):
        body.append(f'<path d="M70 {452-j*100}h960" stroke="#284370"/><text x="28" y="{458-j*100}">{j*10}</text>')
    body.append('<circle cx="550" cy="452" r="33" fill="#42557e"/>')
    for s in (-1,1):
        for x,z,w,h in [(19,0,1.2,4.8),(19,8,1.2,4.8),(19,-8,1.2,4.8),(6,12,1.5,3.6),(6,-12,1.5,3.6),(20,18,6,6),(10,7,6,1.5),(10,-7,6,1.5)]:
            body.append(f'<rect x="{550+s*x*10-w*5}" y="{452-z*10-h*5}" width="{w*10}" height="{h*10}" fill="#415980"/>')
    for j,(k,c,label) in enumerate([('spawn','#64e6ff','Xuất hiện'),('death','#ff738a','Bị hạ hoặc rơi'),('stuck','#ffd44e','Thoát kẹt')]):
        for (x,z),n in events[k].items():
            r=min(19,2.3+math.sqrt(n))
            body.append(f'<circle cx="{550+10*x}" cy="{452-10*z}" r="{r:.1f}" fill="{c}" opacity=".67"><title>{label} × {n} ({x}, {z})</title></circle>')
        body.append(f'<text x="{j*324+86}" y="844" font-size="22" fill="{c}">{label}    {sum(events[k].values())}</text>')
    (OUT/'events.svg').write_text(''.join(body)+'</g></svg>',encoding='utf8')

def measure(runs):
    summary=[['run','size','trial','frames','elapsed','fps','low1','p95','p99','cpu_ms','gpu_ms','peak_memory','draws','main_alloc_per_frame','collections','peakF','first320fps','first320p95']]
    for run in runs:
        root=ROOT/'TestResults/Feel'/run/'bench'
        log=(root/'Player.log').read_text(encoding='utf8',errors='replace')
        check('PROBE finished bench' in log and all(x not in log for x in ['FEEL FAIL','Exception:']),run)
        profile=next(l for l in log.splitlines() if l.startswith('FIVE hardware'))
        print(profile)
        res=re.search(r'(1280x720|1920x1080)',profile)[0]
        check('quality=1 scale=1 msaa=2 vsync=0 cap=-1' in profile,'preset')
        for i in [1,2,3]:
            detail=next(l for l in log.splitlines() if l.startswith('FIVE bench '+str(i)))
            data=dict(re.findall(r'(\w+)=([\d.]+)',detail))
            rows=read(root/f'timing{i}.csv')
            times=[float(r['ms']) for r in rows]
            n=len(times)
            check(n==int(data['frames'])==int(data['draws']) and sum(times)>=59999.9 and min(times)>0,detail)
            ordered=sorted(times)
            def q(xs,p):return round(xs[math.ceil(p*len(xs))-1],3)
            def metric(k):return mean(float(r[k]) for r in rows if float(r[k])>0)
            low=1000/statistics.fmean(ordered[-math.ceil(n/100):])
            summary.append([run,res,i,n,round(sum(times)*.001,3),round(n*1000/sum(times),2),round(low,2),q(ordered,.95),q(ordered,.99),metric('cpu'),metric('gpu'),max(float(r['mem']) for r in rows),metric('draws'),round(float(data['mainAlloc'])/n,2) if int(data['mainAlloc'])>0 else metric('alloc'),data['gc'],data['F'],round(320000/sum(times[:320]),2),q(sorted(times[:320]),.95)])
            print(summary[-1])
    save('performance.csv',summary)
    print('Blank counters were unavailable or never returned a positive measurement.')

def validate_mode(folder):
    log=(folder/'Player.log').read_text(encoding='utf-8-sig',errors='replace')
    check(('PROBE finished '+folder.name) in log and not re.search(
        r'FEEL FAIL|Exception:|Shader error|Mixer parameter missing|was not found in the|The referenced script .* missing',log),folder)
    return log

def windows(run):
    target=ROOT/'TestResults/Feel'/run
    league=validate_mode(target/'league')
    match=validate_mode(target/'teams')
    check(all('FEEL PASS '+criterion in match for criterion in (
        'Score reset','KO selection','No live switch','Respawn class, rig, gear and F cooldown',
        'F5 cancel','Simultaneous F 10','Rendered frames 320','Paused 0','Paused 1','Replay 2',
        'Replay 3','No team state in practice')),'TDM run')
    check(match.count('FEEL PASS Back to studio')>=2,'return')
    check(league.count('FEEL PASS Same combat')==league.count('FEEL PASS Same movement')==5,'parity')
    results=[['build','run','skin','q','e','f','hits','shots','damage','heal','first','wrist']]
    for role in names:
        for sex in 'MF':
            key=role+sex
            summary=next(line for line in league.splitlines() if line.startswith('FEEL CLASS '+key+' '))
            data=dict(re.findall(r'(\w+)=([0-9.,/]+)',summary.replace(',','.')))
            hit,shots=map(int,data['hit'].split('/'))
            check(0<hit<shots and all(int(data[s])>=1 for s in 'QEF'),key)
            results.append(['0.5.7',run,key,data['Q'],data['E'],data['F'],hit,shots,data['damage'],data['healing'],data['first'],data['wrist']])
        check(results[-1][3:]==results[-2][3:],role)
    save('looks-'+run+'.csv',results)
    print('Verified 10 Player appearances, TDM, replay, return and practice',run)

def full_film(run):
    folder=ROOT/'TestResults/Feel'/run/'matchFilm'
    log=validate_mode(folder)
    score=re.search(r'FIVE FILM (\d+)-(\d+) MVP=(-?\d+) time=([\d.]+) KDA=(\d+)/(\d+)/(\d+)',log)
    check(score and 'FEEL PASS TDM film ledger' in log,run)
    a,b,m,time,k,d,h=score.groups()
    events=[['time','killer','victim','assistMask','fall']]
    points=[0,0]
    you=[0,0,0]
    for hit in re.finditer(r'FIVE KO ([\d.]+) (-?\d+) (\d+) assistMask=(\d+) fall=(True|False)',log):
        at,source,victim,mask,fall=hit.groups()
        events.append(hit.groups())
        if int(source)>=0:
            check(int(source)//5!=int(victim)//5,'friendly fire')
            points[int(source)//5]+=1
        you[0]+=source=='0'
        you[1]+=victim=='0'
        you[2]+=int(mask)&1
    check(points==[int(a),int(b)] and you==list(map(int,[k,d,h])),'final score vs event stream')
    check(max(points)>=30 or float(time)>=300,'early finish')
    times=[float(event[0]) for event in events[1:]]
    check(times==sorted(times) and times[-1]<=float(time),'event order')
    check(len(list((folder).glob('*.jpg')))==int(re.search(r'FEEL REEL complete frames=(\d+)',log)[1]),'source frames')
    save('film-events.csv',events)
    print(score[0],len(events)-1,'events checked')

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--scene',type=Path)
    parser.add_argument('--perf',nargs='+')
    parser.add_argument('--player',nargs='+')
    parser.add_argument('--film')
    args=parser.parse_args()
    if args.player:
        for run in args.player:windows(run)
    if args.film:full_film(args.film)
    if args.scene:trials(args.scene)
    if args.perf:measure(args.perf)
