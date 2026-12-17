"""Compare contact samples and encode two passes of the unedited Player route."""
from pathlib import Path
import csv,sys,subprocess,shutil
from statistics import mean
root=Path(__file__).resolve().parents[1]
def load(n):
    folder=root/'TestResults/Feel'/n/'feet'
    assert 'PROBE finished feet' in (folder/'Player.log').read_text(encoding='utf8')
    data=list(csv.DictReader((folder/'feet.csv').open()))
    assert len(data)==2700 and len(list(folder.glob('*.jpg')))==300
    return data,folder
out=root/'evidence/Phase05'
with (out/'feet.csv').open('w',newline='') as file:
    w=csv.writer(file)
    w.writerow(['run','hero','segment','plantedFrames','unsupportedFootSamples','peakHeightMM','meanSlipMM','peakSlipMM'])
    for n in sys.argv[1:3]:
        data,folder=load(n)
        for hero in ['Nova','Pixie','Bolt','NYX','Lyra']:
            for t in ['step','flat','ramp']:
                samples=[i for i in data if i['class']==hero and i['terrain']==t]
                planted=[i for i in samples if int(i['support'])]
                assert planted
                peak=round(max(float(i['vertical'])*1000 for i in planted),2)
                slip=[float(i['slip'])*1000 for i in planted]
                w.writerow([n,hero,t,len(planted),sum(int(i['missing']) for i in samples),peak,round(mean(slip),2),round(max(slip),2)])
                if t=='step':print(n,hero,peak)
if '--film' in sys.argv:
    exe=shutil.which('ffmpeg') or next((root/'local/phase2deps/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
    target=folder.parent/'Footwork.mp4'
    sources=[]
    for n in sys.argv[1:3]:sources+=['-framerate','20','-i',str(root/'TestResults/Feel'/n/'feet/%04d.jpg')]
    subprocess.run([str(exe),'-loglevel','error','-n',*sources,'-filter_complex','[0:v][1:v]hstack=inputs=2,split[a][b];[a]fps=30[c];[b]setpts=2*PTS,fps=30[d];[c][d]concat=n=2:v=1:a=0','-threads','4','-crf','18','-preset','veryfast','-pix_fmt','yuv420p','-movflags','+faststart',str(target)],check=True)
    subprocess.run([str(exe),'-loglevel','error','-xerror','-i',str(target),'-f','null','-'],check=True)
    print('Route decoded',target)
