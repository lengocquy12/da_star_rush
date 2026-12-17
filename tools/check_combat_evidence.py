"""Check an actual Phase 04 run. Reads existing captures, never fabricates frames."""
import argparse
import csv
import hashlib
import math
import re
from pathlib import Path

def need(value, reason):
    if not value:
        raise ValueError(str(reason))

def rows(path):
    with path.open(encoding="utf-8-sig") as stream:
        return list(csv.DictReader(stream))

def verify_stress(root):
    overall=rows(root/"stress.csv")
    raw=rows(root/"frames.csv")
    expected={(str(n),case) for n in (1,4,6,10) for case in ("idle","move","skills","emit","robots")}
    need(len(overall)==20 and len(raw)==3200, "Stress coverage")
    for line in overall:
        key=line["actors"],line["case"]
        expected.remove(key)
        sample=[float(f["ms"]) for f in raw if (f["actors"],f["case"])==key]
        need(len(sample)==160 and min(sample)>0, key)
        sample.sort()
        values={"fps":160000/sum(sample),"one_percent_low":2000/sum(sample[-2:]),
                "p95_ms":sample[151],"p99_ms":sample[158]}
        for field,x in values.items():
            need(abs(float(line[field])-x)<.03, (key,field,x))
        need(all(float(line[k])>0 for k in ("draws","triangles","unity_mib")), key)
    need(not expected, expected)
    print("OK stress",len(overall),"conditions,",len(raw),"camera frames")

def verify_video(root, mode):
    data=rows(root/mode/"motion.csv")
    log=(root/mode/"Player.log").read_text(encoding="utf-8",errors="replace")
    need("Moves=0 resets=0" in log and f"FEEL REEL complete frames={len(data)} " in log, mode)
    step,trip,elapsed=0,0,0
    last=None
    casts={k:0 for k in ("Q","E","dodge")}
    for i,record in enumerate(data):
        f={key:float(value) for key,value in record.items()}
        need(f["frame"]==i and 0<=f["activeSeconds"]-elapsed<=.0419,(mode,i))
        elapsed=f["activeSeconds"]
        if last is not None:
            d=math.dist([last[k] for k in "xyz"],[f[k] for k in "xyz"])
            step=max(step,d)
            trip+=d
            need(d<.85,(mode,i,d))
            for k in ("shots","hits","completed","points"):
                need(f[k]>=last[k],(mode,i,k))
            for k in casts:
                delta=f[k]-last[k]
                need(delta>=-.043,(mode,i,k,delta))
                if delta>0:
                    need(last[k]<.044,(mode,i,k,"early activation"))
                    casts[k]+=1
        last=f
    need({r["slot"] for r in data}=={"0","1","2"} and min(casts.values())>0, (mode,casts))
    need(elapsed>=(90 if mode=="continuous" else 25),(mode,elapsed))
    video=root/("StarRush_v0.4_"+mode+".mp4")
    with video.open("rb") as stream:
        digest=hashlib.file_digest(stream,"sha256").hexdigest()
    print(f"OK {mode} frames={len(data)} seconds={len(data)/24:.3f} active={elapsed} path={trip:.2f} max_step={step:.4f} casts={casts}",data[-1])
    print(video.name,digest)

if __name__=="__main__":
    parser=argparse.ArgumentParser()
    parser.add_argument("run",type=Path)
    args=parser.parse_args()
    for name in ("first","combat","saveProfile","loadProfile","stress04","showcase","continuous"):
        log=(args.run/name/"Player.log").read_text(encoding="utf-8",errors="replace")
        need("PROBE finished "+name in log and not re.search(r"FEEL FAIL|Exception:|Shader error|Mixer parameter missing",log),name)
        print(name,log.count("FEEL PASS"))
    verify_stress(args.run/"stress04")
    for name in ("showcase","continuous"):
        verify_video(args.run,name)
